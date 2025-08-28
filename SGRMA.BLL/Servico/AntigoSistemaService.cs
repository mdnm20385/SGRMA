using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SGRMA.BLL.GetObject.Key;
using SGRMA.BLL.GetObject.Rsa;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.ConexaoAntigoSistema;
using SGRMA.DAL.ConexaoAntigoSistema.AntigoSistemaConexao;
using SGRMA.DAL.Repository;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model.AntigoSistema;

namespace SGRMA.BLL.Servico
{
    public class AntigoSistemaService : IAntigoSistemaService
    {
        private readonly IGenericRepository<Cadastro> _cadastroRepository;
        private readonly IUsuarService _usuarService;
        private readonly DynamicConnection _dynamicConnection = new DynamicConnection();
        private readonly IMapper _mapper;

        public AntigoSistemaService(IGenericRepository<Cadastro> cadastroRepository, IUsuarService usuarService, IMapper mapper)
        {
            _cadastroRepository = cadastroRepository;
            _usuarService = usuarService;
            _mapper = mapper;
        }


        public async Task<List<CadastroDto>> GetDataAntigoSistema(string nimnome, string login, string bd)
        {

            try
            {
                
                    bd = GetBd(bd);
                    var senha = await GetSenha(login);
                    var servidor = "192.168.100.85";

                    var connectionString = _dynamicConnection.GetConnection(servidor, login, senha, bd);
                    var repo = new AntigoSistRepository<Cadastro>(connectionString);
                    var query = (await repo.Consultar()).AsNoTracking();
                    query = CheckInt(nimnome) ? query.Where(n => n.Nim.Equals(Convert.ToInt32(nimnome))) : query.Where(n => n.Nome.Contains(nimnome.Trim()));
                    
                    var resultado = await query.Select(x => new Cadastro
                    {
                        Nim = x.Nim,
                        Nome = x.Nome ?? "",
                        Nomepai = x.Nomepai ?? "",
                        Nomemae = x.Nomemae ?? "",

                        SituacaoRec = x.SituacaoRec ?? 0,
                        DatasituacaoRec = x.DatasituacaoRec ?? DateTime.MinValue,
                        SituacaoClass = x.SituacaoClass ?? 0,
                        DatasituacaoClass = x.DatasituacaoClass ?? DateTime.MinValue,
                        SituacaoDist = x.SituacaoDist ?? 0,
                        DatasituacaoDist = x.DatasituacaoDist ?? DateTime.MinValue,
                        SituacaoRt = x.SituacaoRt ?? 0,
                        DatasituacaoRt = x.DatasituacaoRt ?? DateTime.MinValue,
                        Datanascimento = x.Datanascimento ?? DateTime.MinValue,
                    }).ToListAsync();

                    var resposta= _mapper.Map<List<Cadastro>, List<CadastroDto>>(resultado);

                    return resposta;


                    //AntigoSistema.CriarLogin(login, senha, bd, _cadastroRepository);
                    //string qry;

                    //if (Regex.IsMatch(nimnome, @"^\d+$"))
                    //{
                    //    qry = $"select * from CADASTRO where Nim={nimnome}";
                    //}
                    //else
                    //{
                    //    var nomequote = await _cadastroRepository.CheckSingleQuote(nimnome);
                    //    qry = $"select * from CADASTRO where lower(lTrim(rTrim(Nome))) like '%{nomequote.ToLower().Trim()}%'";
                    //}

                    //var resultDt = await _cadastroRepository.GetDataAntigoSistema(qry, AntigoSistema.ConnectionString(login, senha, bd));


                    //if (resultDt.Rows.Count > 0)
                    //{
                    //    var listCadastro = GetDataCadastros(resultDt);
                    //    return listCadastro;
                    //}
                    //else
                    //{
                    //    return null;
                    //}
            }
            catch(Exception ex)
            {
                throw new TaskCanceledException("Erro: "+ex.Message);
            }

        }

