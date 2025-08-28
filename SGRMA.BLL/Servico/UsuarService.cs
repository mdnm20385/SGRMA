using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.GetObject.Key;
using SGRMA.BLL.GetObject.Rsa;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.ConexaoAntigoSistema;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class UsuarService:IUsuarService
    {
        private readonly IGenericRepository<Usuar> _usuarRepository;
        private readonly IMapper _mapper;
        private readonly IProvService _provService;
        private readonly IAuxiliarService _auxiliarService;
        private readonly INivelService _nivelService;
        private readonly IGenericRepository<Telefone> _telefoneRepository;
        private readonly IGenericRepository<Email> _emailRepository;
        private readonly IGenericRepository<Nivel> _nivelRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IGenericRepository<ControloUserSistema> _controloUserSistRepository;
        
        public UsuarService(IGenericRepository<Usuar> usuarRepository, IMapper mapper, IProvService provService, IAuxiliarService auxiliarService, INivelService nivelService, IGenericRepository<Telefone> telefoneRepository, IGenericRepository<Email> emailRepository, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITokenService tokenService, IGenericRepository<Nivel> nivelRepository, IGenericRepository<ControloUserSistema> controloUserSistRepository)
        {
            _usuarRepository = usuarRepository;
            _mapper = mapper;
            _provService = provService;
            _auxiliarService = auxiliarService;
            _nivelService = nivelService;
            _telefoneRepository = telefoneRepository;
            _emailRepository = emailRepository;
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _nivelRepository = nivelRepository;
            _controloUserSistRepository = controloUserSistRepository;
        }



        public async Task<List<UsuarDto>> Lista()
        {
            try
            {
                var queryUtilizador = await _usuarRepository.Consultar();
                var listaUtilizador = queryUtilizador.Include(rol => rol.IdRolNavigation).ToList();
                return _mapper.Map<List<UsuarDto>>(listaUtilizador);
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<UsuarDto>> GetUsuars(string nome)
        {
            try
            {
                var qry = string.Empty;
                var result = new List<UsuarDto>();

                qry = !string.IsNullOrEmpty(nome) ? $@" select * from usuar where lTrim(rTrim(username)) like '%{nome}%' order by username " : $@"select * from usuar order by username ";
                
                var usuarDt = await _usuarRepository.GetObjectList(qry);
                var listaDto = _mapper.Map<List<Usuar>,List<UsuarDto>>(usuarDt);
                result = !string.IsNullOrEmpty(nome) ? GetUserList(listaDto) : listaDto;


                return result;
            }
            catch
            {
                throw;
            }
        }

        private List<UsuarDto> GetUserList(List<UsuarDto> listaDto)
        {
            var userList = new List<UsuarDto>();
            foreach (var usuar in listaDto)
            {
                if (usuar.Sexo.Trim()== "Masculino".Trim())
                {
                    usuar.Generochave = "1";
                }
                else if (usuar.Sexo.Trim() == "Feminino".Trim())
                {
                    usuar.Generochave = "2";
                }
                usuar.Cprmchave = GetCprmChave(usuar.Cprm);
                usuar.NivelAcademicochave=GetNivel(usuar.NivelAcademico);
                usuar.Patentechave = GetPatente(usuar.Patente);
                usuar.Email = GetEmails(usuar.Userchave);
                usuar.Telefone = GetTelefones(usuar.Userchave);
                userList.Add(usuar);
            }
            return userList;
        }

        private string GetCprmChave(string usuarCprm)
        {
            var cprmChave = _provService.GetProvchaves(usuarCprm).Result;
            return cprmChave;
        }

        private string GetPatente(string usuarPatente)
        {
            var patente = _auxiliarService.GetAuxiliarByDesc(usuarPatente).Result;
            return patente!=null ? patente.Auxiliarchave : "";
        }

        private string GetNivel(string nivelAcademico)
        {
            var nivelChave=_nivelService.GetNivelDesc(nivelAcademico).Result;
            return nivelChave;
        }


        private List<TelefoneDto> GetTelefones(string userchave)
        {
            var qry = $"select * from Telefone where userchave='{userchave!.Trim()}'";
            var telefoneUser = _telefoneRepository.GetObjectList(qry).Result;
            var telefoneList = _mapper.Map<List<Telefone>,List<TelefoneDto>>(telefoneUser);
            return telefoneList;
        }

        private List<EmailDto> GetEmails(string userchave)
        {
            
            var qry = $"select * from Email where userchave='{userchave!.Trim()}'";
            var emailUser = _emailRepository.GetObjectList(qry).Result;
            var emailList = _mapper.Map<List<Email>,List<EmailDto>>(emailUser);
            return emailList;
        }


        private List<AcessoDto> GetAcesso(string usuarUserchave)
        {
            var acessoList = new List<AcessoDto>();
            var qry = $"select * from acessos where userchave='{usuarUserchave!.Trim()}'";
            var usuarDt = _usuarRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in usuarDt.Rows)
            {
                var usuarDto = new AcessoDto();
                usuarDto.Acessosstamp = dr["acessosstamp"].ToString();
                usuarDto.Descricao = dr["descricao"].ToString();
                usuarDto.Ver = Convert.ToBoolean(dr["ver"]);
                usuarDto.Intro = Convert.ToBoolean(dr["intro"]);
                usuarDto.Altera = Convert.ToBoolean(dr["altera"]);
                usuarDto.Apaga = Convert.ToBoolean(dr["apaga"]);
                usuarDto.Cancela = Convert.ToBoolean(dr["cancela"]);
                usuarDto.Imprimir = Convert.ToBoolean(dr["imprimir"]);
                usuarDto.Superv = Convert.ToBoolean(dr["superv"]);
                usuarDto.Ctrldel = Convert.ToBoolean(dr["ctrldel"]);
                usuarDto.Ctrlalter = Convert.ToBoolean(dr["ctrlalter"]);
                usuarDto.CodMaincurso = Convert.ToDecimal(dr["CodMaincurso"]);
                usuarDto.Ecran = dr["ecran"].ToString();
                usuarDto.Tipo = Convert.ToDecimal(dr["tipo"]);
                usuarDto.Numinterno = Convert.ToDecimal(dr["numinterno"]);
                usuarDto.Nordem = Convert.ToDecimal(dr["nordem"]);
                usuarDto.Sigla = dr["sigla"].ToString();
                usuarDto.Pacote = Convert.ToDecimal(dr["pacote"]);
                usuarDto.Status = Convert.ToBoolean(dr["status"]);
                usuarDto.Userchave = dr["userchave"].ToString();
                acessoList.Add(usuarDto);
            }
            return acessoList;
        }

        private List<ControloUserFormularioDto> GetControloUserForm(string userchave)
        {
            var controloUserFormList = new List<ControloUserFormularioDto>();
            var qry = $"select * from ControloUserFormulario where userchave='{userchave!.Trim()}'";
            var controloUserFormDt = _usuarRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in controloUserFormDt.Rows)
            {
                var controloDto = new ControloUserFormularioDto();
                controloDto.CodControloUserFormulario = Convert.ToDecimal(dr["codControloUserFormulario"]);
                controloDto.ControloUserFormularioStamp = dr["controloUserFormularioStamp"].ToString();
                controloDto.NomeUser = dr["nomeUser"].ToString();
                controloDto.Cprm = dr["cprm"].ToString();
                controloDto.DescricaoFormulario = dr["descricaoFormulario"].ToString();
                controloDto.NomeFormulario = dr["nomeFormulario"].ToString();
                controloDto.TextFormulario = dr["textFormulario"].ToString();
                controloDto.InicioFormulario = dr["inicioFormulario"].ToString();
                controloDto.FechoFormulario = dr["fechoFormulario"].ToString();
                controloDto.HoraEntrada = dr["horaEntrada"].ToString();
                controloDto.HoraSaida = dr["horaSaida"].ToString();
                controloDto.Qcriou = dr["qcriou"].ToString();
                controloDto.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
                controloDto.ComputerName = dr["computerName"].ToString();
                controloDto.ContaStatus = Convert.ToBoolean(dr["contaStatus"]);
                controloDto.Userchave = dr["userchave"].ToString();
                //controloDto.QcData = dr["qcData"].ToString();

        controloUserFormList.Add(controloDto);
            }

            return controloUserFormList;
        }


        private List<ControloDto> GetControls(string userchave)
        {
            var controloList = new List<ControloDto>();
            var qry = $"select * from controlo where userchave='{userchave!.Trim()}'";
            var controlDt = _usuarRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in controlDt.Rows)
            {
                var controloDto = new ControloDto();
                controloDto.Controlochave = dr["controlochave"].ToString();
                controloDto.Codcontrolo = Convert.ToDecimal(dr["codcontrolo"]);
                controloDto.Login = dr["login"].ToString();
                controloDto.Data = Convert.ToDateTime(dr["data"]);
                controloDto.Formulario = dr["formulario"].ToString();
                controloDto.Obsevacao = dr["obsevacao"].ToString();
                controloDto.Userchave = dr["userchave"].ToString();
                controloList.Add(controloDto);
            }

            return controloList;
        }


        public async Task<List<UsuarDto>> GetUsuarByProv(string descricao,bool drm)
        {
            try
            {
                string cond = string.Empty;
                cond = drm ? " drm=1" : " drm=0";
                if (descricao.Contains("Zam"))
                {
                    cond = cond + $" and lTrim(rTrim(cprm)) like 'Zamb%' and estaactivo=0 and selectDeveloper<>1";
                }
                else
                {
                    cond = cond + $" and lTrim(rTrim(cprm))='{descricao}' and estaactivo=0 and selectDeveloper<>1";
                }

                

                var qry = $"select * from usuar where {cond}";
                var dt = await _usuarRepository.GetObjectList(qry);
                var usuarList = _mapper.Map<List<Usuar>, List<UsuarDto>>(dt);
                return usuarList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }



        public async Task<UsuarDto> GetUserByChave(string user)
        {
            var qry = $"select * from usuar where lTrim(rTrim(username))='{user.Trim()}'";
            var dt = await _usuarRepository.GetObject(qry.Trim());
            var usuarList = _mapper.Map<Usuar, UsuarDto>(dt);
            return usuarList;
        }

        public async Task<SessionDto> GetUserByLogins(string login)
        {
            var qry = $"select u.userchave,username,login,emailendereco,cprm,usaadmin,selectDeveloper from usuar u join Email e on u.userchave=e.userchave where lTrim(rTrim(login))='{login.Trim()}' and estaactivo=0";
            var dt = await _usuarRepository.GetDataTable(qry.Trim());
            var session = new SessionDto();
            session.Userchave = dt.Rows[0]["userchave"].ToString();
            session.NomeCompleto= dt.Rows[0]["username"].ToString();
            session.Login = dt.Rows[0]["login"].ToString();
            session.Email = dt.Rows[0]["emailendereco"].ToString();
            session.Cprm = dt.Rows[0]["cprm"].ToString();
            session.Usaadmin = Convert.ToBoolean(dt.Rows[0]["usaadmin"]);
            session.SelectDeveloper = Convert.ToBoolean(dt.Rows[0]["selectDeveloper"]);
            session.RolDescricao = "";
            return session;
        }

        public async Task<string> Enviaremailrecuperarsenha( string login)
        {
            var qry = $"select password from usuar where lTrim(rTrim(login))='{login.Trim()}'";
            var passDt = await _usuarRepository.GetObject(qry);
            var txtKeys = TxtKeys.Key().Trim();
            var password = EncryptDecrypt.RsaDecription(passDt.Password!.Trim(), txtKeys);
            if (string.IsNullOrEmpty(password))
            {
                throw new TaskCanceledException("Username ou senha errada");
            }

            return password;
        }

        public async Task<UsuarDto> GetDelegado(string login)
        {
            var qry = $"select * from usuar where lTrim(rTrim(login))='{login.Trim()}' and estaactivo=0";
            var qryDelegado = string.Empty;
            var user = await _usuarRepository.GetObject(qry);
            if (user !=null)
            {
                qryDelegado = user.Cprm.Contains("Zamb") ? $"select * from usuar where cprm like 'Zamb%' and selectDelegado=1 and estaactivo=0" : $"select * from usuar where cprm='{user.Cprm!.Trim()}' and selectDelegado=1 and estaactivo=0";
                var usuarDel = await _usuarRepository.GetObject(qryDelegado);
                if (usuarDel != null)
                {
                    var resultado= _mapper.Map<Usuar, UsuarDto>(usuarDel);
                    return resultado;
                }
                else
                {
                    return null;
                }
                //var usuarDto = UsuarDelegado(usuarDelDt);
               
            }
            else
            {
                return null;
            }
        }

        public async Task<string> AssociarFuncaoUtilizadors(string nome, string rol)
        {
            var qryUser = $"select * from usuar where username='{nome!.Trim()}'";
            var qryRole = $"select rolStamp from Rol where nome='{rol!.Trim()}'";
            var userDt = await _usuarRepository.GetObject(qryUser);
            var rolDt = await _usuarRepository.GetDataTable(qryRole);
            if (userDt == null)
            {
                return "Não foi encontrado nenhum utilizador";
            }
            else
            {
                var rolstramp = rolDt.Rows[0]["rolStamp"].ToString();
                var userchave = userDt.Userchave!.Trim();
                var qryAssociar = $"update usuar set rolStamp='{rolstramp!.Trim()}' where userchave='{userchave!.Trim()}'";
                var insert = await _usuarRepository.GetDataTable(qryAssociar);
                return $"Utilizador(a) {nome!.Trim()} associado(a) com sucesso";
            }

            


        }

        public async Task<string> Mudarsenhas(string login, string senhaActual, string novaSenha, string confirmarSenha)
        {
            try
            {
                var qry = $"select * from usuar where lTrim(rTrim(login))='{login.Trim()}'";
                var usuar = await _usuarRepository.GetObject(qry);

                if (usuar == null)
                {
                    throw new TaskCanceledException("Utilizador não existente");
                }


                var txtKeys = TxtKeys.Key().Trim();
                var password = EncryptDecrypt.RsaDecription(usuar.Password, txtKeys);
                if (string.IsNullOrEmpty(password))
                {
                    throw new TaskCanceledException("A senha actual esta errada");
                }

                if (senhaActual.Trim() != password.Trim())
                {
                    throw new TaskCanceledException("A senha actual esta errada");
                }

                if (novaSenha.Trim() != confirmarSenha.Trim())
                {
                    throw new TaskCanceledException("A nova senha e confirmação da senha não é igual");
                }

                var novaSenhaCriptada= EncryptDecrypt.RsaEncrypt(novaSenha.Trim(), txtKeys);

                var qryUpdate = $"update usuar set password='{novaSenhaCriptada.Trim()}' where login='{login.Trim()}'";


                var result = await _usuarRepository.InsertOrUpdate(qryUpdate);
                
                
                var user = await _usuarRepository.GetUserByUsernameAsync(login);
                if (user != null)
                {
                    var mudarSenha = await _usuarRepository.ChangePasswordAsync(user, senhaActual.Trim(), novaSenha.Trim());
                    if (result == "1" && mudarSenha.Succeeded)
                    {
                        await CreateUpdateUserBd(login, novaSenha);

                        return "Mudou a  senha com sucesso";
                    }
                    else
                    {
                        return "Não foi possivel mudar senha";
                    }

                }
                else
                {
                   var addUsuar= await GetAddUser(login);
                   addUsuar.Password = novaSenha;

                    var adicionarUser = await _usuarRepository.AddUserAsync(addUsuar);
                    await CreateUpdateUserBd(login, novaSenha);
                    return "Mudou a  senha com sucesso";
                }



            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        private async Task<AddUser> GetAddUser(string login)
        {
            var qryUser = $"select * from usuar where login='{login.Trim()}'";
            var usuar = await _usuarRepository.GetObject(qryUser);
            var addUsuar = new AddUser();
            addUsuar.Cprm = usuar.Cprm;
            var qryEmail = $"select * from email where userchave='{usuar.Userchave!.Trim()}'";
            var emaiDt = await _emailRepository.GetObject(qryEmail);
            addUsuar.Emailendereco = emaiDt.Emailendereco?.Trim();
            addUsuar.FirstName = usuar.Username?.Trim();
            addUsuar.LastName = usuar.Username?.Trim(); 
            var qryTelef = $"select * from email where userchave='{usuar.Userchave!.Trim()}'";
            var telefDt = await _telefoneRepository.GetObject(qryTelef);
            addUsuar.Numerotelefone = telefDt.Numerotelefone?.Trim();
            addUsuar.UserName = login;
            addUsuar.Login = login;
            addUsuar.Userchave = usuar.Userchave;
            return addUsuar;
        }

        private async Task CreateUpdateUserBd(string login,string novaSenha)
        {
            #region Criar User Bd

            var connectionStringSa=AntigoSistema.ConnectionString("sa", "123", "SGRM");

            var checkUser = $"use master select name from sys.syslogins where name='{login.Trim()}'";
            var userDt = await _usuarRepository.GetDataTable(checkUser);
            if (userDt.Rows.Count > 0)
            {
                var cmd1 = $"use master alter login {login.Trim()} with password ='{novaSenha}'";
                var cmd2 = $"use master alter server role [sysadmin] add member {login.Trim()}";
                var cmd3 = $"use master alter login {login.Trim()} enable";
                await _usuarRepository.ConnectExistentUser(connectionStringSa, cmd1);
                await _usuarRepository.ConnectExistentUser(connectionStringSa, cmd2);
                await _usuarRepository.ConnectExistentUser(connectionStringSa, cmd3);
            }
            else
            {
                var criarLogin = $"create login {login.Trim()} with password = '{novaSenha.Trim()}', check_expiration = off, check_policy = off";
                var criarUser = $"create user {login.Trim()} for login {novaSenha.Trim()}";
                await _usuarRepository.ConnectExistentUser(connectionStringSa, criarLogin);
                await _usuarRepository.ConnectExistentUser(connectionStringSa, criarUser);
            }

            #endregion
        }

       

        public async Task<int> GetMaxCodigo()
        {
            int codUsuar = await _usuarRepository.Maxiomo("usuar", "codusar", "");
            return codUsuar;
        }

        public async Task<string> RemoverTelefone(string telefonechave)
        {
            string result;
            var qry = $"delete from Telefone where lTrim(rTrim(telefonechave))='{telefonechave!.Trim()}' select @@ROWCOUNT";
            var telefoneDt = await _telefoneRepository.GetDataTable(qry);
            if (telefoneDt.Rows.Count > 0)
            {
                var resultado = telefoneDt.Rows[0][0].ToString();
                if (resultado != null && resultado.Trim() == "1")
                {
                    result = "O número do telefone foi removido com sucesso";
                }
                else
                {
                    result = "Não foi possivel remover o número do telefone";
                }
            }
            else
            {
                result = "Não foi possivel remover o número do telefone";
            }

            return result;
        }

        public async Task<string> RemoverEmail(string emailchave)
        {
            string result;
            var qry = $"delete from Email where lTrim(rTrim(emailchave))='{emailchave!.Trim()}' select @@ROWCOUNT";
            var emailDt = await _emailRepository.GetDataTable(qry);
            if (emailDt.Rows.Count > 0)
            {
                var resultado = emailDt.Rows[0][0].ToString();
                if (resultado != null && resultado.Trim() == "1")
                {
                    result = "Email removido com sucesso";
                }
                else
                {
                    result = "Não foi possivel remover email";
                }
            }
            else
            {
                result = "Não foi possivel remover email";
            }

            return result;
        }

        public async Task<string> GetActivarUtilizadors(string userchave,string username)
        {
            try
            {
                var qry = $"update AspNetUsers set EmailConfirmed=1 where lTrim(rTrim(userchave))='{userchave.Trim()}'";
                var updated = await _usuarRepository.InsertOrUpdate(qry);
                return updated == "1" ? $"{username} foi activado com sucesso!" : $"Não foi possiver activar {username}";
                
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<Usuar> GetResetSenhas(string userchave)
        {
            try
            {
                if (!string.IsNullOrEmpty(userchave))
                {
                    var qry = $"select * from usuar where lTrim(rTrim(userchave))='{userchave.Trim()}'";
                    var userDt = await _usuarRepository.GetObject(qry);
                    var result = GetUserDt(userDt);
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<string> ResetSenhas(string login,string antigaSenha, string novaSenha)
        {
            try
            {
                if (!string.IsNullOrEmpty(login) && !string.IsNullOrEmpty(novaSenha))
                {
                    

                    var newPassword = GetPassword(novaSenha.Trim());
                    var qry = $"update usuar set password = '{newPassword}', selPriEntrada=1 where lTrim(rTrim(login))= '{login.Trim()}'";
                    var result = await _usuarRepository.InsertOrUpdate(qry);
                    var user = await _usuarRepository.GetUserByUsernameAsync(login);

                    if (user != null)
                    {
                        var mudarSenha = await _usuarRepository.ChangePasswordAsync(user, antigaSenha.Trim(), novaSenha.Trim());
                        if (result == "1" && mudarSenha.Succeeded)
                        {
                            await CreateUpdateUserBd(login, novaSenha);

                            return "A senha foi reiniciado com sucesso";
                        }
                        else
                        {
                            return "Não foi possivel reiniciar senha";
                        }
                    }
                    else
                    {
                        return "O utilizador não existe";
                    }
                    
                         
                    }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<UsuarDto> GetDelegadoByCprm(string cprm)
        {
            try
            {
                if (cprm.Contains("Zamb"))
                {
                    cprm = "Zambézia";
                }
                var qryDelegado = $"select * from usuar where cprm='{cprm.Trim()}' and selectDelegado=1 and estaactivo=0";
                var usuar = await _usuarRepository.GetObject(qryDelegado);
                if (usuar!=null)
                {
                    var user = _mapper.Map<Usuar,UsuarDto>(usuar);
                    return user;
                }
                else
                {
                    return null;
                }
                
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<bool> ResetForgotPasswords(UsuarDto userDto,string token)
        {
            var value = false; 
            try
            {
                var newPassword = GetPassword(userDto.Password.Trim());
                var qry = $"update usuar set password = '{newPassword}', selPriEntrada=1 where lTrim(rTrim(login))= '{userDto.Login.Trim()}'";
                var result = await _usuarRepository.InsertOrUpdate(qry);
                if (result=="1")
                {
                    var user = await _usuarRepository.GetUserByUsernameAsync(userDto.Login.Trim());
                    var resetPasswordResult = await _userManager.ResetPasswordAsync(user, token, userDto.Password.Trim());

                    await CreateUpdateUserBd(userDto.Login.Trim(), userDto.Password.Trim());

                    value= resetPasswordResult.Succeeded;
                }

                return value;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<ApplicationUser> GetUserByLoginAsync(string login)
        {
            var user = await _usuarRepository.GetUserByUsernameAsync(login);
            return user;
        }
        public async Task<bool> UpdateToken(UsuarDto userDto)
        {
            var qry = $"update usuar set resetPasswordToken='{userDto.ResetPasswordToken}', resetPasswordExpiry=convert(datetime,'{userDto.ResetPasswordExpiry:yyyy/MM/dd HH:mm:ss.mmm}') where login='{userDto.Login.Trim()}'";
            var update = await _usuarRepository.InsertOrUpdate(qry);
            return update == "1" ? true : false;
        }

        public async Task<UsuarDto> GetUsuarByLoginObject(string login)
        {
            var qry = $"select * from usuar where lTrim(rTrim(login))='{login.Trim()}'";
            var usuar =await _usuarRepository.GetObject(qry);
            var result= _mapper.Map<Usuar, UsuarDto>(usuar);
            return result;
        }

        private Usuar GetUserDt(Usuar userDt)
        {
            var user = new Usuar();
            user.Userchave = userDt.Userchave?.Trim();
            user.Login = userDt.Login?.Trim();
            user.Username = userDt.Username?.Trim();
            user.Password = GetPasswordDecription(userDt.Password?.Trim());
            return user;
        }


       

        public async Task<SessionDto> ValidarCredenciais(string login, string senha)
        {
            try
            {
                var qry = $"select password from usuar where lTrim(rTrim(login))='{login.Trim()}'";
                var passDt = await _usuarRepository.GetObject(qry);


                var txtKeys = TxtKeys.Key().Trim();
                var password = EncryptDecrypt.RsaDecription(passDt.Password?.Trim(), txtKeys);
                if (string.IsNullOrEmpty(password))
                {
                    throw new TaskCanceledException("Username ou senha errada");
                }

                if (senha.Trim() != password.Trim())
                {
                    throw new TaskCanceledException("Username ou senha errada");
                }

                var queryUtilizador = await _usuarRepository.Consultar(u => u.Login!.Trim() == login.Trim());
                if (queryUtilizador == null)
                {
                    throw new TaskCanceledException("Username ou senha errada");
                }

                var utilizador = queryUtilizador.ToList();
                if (utilizador.Count == 0)
                {
                    throw new TaskCanceledException("Username ou senha errada");
                }

                Usuar usuar = queryUtilizador.Include(rol => rol.IdRolNavigation).First();

                return RetornaSessao(usuar);

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<SignInResult> ValidarCredenciais(LoginDto login)
        {
            var user = await _usuarRepository.GetUserByUsernameAsync(login.Email);
            if (user!=null)
            {
                var result = await _signInManager.CheckPasswordSignInAsync(user, login.Senha, false);
                return result;
            }
            else
            {
                return null;
            }
            
        }

        public async Task<IdentityResult> ApiMudarSenhaAspNet(LoginDto login)
        {
            var user = await _usuarRepository.GetUserByUsernameAsync(login.Email);
            if (user != null)
            {
                var chengePassToken = await _usuarRepository.GetTokePassAsync(user);
                var resetResult = await _userManager.ResetPasswordAsync(user, chengePassToken, login.Senha);
                if (resetResult.Succeeded)
                {

                }

                return resetResult;


            }
            else
            {
                return null;
            }
        }
        

        public async Task<UsuarDto> GetUsuar(string login)
        {
            var qry = $"select * from usuar where lTrim(rTrim(login))='{login.Trim()}'";
            var usuar = await _usuarRepository.GetObject(qry);
            var usuarDto = _mapper.Map<UsuarDto>(usuar);
            return usuarDto;
        }

        public string CreateToken(ApplicationUser user,string rol)
        {
           return _tokenService.CreateToken(user, rol);
        }

        public async Task<UsuarDto> Criar(UsuarDto modelo)
        {
            try
            {
                var usuarModelo = new Usuar();
                modelo.Userchave = Pbl.Stamp();
                var model = GetModelUsuar(modelo);
                model.Password = GetPassword(modelo.Password);
                model.Qcriou = modelo.Qcriou;
                model.Qcdatahora = DateTime.Now;
                model.Qalterou = "";
                model.Qadatahora = Convert.ToDateTime(Pbl.SqlDateTime());

                using (var dbtransaction = _usuarRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        var usuarCriado = await _usuarRepository.Criar(_mapper.Map<Usuar>(model));
                        if (string.IsNullOrEmpty(usuarCriado.Userchave))
                        {
                            throw new TaskCanceledException("Não foi possivel criar utilizador");
                        }

                        var query = await _usuarRepository.Consultar(u => u.Userchave == usuarCriado.Userchave);

                        usuarModelo = query.First();
                        var addUser= GetAddUser(usuarCriado, modelo.Password);
                        var adicionarUser = await _usuarRepository.AddUserAsync(addUser);
                        await CreateUpdateUserBd(modelo.Login, modelo.Password);
                        dbtransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        dbtransaction.Rollback();
                        throw new TaskCanceledException("Erro: " + ex.Message);
                    }
                }
                return _mapper.Map<UsuarDto>(usuarModelo);

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        private AddUser GetAddUser(Usuar usuar,string senha)
        {
            var addUser = new AddUser();
            addUser.Cprm = usuar.Cprm;
            addUser.Emailendereco = usuar.Emails.FirstOrDefault()!.Emailendereco;
            addUser.FirstName = usuar.Username;
            addUser.LastName = usuar.Username;
            addUser.Numerotelefone = usuar.Telefones.FirstOrDefault()!.Numerotelefone;
            addUser.UserName = usuar.Login;
            addUser.Password = senha;
            addUser.Userchave =usuar.Userchave;
            addUser.Login =usuar.Login;
            return addUser;
        }


        public async Task<bool> Editar(UsuarDto modelo)
        {
            #region Editar
            try
            {
                var model = GetModelUsuar(modelo);
                model.Qalterou = modelo.Qalterou;
                model.Qadatahora = modelo.Qadatahora;

                var usuarModelo = _mapper.Map<Usuar>(modelo);
                var usuarEncontrado = await _usuarRepository.Obter(u => u.Userchave == modelo.Userchave);
                if (usuarEncontrado == null)
                {
                    throw new TaskCanceledException("Utilizador não existe");
                }
                #region Passagem de Parametros
                usuarEncontrado.Codusar = usuarModelo.Codusar;
                usuarEncontrado.Userchave = usuarModelo.Userchave;
                usuarEncontrado.Username = model.Username;
                usuarEncontrado.Usaadmin = model.Usaadmin;
                usuarEncontrado.Sexo = model.Sexo;
                usuarEncontrado.Login = model.Login;
                usuarEncontrado.Cprm = model.Cprm;
                usuarEncontrado.SelectCadastro = model.SelectCadastro;
                usuarEncontrado.SelectRecrutamento = model.SelectRecrutamento;
                usuarEncontrado.SelFrecenseamento = model.SelFrecenseamento;
                usuarEncontrado.SelFrecenseador = model.SelFrecenseador;
                usuarEncontrado.SelTecnicoCprm = model.SelTecnicoCprm;
                usuarEncontrado.Selprogramas = model.Selprogramas;
                usuarEncontrado.Pcs = model.Pcs;
                usuarEncontrado.Selpcs = model.Selpcs;
                usuarEncontrado.Selincorp = model.Selincorp;
                usuarEncontrado.Transf = model.Transf;
                usuarEncontrado.Uniselpcs = model.Uniselpcs;
                usuarEncontrado.Uniselincorp = model.Uniselincorp;
                usuarEncontrado.Sitadiam = model.Sitadiam;
                usuarEncontrado.Seltabelas = model.Seltabelas;
                usuarEncontrado.Selrelat = model.Selrelat;
                usuarEncontrado.SelRdiversos = model.SelRdiversos;
                usuarEncontrado.SelRecrutamento = model.SelRecrutamento;
                usuarEncontrado.SelRdeclaracao = model.SelRdeclaracao;
                usuarEncontrado.Seldesmob = model.Seldesmob;
                usuarEncontrado.SelDesmobiliza = model.SelDesmobiliza;
                usuarEncontrado.Seladmin = model.Seladmin;
                usuarEncontrado.SelUtSistema = model.SelUtSistema;
                usuarEncontrado.SelConfRelatorio = model.SelConfRelatorio;
                usuarEncontrado.SelectControlarUtilizadorSistema = model.SelectControlarUtilizadorSistema;
                usuarEncontrado.SelectControlarManceboProvincia = model.SelectControlarManceboProvincia;
                usuarEncontrado.SelRecenProvincia = model.SelRecenProvincia;
                usuarEncontrado.Selpais = model.Selpais;
                usuarEncontrado.SelIncorpMan = model.SelIncorpMan;
                usuarEncontrado.SelDesmobpMan = model.SelDesmobpMan;
                usuarEncontrado.SelControlUser = model.SelControlUser;
                usuarEncontrado.SelPriEntrada = model.SelPriEntrada;
                usuarEncontrado.SelectDelegado = model.SelectDelegado;
                usuarEncontrado.SelMilitar = model.SelMilitar;
                usuarEncontrado.Patente = model.Patente;
                usuarEncontrado.NivelAcademico = model.NivelAcademico;
                usuarEncontrado.Qcriou = usuarEncontrado.Qcriou;
                usuarEncontrado.Qcdatahora = usuarEncontrado.Qcdatahora;
                usuarEncontrado.Qalterou = model.Qalterou;
                usuarEncontrado.Qadatahora = DateTime.Now;
                usuarEncontrado.SelectDeveloper = model.SelectDeveloper;
                usuarEncontrado.Estaactivo = model.Estaactivo;
                usuarEncontrado.SelDirectorA = model.SelDirectorA;
                usuarEncontrado.SelLocalizacaoCprm = model.SelLocalizacaoCprm;
                usuarEncontrado.SelMensagemEnvioSms = model.SelMensagemEnvioSms;
                usuarEncontrado.SelAntigoSistema = model.SelAntigoSistema;
                usuarEncontrado.SelConvocadosParaPcs = model.SelConvocadosParaPcs;
                usuarEncontrado.SelIncorporacao = model.SelIncorporacao;
                usuarEncontrado.SelControlIncorporacao = model.SelControlIncorporacao;
                usuarEncontrado.SelMarcarCompilidoRefratario = model.SelMarcarCompilidoRefratario;
                usuarEncontrado.UserChefeRepart = model.UserChefeRepart;
                usuarEncontrado.SuperUtilizador = model.SuperUtilizador;
                usuarEncontrado.Drm = model.Drm;
                usuarEncontrado.FotoUrl = model.FotoUrl;
                usuarEncontrado.SelEnviarSms = model.SelEnviarSms;
                usuarEncontrado.SelCombatente = model.SelCombatente;
                usuarEncontrado.SelControlarUtilizadorFirmPcs = model.SelControlarUtilizadorFirmPcs;
                usuarEncontrado.RolStamp = model.RolStamp;
                #endregion

                using (var dbtransaction = _usuarRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        bool resposta = await _usuarRepository.Editar(usuarEncontrado);
                        if (!resposta)
                        {
                            throw new TaskCanceledException("Não foi possivel actualizar mancebo");
                        }
                        else
                        {

                            #region Telefone

                            if (model.Telefones != null && model.Telefones.Count > 0)
                            {
                                var telefonesModelo = _mapper.Map<List<Telefone>>(model.Telefones);
                                foreach (var telefone in telefonesModelo)
                                {
                                    var telefoneEncontrado = await _telefoneRepository.Obter(u => u.Telefonechave == telefone.Telefonechave);
                                    if (!string.IsNullOrEmpty(telefone.Telefonechave) && telefoneEncontrado != null)
                                    {
                                        telefoneEncontrado.Numerotelefone = telefone.Numerotelefone;
                                        bool respostaMancdoc = await _telefoneRepository.Editar(telefoneEncontrado);
                                        if (respostaMancdoc)
                                        {

                                        }

                                    }
                                    else if (telefoneEncontrado == null)
                                    {
                                        telefone.Userchave = telefoneEncontrado.Userchave;
                                        var mancdocCriado = await _telefoneRepository.Criar(telefone);

                                        if (mancdocCriado != null)
                                        {

                                        }
                                    }
                                }
                            }

                            #endregion

                            #region Email

                            if (model.Emails != null && model.Emails.Count > 0)
                            {
                                var emailModelo = _mapper.Map<List<Email>>(model.Emails);
                                foreach (var email in emailModelo)
                                {
                                    var emailEncontrado = await _emailRepository.Obter(u => u.Emailchave == email.Emailchave);
                                    if (!string.IsNullOrEmpty(email.Emailchave) && emailEncontrado != null)
                                    {
                                        emailEncontrado.Emailendereco = email.Emailendereco;
                                        bool respostaFormac = await _emailRepository.Editar(emailEncontrado);
                                        if (respostaFormac)
                                        {

                                        }
                                    }
                                    else if (emailEncontrado == null)
                                    {
                                        email.Userchave = emailEncontrado.Userchave;
                                        var formacCriado = await _emailRepository.Criar(email);

                                        if (formacCriado != null)
                                        {

                                        }
                                    }
                                }
                            }

                            #endregion

                            
                            dbtransaction.Commit();
                            return resposta;
                        }
                    }
                    catch (Exception ex)
                    {
                        dbtransaction.Rollback();
                        throw new TaskCanceledException("Erro: " + ex.Message);
                    }
                }
               



            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
            #endregion
        }

        

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var utilizadorEncontrado = await _usuarRepository.Obter(u =>
                    u.Userchave == id.Trim());
                if (utilizadorEncontrado == null)
                {
                    throw new TaskCanceledException("Utilizador nao existe");
                }
                   
                bool resposta = await _usuarRepository.Eliminar(utilizadorEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar utilizador");

                return true;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        private Usuar GetModelUsuar(UsuarDto modelo)
        {
            var usuar = new Usuar();
            usuar.Codusar = modelo.Codusar;
            usuar.Userchave = modelo.Userchave;
            usuar.Username = modelo.Username;
            usuar.Usaadmin = modelo.Usaadmin;
            usuar.Sexo = modelo.Sexo;
            usuar.Login = modelo.Login;
            usuar.Cprm = modelo.Cprm;
            usuar.SelectCadastro = modelo.SelectCadastro;
            usuar.SelectRecrutamento = modelo.SelectRecrutamento;
            usuar.SelFrecenseamento = modelo.SelFrecenseamento;
            usuar.SelFrecenseador = modelo.SelFrecenseador;
            usuar.SelTecnicoCprm = modelo.SelTecnicoCprm;
            usuar.Selprogramas = modelo.Selprogramas;
            usuar.Pcs = modelo.Pcs;
            usuar.Selpcs = modelo.Selpcs;
            usuar.Selincorp = modelo.Selincorp;
            usuar.Transf = modelo.Transf;
            usuar.Uniselpcs = modelo.Uniselpcs;
            usuar.Uniselincorp = modelo.Uniselincorp;
            usuar.Sitadiam = modelo.Sitadiam;
            usuar.Seltabelas = modelo.Seltabelas;
            usuar.Selrelat = modelo.Selrelat;
            usuar.SelRdiversos = modelo.SelRdiversos;
            usuar.SelRecrutamento = modelo.SelRecrutamento;
            usuar.SelRdeclaracao = modelo.SelRdeclaracao;
            usuar.Seldesmob = modelo.Seldesmob;
            usuar.SelDesmobiliza = modelo.SelDesmobiliza;
            usuar.Seladmin = modelo.Seladmin;
            usuar.SelUtSistema = modelo.SelUtSistema;
            usuar.SelConfRelatorio = modelo.SelConfRelatorio;
            usuar.SelectControlarUtilizadorSistema = modelo.SelectControlarUtilizadorSistema;
            usuar.SelectControlarManceboProvincia = modelo.SelectControlarManceboProvincia;
            usuar.SelRecenProvincia = modelo.SelRecenProvincia;
            usuar.Selpais = modelo.Selpais;
            usuar.SelIncorpMan = modelo.SelIncorpMan;
            usuar.SelDesmobpMan = modelo.SelDesmobpMan;
            usuar.SelControlUser = modelo.SelControlUser;
            usuar.SelPriEntrada = modelo.SelPriEntrada;
            usuar.SelectDelegado = modelo.SelectDelegado;
            usuar.SelMilitar = modelo.SelMilitar;
            usuar.Patente = modelo.Patente;
            usuar.NivelAcademico = modelo.NivelAcademico;
            usuar.SelectDeveloper = modelo.SelectDeveloper;
            usuar.Estaactivo = modelo.Estaactivo;
            usuar.SelDirectorA = modelo.SelDirectorA;
            usuar.SelLocalizacaoCprm = modelo.SelLocalizacaoCprm;
            usuar.SelMensagemEnvioSms = modelo.SelMensagemEnvioSms;
            usuar.SelAntigoSistema = modelo.SelAntigoSistema;
            usuar.SelConvocadosParaPcs = modelo.SelConvocadosParaPcs;
            usuar.SelIncorporacao = modelo.SelIncorporacao;
            usuar.SelControlIncorporacao = modelo.SelControlIncorporacao;
            usuar.SelMarcarCompilidoRefratario = modelo.SelMarcarCompilidoRefratario;
            usuar.UserChefeRepart = modelo.UserChefeRepart;
            usuar.SuperUtilizador = modelo.SuperUtilizador;
            usuar.Drm = modelo.Drm;
            usuar.FotoUrl = modelo.FotoUrl;
            usuar.SelEnviarSms = modelo.SelEnviarSms;
            usuar.SelCombatente = modelo.SelCombatente;
            usuar.SelControlarUtilizadorFirmPcs = modelo!.SelControlarUtilizadorFirmPcs;
            usuar.RolStamp = modelo.RolStamp;
            usuar.Telefones = GetTelefone(modelo.Telefone,modelo.Userchave);
            usuar.Emails = GetEmail(modelo.Email, modelo.Userchave);
            return usuar;
        }

        private List<Telefone> GetTelefone(List<TelefoneDto> telefoneList, string userchave)
        {
            var listTelefone = new List<Telefone>();
            if (telefoneList != null)
            {
                foreach (var telefoneDto in telefoneList)
                {
                    var telefone = new Telefone();
                    telefone.Userchave = userchave;
                    telefone.Telefonechave = string.IsNullOrEmpty(telefoneDto.Telefonechave) ? Pbl.Stamp() : telefoneDto.Telefonechave;
                    telefone.Numerotelefone = telefoneDto.Numerotelefone;
                    listTelefone.Add(telefone);
                }
                return listTelefone;
            }
            else
            {
                return listTelefone;
            }
        }

        private List<Email> GetEmail(List<EmailDto> emailList,string userchave)
        {
            var listEmail = new List<Email>();
            if (emailList != null)
            {
                foreach (var emailDto in emailList)
                {
                    var email = new Email();
                    email.Userchave = userchave;
                    email.Emailchave = string.IsNullOrEmpty(emailDto.Emailchave) ? Pbl.Stamp() : emailDto.Emailchave;
                    email.Emailendereco = emailDto.Emailendereco;
                    listEmail.Add(email);
                }
                return listEmail;
            }
            else
            {
                return listEmail;
            }
        }

        private string GetPassword(string password)
        {
            var txtKeys = TxtKeys.Key().Trim();
            var senhaCriptada = EncryptDecrypt.RsaEncrypt(password.Trim(), txtKeys);
            return senhaCriptada;
        }

        private string GetPasswordDecription(string password)
        {
            var txtKeys = TxtKeys.Key().Trim();
            var passwordResult = EncryptDecrypt.RsaDecription(password.Trim(), txtKeys);
            return passwordResult;
        }

        private SessionDto RetornaSessao(Usuar usuar)
        {
            var sessionDto = new SessionDto();
            sessionDto.Userchave = usuar.Userchave;
            sessionDto.NomeCompleto = usuar.Username;
            sessionDto.Login = usuar.Login;
            sessionDto.Cprm = usuar.Cprm;
            sessionDto.Usaadmin = usuar.Usaadmin;
            sessionDto.SelectDeveloper = usuar.SelectDeveloper;
            sessionDto.RolDescricao = usuar.IdRolNavigation.Nome;
            sessionDto.SelectCadastro = usuar.SelectCadastro;
            sessionDto.SelectRecrutamento = usuar.SelectRecrutamento;
            sessionDto.SelFrecenseamento = usuar.SelFrecenseamento;
            sessionDto.SelFrecenseador = usuar.SelFrecenseador;
            sessionDto.SelTecnicoCprm = usuar.SelTecnicoCprm;
            sessionDto.Selprogramas = usuar.Selprogramas;
            sessionDto.Pcs = usuar.Pcs;
            sessionDto.Selpcs = usuar.Selpcs;
            sessionDto.Selincorp = usuar.Selincorp;
            sessionDto.Transf = usuar.Transf;
            sessionDto.Uniselpcs = usuar.Uniselpcs;
            sessionDto.Uniselincorp = usuar.Uniselincorp;
            sessionDto.Sitadiam = usuar.Sitadiam;
            sessionDto.Seltabelas = usuar.Seltabelas;
            sessionDto.Selrelat = usuar.Selrelat;
            sessionDto.SelRdiversos = usuar.SelRdiversos;
            sessionDto.SelRecrutamento = usuar.SelRecrutamento;
            sessionDto.SelRdeclaracao = usuar.SelRdeclaracao;
            sessionDto.Seldesmob = usuar.Seldesmob;
            sessionDto.SelDesmobiliza = usuar.SelDesmobiliza;
            sessionDto.Seladmin = usuar.Seladmin;
            sessionDto.SelUtSistema = usuar.SelUtSistema;
            sessionDto.SelConfRelatorio = usuar.SelConfRelatorio;
            sessionDto.SelectControlarUtilizadorSistema = usuar.SelectControlarUtilizadorSistema;
            sessionDto.SelectControlarManceboProvincia = usuar.SelectControlarManceboProvincia;
            sessionDto.SelRecenProvincia = usuar.SelRecenProvincia;
            sessionDto.Selpais = usuar.Selpais;
            sessionDto.SelIncorpMan = usuar.SelIncorpMan;
            sessionDto.SelDesmobpMan = usuar.SelDesmobpMan;
            sessionDto.SelControlUser = usuar.SelControlUser;
            sessionDto.SelPriEntrada = usuar.SelPriEntrada;
            sessionDto.SelectDelegado = usuar.SelectDelegado;
            sessionDto.SelMilitar = usuar.SelMilitar;
            sessionDto.Estaactivo = usuar.Estaactivo;
            sessionDto.SelDirectorA = (bool)usuar.SelDirectorA;
            sessionDto.SelLocalizacaoCprm = (bool)usuar.SelLocalizacaoCprm;
            sessionDto.SelMensagemEnvioSms = (bool)usuar.SelMensagemEnvioSms;
            sessionDto.SelAntigoSistema = (bool)usuar.SelAntigoSistema;
            sessionDto.SelConvocadosParaPcs = (bool)usuar.SelConvocadosParaPcs;
            sessionDto.SelIncorporacao = (bool)usuar.SelIncorporacao;
            sessionDto.SelControlIncorporacao = (bool)usuar.SelControlIncorporacao;
            sessionDto.SelMarcarCompilidoRefratario = (bool)usuar.SelMarcarCompilidoRefratario;
            sessionDto.UserChefeRepart = (bool)usuar.UserChefeRepart;
            sessionDto.SuperUtilizador = (bool)usuar.SuperUtilizador;
            sessionDto.Drm = (bool)usuar.Drm;
            sessionDto.SelEnviarSms = (bool)usuar.SelEnviarSms;
            sessionDto.SelCombatente = (bool)usuar.SelCombatente;
            sessionDto.SelControlarUtilizadorFirmPcs = (bool)usuar.SelControlarUtilizadorFirmPcs;
            sessionDto.ResetPasswordToken= usuar.ResetPasswordToken;
            sessionDto.ResetPasswordExpiry = usuar.ResetPasswordExpiry.ToString("dd/MM/MM HH:mm:ss");
            sessionDto.ControloUser = GetControloUser(usuar.Userchave);

            return sessionDto;
        }

        private ControloUserSistemaDto GetControloUser(string userchave)
        {
            var qry = $"select * from ControloUserSistema where userchave='{userchave.Trim()}'";
            var cont= _controloUserSistRepository.GetObject(qry).Result;
            return _mapper.Map<ControloUserSistemaDto>(cont);
        }
    }
}
