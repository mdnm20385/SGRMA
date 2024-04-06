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
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        public UsuarService(IGenericRepository<Usuar> usuarRepository, IMapper mapper, IProvService provService, IAuxiliarService auxiliarService, INivelService nivelService, IGenericRepository<Telefone> telefoneRepository, IGenericRepository<Email> emailRepository, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITokenService tokenService)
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

                qry = !string.IsNullOrEmpty(nome) ? $@" select * from usuar where lTrim(rTrim(username)) like '%{nome}%' order by username " : $@"select * from usuar order by username ";


                //var usuarList = await _usuarRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = await ConvertToPaginationUsuarDto(usuarList);
                var usuarDt = await _usuarRepository.GetDataTable(qry);
                var result = await GetUsuarDt(usuarDt);
                return result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<UsuarDto>> GetUsuarDt(DataTable table)
        {
            var usuarList=new List<UsuarDto>();
            foreach (var dr in table.AsEnumerable())
            {
                var usuar=GetUser(dr);
                usuarList.Add(usuar);
            }
            return usuarList;
        }

        private UsuarDto GetUser(DataRow dr)
        {
            var usuarDto = new UsuarDto();
            usuarDto.Codusar = !string.IsNullOrEmpty(dr["codusar"].ToString()) ? Convert.ToDecimal(dr["codusar"]) : 0;
            usuarDto.Userchave = dr["userchave"].ToString();
            usuarDto.Username = dr["username"].ToString();
            usuarDto.Usaadmin = Convert.ToBoolean(dr["usaadmin"]);
            usuarDto.Sexo = dr["sexo"].ToString();
            usuarDto.Sexochave = dr["sexo"].ToString() == "Masculino" ? "1" : "2";
            usuarDto.Login = dr["login"].ToString();
            usuarDto.Cprm = dr["cprm"].ToString();
            usuarDto.Cprmchave = _provService.GetProvchaves(dr["cprm"].ToString()).Result;
            usuarDto.SelectCadastro = Convert.ToBoolean(dr["selectCadastro"]);
            usuarDto.SelectRecrutamento = Convert.ToBoolean(dr["selectRecrutamento"]);
            usuarDto.SelFrecenseamento = Convert.ToBoolean(dr["selFrecenseamento"]);
            usuarDto.SelFrecenseador = Convert.ToBoolean(dr["selFrecenseador"]);
            usuarDto.SelTecnicoCprm = Convert.ToBoolean(dr["selTecnicoCprm"]);
            usuarDto.Selprogramas = Convert.ToBoolean(dr["selprogramas"]);
            usuarDto.Pcs = Convert.ToBoolean(dr["pcs"]);
            usuarDto.Selpcs = Convert.ToBoolean(dr["selpcs"]);
            usuarDto.Selincorp = Convert.ToBoolean(dr["selincorp"]);
            usuarDto.Transf = Convert.ToBoolean(dr["transf"]);
            usuarDto.Uniselpcs = Convert.ToBoolean(dr["uniselpcs"]);
            usuarDto.Uniselincorp = Convert.ToBoolean(dr["uniselincorp"]);
            usuarDto.Sitadiam = Convert.ToBoolean(dr["sitadiam"]);
            usuarDto.Seltabelas = Convert.ToBoolean(dr["seltabelas"]);
            usuarDto.Selrelat = Convert.ToBoolean(dr["selrelat"]);
            usuarDto.SelRdiversos = Convert.ToBoolean(dr["selRdiversos"]);
            usuarDto.SelRecrutamento = Convert.ToBoolean(dr["selRecrutamento"]);
            usuarDto.SelRdeclaracao = Convert.ToBoolean(dr["selRdeclaracao"]);
            usuarDto.Seldesmob = Convert.ToBoolean(dr["seldesmob"]);
            usuarDto.SelDesmobiliza = Convert.ToBoolean(dr["selDesmobiliza"]);
            usuarDto.Seladmin = Convert.ToBoolean(dr["seladmin"]);
            usuarDto.SelUtSistema = Convert.ToBoolean(dr["selUtSistema"]);
            usuarDto.SelConfRelatorio = Convert.ToBoolean(dr["selConfRelatorio"]);
            usuarDto.SelectControlarUtilizadorSistema = Convert.ToBoolean(dr["selectControlarUtilizadorSistema"]);
            usuarDto.SelectControlarManceboProvincia = Convert.ToBoolean(dr["selectControlarManceboProvincia"]);
            usuarDto.SelRecenProvincia = Convert.ToBoolean(dr["selRecenProvincia"]);
            usuarDto.Selpais = Convert.ToBoolean(dr["selpais"]);
            usuarDto.SelIncorpMan = Convert.ToBoolean(dr["selIncorpMan"]);
            usuarDto.SelDesmobpMan = Convert.ToBoolean(dr["selDesmobpMan"]);
            usuarDto.SelControlUser = Convert.ToBoolean(dr["selControlUser"]);
            usuarDto.SelPriEntrada = Convert.ToBoolean(dr["selPriEntrada"]);
            usuarDto.SelectDelegado = Convert.ToBoolean(dr["selectDelegado"]);
            usuarDto.SelMilitar = Convert.ToBoolean(dr["selMilitar"]);
            usuarDto.Patente = dr["patente"].ToString();
            usuarDto.Patentechave = _auxiliarService.GetAuxiliarChaveByDesc(dr["patente"].ToString()).Result;
            usuarDto.NivelAcademico = dr["nivelAcademico"].ToString();
            usuarDto.NivelAcademicochave = _nivelService.GetNivelDesc(dr["nivelAcademico"].ToString()).Result;
            usuarDto.Qcriou = dr["qcriou"].ToString();
            usuarDto.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
            usuarDto.Qalterou = dr["qalterou"].ToString();
            usuarDto.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
            usuarDto.SelectDeveloper = Convert.ToBoolean(dr["selectDeveloper"]);
            usuarDto.Estaactivo = Convert.ToBoolean(dr["estaactivo"]);
            usuarDto.SelDirectorA = Convert.ToBoolean(dr["selDirector_a"]);
            usuarDto.SelLocalizacaoCprm = Convert.ToBoolean(dr["selLocalizacaoCprm"]);
            usuarDto.SelMensagemEnvioSms = Convert.ToBoolean(dr["selMensagemEnvioSms"]);
            usuarDto.SelAntigoSistema = Convert.ToBoolean(dr["selAntigoSistema"]);
            usuarDto.SelConvocadosParaPcs = Convert.ToBoolean(dr["selConvocadosParaPcs"]);
            usuarDto.SelIncorporacao = Convert.ToBoolean(dr["selIncorporacao"]);
            usuarDto.SelControlIncorporacao = Convert.ToBoolean(dr["selControlIncorporacao"]);
            usuarDto.SelMarcarCompilidoRefratario = Convert.ToBoolean(dr["selMarcarCompilidoRefratario"]);
            usuarDto.UserChefeRepart = Convert.ToBoolean(dr["userChefeRepart"]);
            usuarDto.SuperUtilizador = Convert.ToBoolean(dr["superUtilizador"]);
            usuarDto.Drm = Convert.ToBoolean(dr["drm"]);
            usuarDto.SelEnviarSms = Convert.ToBoolean(dr["selEnviarSms"]);
            usuarDto.SelCombatente = Convert.ToBoolean(dr["selCombatente"]);
            usuarDto.SelControlarUtilizadorFirmPcs = Convert.ToBoolean(dr["selControlarUtilizadorFirmPcs"]);
            usuarDto.RolStamp = dr["rolStamp"].ToString();
            //usuarDto.Acessos = GetAcesso(dr["userchave"].ToString());
            //usuarDto.ControloUserFormularios = GetControloUserForm(dr["userchave"].ToString());
            //usuarDto.Controlos = GetControls(dr["userchave"].ToString());
            usuarDto.Email = GetEmails(dr["userchave"].ToString());
            usuarDto.Telefone = GetTelefones(dr["userchave"].ToString());
            return usuarDto;
        }

        private async Task<PaginationResponse<List<UsuarDto>>> ConvertToPaginationUsuarDto(DAL.Repository.PaginationResponse<List<Usuar>> usuarList)
        {
            var data = GetConvertToUsuarDto(usuarList.Data);
            var result = new PaginationResponse<List<UsuarDto>>(usuarList.TotalCount, data, usuarList.CurrentPageNumber, usuarList.PageSize);

            return result;
        }

        private List<UsuarDto> GetConvertToUsuarDto(List<Usuar> usuarList)
        {
            var listUsuars = new List<UsuarDto>();
            foreach (var usuar in usuarList)
            {
                var usuarDto = GetUsuar(usuar);
                listUsuars.Add(usuarDto);
            }
            return listUsuars;
        }

        private UsuarDto GetUsuar(Usuar usuar)
        {
            var usuarDto = new UsuarDto();

            usuarDto.Codusar = usuar.Codusar;
            usuarDto.Userchave = usuar.Userchave;
            usuarDto.Username = usuar.Username;
            usuarDto.Usaadmin = usuar.Usaadmin;
            usuarDto.Sexo = usuar.Sexo;
            usuarDto.Sexochave = usuar.Sexo== "Masculino" ? "1" : "2";
            usuarDto.Login = usuar.Login;
            usuarDto.Cprm = usuar.Cprm;
            usuarDto.Cprmchave =  _provService.GetProvchaves(usuar.Cprm).Result;
            usuarDto.SelectCadastro = usuar.SelectCadastro; 
            usuarDto.SelectRecrutamento = usuar.SelectRecrutamento;
            usuarDto.SelFrecenseamento = usuar.SelFrecenseamento;
            usuarDto.SelFrecenseador = usuar.SelFrecenseador;
            usuarDto.SelTecnicoCprm = usuar.SelTecnicoCprm;
            usuarDto.Selprogramas = usuar.Selprogramas;
            usuarDto.Pcs = usuar.Pcs;
            usuarDto.Selpcs = usuar.Selpcs;
            usuarDto.Selincorp = usuar.Selincorp;
            usuarDto.Transf = usuar.Transf;
            usuarDto.Uniselpcs = usuar.Uniselpcs;
            usuarDto.Uniselincorp = usuar.Uniselincorp;
            usuarDto.Sitadiam = usuar.Sitadiam;
            usuarDto.Seltabelas = usuar.Seltabelas;
            usuarDto.Selrelat = usuar.Selrelat;
            usuarDto.SelRdiversos = usuar.SelRdiversos;
            usuarDto.SelRecrutamento = usuar.SelRecrutamento;
            usuarDto.SelRdeclaracao = usuar.SelRdeclaracao;
            usuarDto.Seldesmob = usuar.Seldesmob;
            usuarDto.SelDesmobiliza = usuar.SelDesmobiliza;
            usuarDto.Seladmin = usuar.Seladmin;
            usuarDto.SelUtSistema = usuar.SelUtSistema;
            usuarDto.SelConfRelatorio = usuar.SelConfRelatorio;
            usuarDto.SelectControlarUtilizadorSistema = usuar.SelectControlarUtilizadorSistema;
            usuarDto.SelectControlarManceboProvincia = usuar.SelectControlarManceboProvincia;
            usuarDto.SelRecenProvincia = usuar.SelRecenProvincia;
            usuarDto.Selpais = usuar.Selpais;
            usuarDto.SelIncorpMan = usuar.SelIncorpMan;
            usuarDto.SelDesmobpMan = usuar.SelDesmobpMan;
            usuarDto.SelControlUser = usuar.SelControlUser;
            usuarDto.SelPriEntrada = usuar.SelPriEntrada;
            usuarDto.SelectDelegado = usuar.SelectDelegado;
            usuarDto.SelMilitar = usuar.SelMilitar;
            usuarDto.Patente = usuar.Patente;
            usuarDto.Patentechave= _auxiliarService.GetAuxiliarChaveByDesc(usuar.Patente).Result;
            usuarDto.NivelAcademico = usuar.NivelAcademico;
            usuarDto.NivelAcademicochave = _nivelService.GetNivelDesc(usuar.NivelAcademico).Result;
            usuarDto.Qcriou = usuar.Qcriou;
            usuarDto.Qcdatahora = usuar.Qcdatahora;
            usuarDto.Qalterou = usuar.Qalterou;
            usuarDto.Qadatahora = usuar.Qadatahora;
            usuarDto.SelectDeveloper = usuar.SelectDeveloper;
            usuarDto.Estaactivo = usuar.Estaactivo;
            usuarDto.SelDirectorA = usuar.SelDirectorA;
            usuarDto.SelLocalizacaoCprm = usuar.SelLocalizacaoCprm;
            usuarDto.SelMensagemEnvioSms = usuar.SelMensagemEnvioSms;
            usuarDto.SelAntigoSistema = usuar.SelAntigoSistema;
            usuarDto.SelConvocadosParaPcs = usuar.SelConvocadosParaPcs;
            usuarDto.SelIncorporacao = usuar.SelIncorporacao;
            usuarDto.SelControlIncorporacao = usuar.SelControlIncorporacao;
            usuarDto.SelMarcarCompilidoRefratario = usuar.SelMarcarCompilidoRefratario;
            usuarDto.UserChefeRepart = usuar.UserChefeRepart;
            usuarDto.SuperUtilizador = usuar.SuperUtilizador;
            usuarDto.Drm = usuar.Drm;
            usuarDto.FotoUrl = usuar.FotoUrl;
            usuarDto.SelEnviarSms = usuar.SelEnviarSms;
            usuarDto.SelCombatente = usuar.SelCombatente;
            usuarDto.SelControlarUtilizadorFirmPcs = usuar.SelControlarUtilizadorFirmPcs;
            usuarDto.RolStamp = usuar.RolStamp;
            usuarDto.Acessos = GetAcesso(usuar.Userchave);
            usuarDto.ControloUserFormularios = GetControloUserForm(usuar.Userchave);
            usuarDto.Controlos = GetControls(usuar.Userchave);
            usuarDto.Email = GetEmails(usuar.Userchave);
            usuarDto.Telefone = GetTelefones(usuar.Userchave);


            return usuarDto;
        }

        private List<TelefoneDto> GetTelefones(string userchave)
        {
            var emailList = new List<TelefoneDto>();
            var qry = $"select * from Telefone where userchave='{userchave!.Trim()}'";
            var emailDt = _usuarRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in emailDt.Rows)
            {
                var telefoneDto = new TelefoneDto();
                telefoneDto.Telefonechave = dr["telefonechave"].ToString();
                telefoneDto.Numerotelefone = dr["numerotelefone"].ToString();
                telefoneDto.Userchave = dr["userchave"].ToString();
                emailList.Add(telefoneDto);
            }

            return emailList;
        }

        private List<EmailDto> GetEmails(string userchave)
        {
            var emailList = new List<EmailDto>();
            var qry = $"select * from Email where userchave='{userchave!.Trim()}'";
            var emailDt = _usuarRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in emailDt.Rows)
            {
                var emailDto = new EmailDto();
                emailDto.Emailchave= dr["emailchave"].ToString();
                emailDto.Emailendereco= dr["emailendereco"].ToString();
                emailDto.Userchave = dr["userchave"].ToString();
                emailList.Add(emailDto);
            }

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
                    descricao = "Zambézia";
                }

                cond = cond + $" and lTrim(rTrim(cprm))='{descricao}' and estaactivo=0 and selectDeveloper<>1";

                var qry = $"select * from usuar where {cond}";
                var dt = await _usuarRepository.GetDataTable(qry);
                var usuar = new UsuarDto();
                var usuarList = GetObjectInstance.ConvertDataTable(dt, usuar);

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
            var dt = await _usuarRepository.GetDataTable(qry.Trim());
            var usuar = new UsuarDto();
            var usuarList = GetObjectInstance.ConvertDataTable(dt, usuar)[0];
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
            var passDt = await _usuarRepository.GetDataTable(qry);
            var txtKeys = TxtKeys.Key().Trim();
            var password = EncryptDecrypt.RsaDecription(passDt.Rows[0]["password"].ToString(), txtKeys);
            if (string.IsNullOrEmpty(password))
            {
                throw new TaskCanceledException("Username ou senha errada");
            }

            return password;
        }

        public async Task<List<UsuarDto>> GetDelegado(string login)
        {
            var qry = $"select * from usuar where lTrim(rTrim(login))='{login.Trim()}' and estaactivo=0";
            var userDt = await _usuarRepository.GetDataTable(qry);
            if (userDt.Rows.Count > 0)
            {
                var qryDelegado = $"select * from usuar where cprm='{userDt.Rows[0]["cprm"].ToString()!.Trim()}' and selectDelegado=1 and estaactivo=0";
                var usuarDelDt = await _usuarRepository.GetDataTable(qryDelegado);
                var usuarDto = UsuarDelegado(usuarDelDt);
                return usuarDto;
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
            var userDt = await _usuarRepository.GetDataTable(qryUser);
            var rolDt = await _usuarRepository.GetDataTable(qryRole);
            if (userDt.Rows.Count == 0)
            {
                return "Não foi encontrado nenhum utilizador";
            }
            else
            {
                var rolstramp = rolDt.Rows[0]["rolStamp"].ToString();
                var userchave = userDt.Rows[0]["userchave"].ToString();
                var qryAssociar = $"update usuar set rolStamp='{rolstramp!.Trim()}' where userchave='{userchave!.Trim()}'";
                var insert = _usuarRepository.GetDataTable(qryAssociar);
                return $"Utilizador(a) {nome!.Trim()} associado(a) com sucesso";
            }

            


        }

        public async Task<string> Mudarsenhas(string login, string senhaActual, string novaSenha, string confirmarSenha)
        {
            try
            {
                var qry = $"select * from usuar where lTrim(rTrim(login))='{login.Trim()}'";
                var passDt = await _usuarRepository.GetDataTable(qry);


                var txtKeys = TxtKeys.Key().Trim();
                var password = EncryptDecrypt.RsaDecription(passDt.Rows[0]["password"].ToString(), txtKeys);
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
                        await CriarUserBd(login, novaSenha);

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
                    await CriarUserBd(login, novaSenha);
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
            var utiDt = await _usuarRepository.GetDataTable(qryUser);
            var addUsuar = new AddUser();
            addUsuar.Cprm = utiDt.Rows[0]["Cprm"].ToString();
            var qryEmail = $"select * from email where userchave='{utiDt.Rows[0]["userchave"].ToString()!.Trim()}'";
            var emaiDt = await _usuarRepository.GetDataTable(qryEmail);
            addUsuar.Emailendereco = emaiDt.Rows[0]["Emailendereco"].ToString();
            addUsuar.FirstName = utiDt.Rows[0]["Username"].ToString();
            addUsuar.LastName = utiDt.Rows[0]["Username"].ToString();
            var qryTelef = $"select * from email where userchave='{utiDt.Rows[0]["userchave"].ToString()!.Trim()}'";
            var telefDt = await _usuarRepository.GetDataTable(qryTelef);
            addUsuar.Numerotelefone = telefDt.Rows[0]["Numerotelefone"].ToString();
            addUsuar.UserName = login;
            addUsuar.Login = login;
            addUsuar.Userchave = utiDt.Rows[0]["Userchave"].ToString();
            return addUsuar;
        }

        private async Task CriarUserBd(string login,string novaSenha)
        {
            #region Criar User Bd

            var checkUser = $"use master select name from sys.syslogins where name='{login.Trim()}'";
            var userDt = await _usuarRepository.GetDataTable(checkUser);
            if (userDt.Rows.Count > 0)
            {
                var cmd1 = $"use master alter login {login.Trim()} with password ='{novaSenha}'";
                var cmd2 = $"use master alter server role [sysadmin] add member {login.Trim()}";
                var cmd3 = $"use master alter login {login.Trim()} enable";
                await _usuarRepository.ConnectExistentUser(AntigoSistema.ConnectionString("sa", "123", "SGRM"), cmd1);
                await _usuarRepository.ConnectExistentUser(AntigoSistema.ConnectionString("sa", "123", "SGRM"), cmd2);
                await _usuarRepository.ConnectExistentUser(AntigoSistema.ConnectionString("sa", "123", "SGRM"), cmd3);
            }
            else
            {
                var criarLogin = $"create login {login.Trim()} with password = '{novaSenha.Trim()}', check_expiration = off, check_policy = off";
                var criarUser = $"create user {login.Trim()} for login {novaSenha.Trim()}";
                await _usuarRepository.ConnectExistentUser(AntigoSistema.ConnectionString("sa", "123", "SGRM"), criarLogin);
                await _usuarRepository.ConnectExistentUser(AntigoSistema.ConnectionString("sa", "123", "SGRM"), criarUser);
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
                    var userDt = await _usuarRepository.GetDataTable(qry);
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
                            await CriarUserBd(login, novaSenha);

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

        public async Task<List<UsuarDto>> GetDelegadoByCprm(string cprm)
        {
            try
            {
                if (cprm.Contains("Zamb"))
                {
                    cprm = "Zambézia";
                }
                var qryDelegado = $"select * from usuar where cprm='{cprm.Trim()}' and selectDelegado=1 and estaactivo=0";
                var usuarDelDt = await _usuarRepository.GetDataTable(qryDelegado);
                var usuarDto = UsuarDelegado(usuarDelDt);
                return usuarDto;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        private Usuar GetUserDt(DataTable userDt)
        {
            var userList = new List<Usuar>();
            foreach (var dr in userDt.AsEnumerable())
            {
                var user=new Usuar();
                user.Userchave = dr["userchave"].ToString();
                user.Login = dr["login"].ToString();
                user.Username = dr["username"].ToString();
                user.Password = GetPasswordDecription(dr["password"].ToString());
                userList.Add(user);
            }
            var result = userList[0];
            return result;
        }

        


        private List<UsuarDto> UsuarDelegado(DataTable usuarDelDt)
        {
            List<UsuarDto> usuarList = new List<UsuarDto>();
            var usuar = new UsuarDto();
            if (usuarDelDt.Rows.Count > 0)
            {
                usuar.Username = usuarDelDt.Rows[0]["username"].ToString();
                usuar.Userchave = usuarDelDt.Rows[0]["userchave"].ToString();
                usuarList.Add(usuar);
            }
            return usuarList;
        }


        public async Task<SessionDto> ValidarCredenciais(string login, string senha)
        {
            try
            {
                var qry = $"select password from usuar where lTrim(rTrim(login))='{login.Trim()}'";
                var passDt = await _usuarRepository.GetDataTable(qry);


                var txtKeys = TxtKeys.Key().Trim();
                var password = EncryptDecrypt.RsaDecription(passDt.Rows[0]["password"].ToString(), txtKeys);
                if (string.IsNullOrEmpty(password))
                {
                    throw new TaskCanceledException("Username ou senha errada");
                }

                if (senha.Trim() != password.Trim())
                {
                    throw new TaskCanceledException("Username ou senha errada");
                }

                var queryUtilizador = await _usuarRepository.Consultar(u => u.Login.Trim() == login.Trim());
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

        public string CreateToken(ApplicationUser user)
        {
           return _tokenService.CreateToken(user);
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
            addUser.UserName = usuar.Username;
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


            return sessionDto;
        }

    }
}