        public bool CheckInt(string parametro)
        {
            long number;
            if (long.TryParse(parametro, out number))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<List<Cadastro>> Lista(string username, string basedados)
        {
            try
            {
                var servidor = "192.168.100.85";
                var senha = await GetSenha(username);

                var connectionString = _dynamicConnection.GetConnection(servidor, username, senha, basedados);
                var repo = new AntigoSistRepository<Cadastro>(connectionString);
                var query = await repo.Consultar();
                var resultado = query.Select(x => new Cadastro
                {
                    Nim = x.Nim,
                    Nome = x.Nome ?? "",
                    Nomepai = x.Nomepai ?? "",
                    Nomemae = x.Nomemae ?? "",

                    SituacaoRec = x.SituacaoRec ?? 0,
                    DatasituacaoRec = x.DatasituacaoRec ?? DateTime.MinValue,
                    SituacaoClass = x.SituacaoClass ?? 0,
                    DatasituacaoClass = x.DatasituacaoClass ?? DateTime.MinValue,
                    SituacaoDist = x.SituacaoDist ?? 0,
                    DatasituacaoDist = x.DatasituacaoDist ?? DateTime.MinValue,
                    SituacaoRt = x.SituacaoRt ?? 0,
                    DatasituacaoRt = x.DatasituacaoRt ?? DateTime.MinValue,
                    Datanascimento = x.Datanascimento ?? DateTime.MinValue,
                });
                return resultado.ToList();

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException("Erro: " + ex.Message);
            }
        }

        public async Task SetLoginAntigoSistema(string login, string bd)
        {
            var senha = await GetSenha(login);
            AntigoSistema.CriarLogin(login, senha, bd, _cadastroRepository);
        }

        public async Task<CadastroSituacaoDto> GetCadastroAntigoSistemas(string nim, string nome, string bd, string login)
        {
            try
            {
                bd = GetBd(bd);
                var servidor = "192.168.100.85";
                var senha = await GetSenha(login);

                var connectionString = _dynamicConnection.GetConnection(servidor, login, senha, bd);
                var repo = new AntigoSistRepository<Cadastro>(connectionString);
                var query = (await repo.Consultar()).AsNoTracking();
                query = CheckInt(nim) ? query.Where(n => n.Nim.Equals(Convert.ToInt32(nim))) : query.Where(n => n.Nome.Contains(nome));
                var resultado = await query.Select(x => new Cadastro
                {
                    Nim = x.Nim,
                    Nome = x.Nome ?? "",
                    Nomepai = x.Nomepai ?? "",
                    Nomemae = x.Nomemae ?? "",

                    SituacaoRec = x.SituacaoRec ?? 0,
                    DatasituacaoRec = x.DatasituacaoRec ?? DateTime.MinValue,
                    SituacaoClass = x.SituacaoClass ?? 0,
                    DatasituacaoClass = x.DatasituacaoClass ?? DateTime.MinValue,
                    SituacaoDist = x.SituacaoDist ?? 0,
                    DatasituacaoDist = x.DatasituacaoDist ?? DateTime.MinValue,
                    SituacaoRt = x.SituacaoRt ?? 0,
                    DatasituacaoRt = x.DatasituacaoRt ?? DateTime.MinValue,
                    Datanascimento = x.Datanascimento ?? DateTime.MinValue,
                }).FirstOrDefaultAsync();

                var listSit = await Situacao(connectionString,resultado);
                return listSit;

                //AntigoSistema.CriarLogin(login, senha, bd, _cadastroRepository);
                //string qry;

                //qry = $"select * from CADASTRO where lower(lTrim(rTrim(Nome)))='{nome!.ToLower().Trim()}' and nim={nim}";
                //var resultDt = await _cadastroRepository.GetDataAntigoSistema(qry, AntigoSistema.ConnectionString(login, senha, bd));
                //if (resultDt.Rows.Count > 0)
                //{
                //    var listCadastro = await Situacao(GetDataCadastros(resultDt)[0], login, senha, bd, resultDt);
                //    return listCadastro;
                //}
                //else
                //{
                //    return null;
                //}
            }
            catch(Exception ex)
            {
                throw new TaskCanceledException("Erro: "+ ex.Message);
            }
        }

        //private async Task<CadastroSituacaoDto> Situacao(string connectionString, Cadastro cad)
        //{
        //    var sitRecRepo = new AntigoSistRepository<SitRec>(connectionString);
        //    var sitClassRepo = new AntigoSistRepository<SitClas>(connectionString);
        //    var sitDistRepo = new AntigoSistRepository<SitDistR>(connectionString);
        //    var sitRtRepo = new AntigoSistRepository<SitRt>(connectionString);
        //    var sitRecQuery = (await sitRecRepo.Consultar()).AsNoTracking();
        //    var sitClassQuery = (await sitClassRepo.Consultar()).AsNoTracking();
        //    var sitDistQuery = (await sitDistRepo.Consultar()).AsNoTracking();
        //    var sitRtQuery = (await sitRtRepo.Consultar()).AsNoTracking();


        //    var cadastroSituacao = new CadastroSituacaoDto();
        //    cadastroSituacao.SituacaoRec = await sitRecQuery.Where(x => x.Codigo.Equals(cad.SituacaoRec)).Select(x => x.Descricao).FirstOrDefaultAsync();
        //    cadastroSituacao.SituacaoClass = await sitClassQuery.Where(x => x.Codigo.Equals(cad.SituacaoClass)).Select(x => x.Descricao).FirstOrDefaultAsync();
        //    cadastroSituacao.SituacaoDist = await sitDistQuery.Where(x => x.Codigo.Equals(cad.SituacaoDist)).Select(x => x.Descricao).FirstOrDefaultAsync();
        //    cadastroSituacao.SituacaoRt = await sitRtQuery.Where(x => x.Codigo.Equals(cad.SituacaoRt)).Select(x => x.Descricao).FirstOrDefaultAsync();

        //    cadastroSituacao.DataSituacaoRec = cad.DatasituacaoRec;
        //    cadastroSituacao.DatasituacaoClass = cad.DatasituacaoClass;
        //    cadastroSituacao.DatasituacaoDist = cad.DatasituacaoDist;
        //    cadastroSituacao.DatasituacaoRt = cad.DatasituacaoRt;
        //    return cadastroSituacao;
        //}


        private async Task<CadastroSituacaoDto> Situacao(string connectionString, Cadastro cad)
        {
            var cadastroSituacao = new CadastroSituacaoDto();

            async Task<string> GetDescricaoAsync<T>(int? codigo, AntigoSistRepository<T> repo) where T : class
            {
                if (codigo == 0)
                    return string.Empty;

                var query = (await repo.Consultar()).AsNoTracking();

                return await query
                    .Where(x => EF.Property<int>(x, "Codigo") == codigo)
                    .Select(x => EF.Property<string>(x, "Descricao"))
                    .FirstOrDefaultAsync() ?? string.Empty;
            }

            cadastroSituacao.SituacaoRec = await GetDescricaoAsync(cad.SituacaoRec, new AntigoSistRepository<SitRec>(connectionString));
            cadastroSituacao.SituacaoClass = await GetDescricaoAsync(cad.SituacaoClass, new AntigoSistRepository<SitClas>(connectionString));
            cadastroSituacao.SituacaoDist = await GetDescricaoAsync(cad.SituacaoDist, new AntigoSistRepository<SitDistR>(connectionString));
            cadastroSituacao.SituacaoRt = await GetDescricaoAsync(cad.SituacaoRt, new AntigoSistRepository<SitRt>(connectionString));
            cadastroSituacao.DataSituacaoRec = cad.DatasituacaoRec;
            cadastroSituacao.DatasituacaoClass = cad.DatasituacaoClass;
            cadastroSituacao.DatasituacaoDist = cad.DatasituacaoDist;
            cadastroSituacao.DatasituacaoRt = cad.DatasituacaoRt;
            return cadastroSituacao;
        }

        private async Task<CadastroSituacaoDto> Situacao(CadastroDto cadastroDto,string login,string senha,string bd,DataTable resultDt)
        {
            #region Situacao

            var cadastroSituacaoDto = new CadastroSituacaoDto();
            if (cadastroDto == null)
            {
                return null;
            }

            var qry1 = $"select Descricao from SITREC where Codigo = {cadastroDto.SituacaoRec}";
            var qry2 = $"select Descricao from SITCLAS where Codigo = {cadastroDto.SituacaoClass}";
            var qry3 = $"select Descricao from SITDISTR where Codigo = {cadastroDto.SituacaoDist}";
            var qry4 = $"select Descricao from SITRT where Codigo = {cadastroDto.SituacaoRt}";
            var sit1 = await _cadastroRepository.GetDataAntigoSistema(qry1, AntigoSistema.ConnectionString(login, senha, bd));
            var sit2 = await _cadastroRepository.GetDataAntigoSistema(qry2, AntigoSistema.ConnectionString(login, senha, bd));
            var sit3 = await _cadastroRepository.GetDataAntigoSistema(qry3, AntigoSistema.ConnectionString(login, senha, bd));
            var sit4 = await _cadastroRepository.GetDataAntigoSistema(qry4, AntigoSistema.ConnectionString(login, senha, bd));

            cadastroSituacaoDto.Nim = cadastroDto.Nim.ToString();
            cadastroSituacaoDto.Nome = cadastroDto.Nome;

            if (sit1.Rows.Count > 0)
            {
                cadastroSituacaoDto.SituacaoRec = sit1.Rows[0]["Descricao"].ToString()!.ToUpper();
                cadastroSituacaoDto.DataSituacaoRec = Convert.ToDateTime(resultDt.Rows[0]["Datasituacao_Rec"]);
            }
            else
            {
                cadastroSituacaoDto.SituacaoRec = "";
                //cadastroSituacaoDto.DataSituacaoRec = null;
            }

            if (sit2.Rows.Count > 0)
            {
                cadastroSituacaoDto.SituacaoClass = sit2.Rows[0]["Descricao"].ToString()!.ToUpper();
                cadastroSituacaoDto.DatasituacaoClass = Convert.ToDateTime(resultDt.Rows[0]["Datasituacao_Class"]);
            }
            else
            {
                cadastroSituacaoDto.SituacaoClass = "";
                //cadastroSituacaoDto.DatasituacaoClass = "";
            }

            if (sit3.Rows.Count > 0)
            {
                cadastroSituacaoDto.SituacaoDist = sit3.Rows[0]["Descricao"].ToString()!.ToUpper();
                cadastroSituacaoDto.DatasituacaoDist = Convert.ToDateTime(resultDt.Rows[0]["Datasituacao_Dist"]);
            }
            else
            {
                cadastroSituacaoDto.SituacaoDist = "";
                //cadastroSituacaoDto.DatasituacaoDist = "";
            }

            if (sit4.Rows.Count > 0)
            {
                cadastroSituacaoDto.SituacaoRt = sit4.Rows[0]["Descricao"].ToString()!.ToUpper();
                cadastroSituacaoDto.DatasituacaoRt = Convert.ToDateTime(resultDt.Rows[0]["Datasituacao_RT"]);
            }
            else
            {
                cadastroSituacaoDto.SituacaoRt = "";
                //cadastroSituacaoDto.DatasituacaoRt = "";
            }

            //if (!string.IsNullOrEmpty(cadastroSituacaoDto.DataSituacaoRec) &&
            //    !string.IsNullOrEmpty(cadastroSituacaoDto.DatasituacaoRt))
            //{
            //    if (Convert.ToDateTime(cadastroSituacaoDto.DataSituacaoRec) >
            //        Convert.ToDateTime(cadastroSituacaoDto.DatasituacaoRt))
            //    {
            //        cadastroSituacaoDto.SituacaoRt = "";
            //        //cadastroSituacaoDto.DatasituacaoRt = "";
            //    }
            //}
            if (Convert.ToDateTime(cadastroSituacaoDto.DataSituacaoRec) >
                Convert.ToDateTime(cadastroSituacaoDto.DatasituacaoRt))
            {
                cadastroSituacaoDto.SituacaoRt = "";
                //cadastroSituacaoDto.DatasituacaoRt = "";
            }

            return cadastroSituacaoDto;

            #endregion
        }

        private string GetBd(string bd)
        {
            var provincia = string.Empty;
            if (bd == "Cabo Delgado")
            {
                provincia = "CaboDelgado";
            }
            else if (bd == "Niassa")
            {
                provincia = "Niassa";
            }
            else if (bd == "Nampula")
            {
                provincia = "Nampula";
            }
            else if (bd == "Zambezia")
            {
                provincia = "Zambezia";
            }
            else if (bd == "Tete")
            {
                provincia = "Tete";
            }
            else if (bd == "Manica")
            {
                provincia = "Manica";
            }
            else if (bd == "Sofala")
            {
                provincia = "Sofala";
            }
            else if (bd == "Inhambane")
            {
                provincia = "Inhambane";
            }
            else if (bd == "Gaza")
            {
                provincia = "Gaza";
            }
            else if (bd == "Provincia de Maputo")
            {
                provincia = "MaputoProvincia";
            }
            else if (bd == "Cidade de Maputo")
            {
                provincia = "MaputoCidade";
            }

            return provincia;
        }

        private List<CadastroDto> GetDataCadastros(DataTable table)
        {
            var listCadastro = new List<CadastroDto>();
            foreach (DataRow dr in table.Rows)
            {
                var cadastro = new CadastroDto();
                cadastro.Nim = Convert.ToInt32(dr["nim"]);
                cadastro.Nome = dr["nome"].ToString();
                cadastro.Nomepai = dr["nomepai"].ToString();
                cadastro.Nomemae = dr["nomemae"].ToString();
                cadastro.Sexo = dr["sexo"].ToString();
                cadastro.SituacaoRec = Convert.ToInt32(dr["Situacao_Rec"]);
                cadastro.DatasituacaoRec = Convert.ToDateTime(dr["Datasituacao_Rec"]);
                //cadastro.SituacaoClass = Convert.ToInt32(dr["Situacao_Class"]);
                cadastro.SituacaoClass = dr["Situacao_Class"] != DBNull.Value ? Convert.ToInt32(dr["Situacao_Class"]) : 0;

                cadastro.DatasituacaoClass = dr["Datasituacao_Class"] != DBNull.Value ? Convert.ToDateTime(dr["Datasituacao_Class"]) : Convert.ToDateTime("01/01/1753");

                cadastro.SituacaoDist = dr["Situacao_Dist"] != DBNull.Value ? Convert.ToInt32(dr["Situacao_Dist"]) : 0;

                cadastro.DatasituacaoDist = dr["Datasituacao_Dist"] != DBNull.Value ? Convert.ToDateTime(dr["Datasituacao_Dist"]) : Convert.ToDateTime("01/01/1753");


                cadastro.SituacaoRt = dr["Situacao_RT"] != DBNull.Value ? Convert.ToInt32(dr["Situacao_RT"]) : 0;

                cadastro.DatasituacaoRt = dr["Datasituacao_RT"] != DBNull.Value ? Convert.ToDateTime(dr["Datasituacao_RT"]) : Convert.ToDateTime("01/01/1753");

                cadastro.Datanascimento = dr["Datanascimento"] != DBNull.Value ? Convert.ToDateTime(dr["Datanascimento"]) : Convert.ToDateTime("01/01/1753");


                
                listCadastro.Add(cadastro);

            }
            return listCadastro;
        }

        private async Task<string> GetSenha(string login)
        {
            try
            {
                var usuarDto = await _usuarService.GetUsuarByLoginObject(login);
                if (usuarDto == null)
                {
                    throw new TaskCanceledException("O utilizador não existe");
                }

                var txtKeys = TxtKeys.Key().Trim();
                var password = EncryptDecrypt.RsaDecription(usuarDto.Password, txtKeys);
                return password;
            }
            catch(Exception ex) 
            {
                throw new TaskCanceledException(ex.Message);
            }
        }
    }
}
