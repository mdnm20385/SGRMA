using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class ManceboService : IManceboService
    {
        private readonly IGenericRepository<Mancebo> _manceboRepository;
        private readonly IGenericRepository<Mancdoc> _mancdocRepository;
        private readonly IGenericRepository<Formac> _formacRepository;
        private readonly IGenericRepository<Manclingua> _manclinguaRepository;
        private readonly IGenericRepository<Mancfam> _mancfamRepository;
        private readonly IGenericRepository<Pic> _picRepository;
        private readonly IMapper _mapper;
        private readonly IPaisService _paisService;
        private readonly IProvService _provService;
        private readonly IDistritoService _distritoService;
        private readonly IPostoAdministrativoService _padService;
        private readonly ILocalidService _localidService;
        private readonly IDocService _docService;
        private readonly ISitService _sitService;
        private readonly ICursoService _cursoService;
        private readonly IUnidadeService _unidadeService;
        private readonly INivelService _nivelService;


        public ManceboService(IGenericRepository<Mancebo> manceboRepository, IMapper mapper, IProvService provService, IDistritoService distritoService, IPostoAdministrativoService padService, ILocalidService localidService, IDocService docService, ISitService sitService, ICursoService cursoService, IUnidadeService unidadeService, IPaisService paisService, INivelService nivelService, IGenericRepository<Mancdoc> mancdocRepository, IGenericRepository<Formac> formacRepository, IGenericRepository<Manclingua> manclinguaRepository, IGenericRepository<Mancfam> mancfamRepository, IGenericRepository<Pic> picRepository)
        {
            _manceboRepository = manceboRepository;
            _mapper = mapper;
            _provService = provService;
            _distritoService = distritoService;
            _padService = padService;
            _localidService = localidService;
            _docService = docService;
            _sitService = sitService;
            _cursoService = cursoService;
            _unidadeService = unidadeService;
            _paisService = paisService;
            _nivelService = nivelService;
            _mancdocRepository = mancdocRepository;
            _formacRepository = formacRepository;
            _manclinguaRepository = manclinguaRepository;
            _mancfamRepository = mancfamRepository;
            _picRepository = picRepository;
        }
//        public async Task<List<ManceboDto>> Lista()
//        {
//            try
//            {
//                var listaMancebo = await _manceboRepository.Consultar();
//                var listaMancebos = GetMancebo(listaMancebo);
////;                return _mapper.Map<List<ManceboDto>>(listaMancebo.ToList());
//                return listaMancebos;
//            }
//            catch
//            {
//                throw;
//            }
//        }

        public async Task<List<ManceboDto>> Lista()
        {
            List<ManceboDto> manceboList = null;
            try
            {
                    var qry = "select top 15 * from mancebo";
                    var manceboDt = await _manceboRepository.GetDataTable(qry);
                    var manceboDto = new ManceboDto();
                    manceboList = GetObjectInstance.ConvertDataTable(manceboDt, manceboDto);
                    return manceboList;

            }
            catch
            {
                throw;
            }
        }

        public async Task<List<ManceboDto>> GetSituacao()
        {
            try
            {
                var table = new DataTable();
                table.Clear();
                table.Columns.Add("situacao", typeof(string));
                table.Rows.Add("Aguarda Classificação");
                table.Rows.Add("Alistado");
                table.Rows.Add("Compelido");
                table.Rows.Add("Conscrito");
                table.Rows.Add("Desmobilizado");
                table.Rows.Add("Inapto");
                table.Rows.Add("Pronto a Classificar");
                table.Rows.Add("Pronto a Incorporar");
                table.Rows.Add("Recruta Incorporado");
                table.Rows.Add("Refratario");
                table.Rows.Add("Reserva de Disponibilidade");


                var dt = table;
                var manceboDto = new ManceboDto();
                var manceboList = GetObjectInstance.ConvertDataTable(dt, manceboDto);

                return manceboList;

            }
            catch
            {
                throw;
            }
        }

        public async Task<List<ManceboDto>> GetMancebo(string nimNome)
        {
            List<ManceboDto> manceboList = null;
            try
            {
                if (!string.IsNullOrEmpty(nimNome))
                {
                    var cond = CheckInt(nimNome) ? $" nim={nimNome}" : $" lTrim(rTrim(nome)) like '%{nimNome.Trim()}%'";
                    var qry = "select * from mancebo where" + cond;
                    var manceboDt = await _manceboRepository.GetDataTable(qry);
                    var manceboDto = new ManceboDto();
                    manceboList = GetObjectInstance.ConvertDataTable(manceboDt, manceboDto);
                    return manceboList;
                }
                else
                {
                    return manceboList;
                }
                
            }
            catch 
            {
                throw;
            }
        }

        public async Task<PaginationResponse<List<ManceboDto>>> GetMancebos(string nimNome, int currentNumber, int pagesize)
        {
            try
            {
                int maxPageSize = 50;
                pagesize = pagesize < maxPageSize ? pagesize : maxPageSize;

                int skip = (currentNumber - 1) * pagesize;
                int take = pagesize;

                var qry = string.Empty;

                if (!string.IsNullOrEmpty(nimNome))
                {
                    if (CheckIntOrString(nimNome))
                    {
                        qry = $@"
                                select count(*) from mancebo where nim ={nimNome}

                                select * from mancebo where nim ={nimNome}
                                order by nim 
                                OFFSET {skip} rows FETCH NEXT {take} rows only";
                    }
                    else if (CheckBi(nimNome))
                    {
                        qry = $@"
                                select count(*) from mancebo where lTrim(rTrim(bi)) ='{nimNome.Trim()}'

                                select * from mancebo where lTrim(rTrim(bi)) ='{nimNome.Trim()}'
                                order by nim 
                                OFFSET {skip} rows FETCH NEXT {take} rows only";
                    }
                    else
                    {
                        qry = $@"
                                select count(*) from mancebo where lTrim(rTrim(nome)) like '%{nimNome.Trim()}%'

                                select * from mancebo where lTrim(rTrim(nome)) like '%{nimNome.Trim()}%'
                                order by nim 
                                OFFSET {skip} rows FETCH NEXT {take} rows only";
                    }
                }
                else
                {
                    qry = $@"
                            select count(*) from mancebo

                            select * from mancebo
                            order by nim 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";
                }

                



                var manceboDt = await _manceboRepository.GetObjectPagination(currentNumber, pagesize, qry);
                var result = await ConvertToPaginationManceboDto(manceboDt);
                return  result;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }


        public async Task<PaginationResponse<List<ManceboDto>>> GetRecrutaIncoporados(string nimNome, int currentNumber, int pagesize)
        {
            try
            {
                int maxPageSize = 50;
                pagesize = pagesize < maxPageSize ? pagesize : maxPageSize;

                int skip = (currentNumber - 1) * pagesize;
                int take = pagesize;

                var qry = string.Empty;

                if (!string.IsNullOrEmpty(nimNome))
                {
                    if (CheckIntOrString(nimNome))
                    {
                        qry = $@"
                                select count(*) from mancebo where nim ={nimNome} and lTrim(rTrim(situacao))='Recruta Incorporado'

                                select * from mancebo where nim ={nimNome} and lTrim(rTrim(situacao))='Recruta Incorporado'
                                order by nim 
                                OFFSET {skip} rows FETCH NEXT {take} rows only";
                    }else if (CheckBi(nimNome))
                    {
                        qry = $@"
                                select count(*) from mancebo where lTrim(rTrim(bi))='{nimNome.Trim()}' and lTrim(rTrim(situacao))='Recruta Incorporado'

                                select * from mancebo where lTrim(rTrim(bi))='{nimNome.Trim()}' and lTrim(rTrim(situacao))='Recruta Incorporado'
                                order by nim 
                                OFFSET {skip} rows FETCH NEXT {take} rows only";
                    }
                    else
                    {
                        qry = $@"
                                select count(*) from mancebo where lTrim(rTrim(nome)) like '%{nimNome.Trim()}%' and lTrim(rTrim(situacao))='Recruta Incorporado'

                                select * from mancebo where lTrim(rTrim(nome)) like '%{nimNome.Trim()}%' and lTrim(rTrim(situacao))='Recruta Incorporado'
                                order by nim 
                                OFFSET {skip} rows FETCH NEXT {take} rows only";
                    }
                }
                else
                {
                    qry = $@"
                            select count(*) from mancebo where lTrim(rTrim(situacao))='Recruta Incorporado'

                            select * from mancebo where lTrim(rTrim(situacao))='Recruta Incorporado'
                            order by nim 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";
                }





                var manceboDt = await _manceboRepository.GetObjectPagination(currentNumber, pagesize, qry);
                var result = ConvertToPaginationManceboDto(manceboDt);
                return await result;
            }
            catch
            {
                throw;
            }
        }


        public bool CheckIntOrString(string parametro)
        {
            long nimNome;
            if (long.TryParse(parametro, out nimNome))
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool CheckBi(string numBi)
        {
            var list = new List<string>
            {
                "A","B","C","D","E","F","G","H","I","J","K",
                "L","M","N","O","P","Q","R","S","T","V","U",
                "W","X","Y","Z"
            };
            var resultado = false;

            if (string.IsNullOrEmpty(numBi))
            {
                resultado = false;
            }

            if (numBi.Length != 13)
            {
                resultado = false;
            }

            var bi = numBi.Trim();
            if (bi.Length==13)
            {
                var bia = Convert.ToInt64(bi.Remove(12));
                if (Convert.ToInt64(bi.Remove(12)) != bia)
                {
                    resultado = false;
                }
                else if (!list.Contains(bi.Substring(12).ToUpper()))
                {
                    resultado = false;
                }
                else
                {
                    var bii = bi.Remove(12) + bi.Substring(12).ToUpper();
                    resultado = true;
                }
            }
            else
            {
                resultado = false;
            }
            

            return resultado;

        }




        public async Task<PaginationResponse<List<ManceboDto>>> ControlarFirmPcsIntroduzida(string prov, string dist, string pad, string localid, string situacao,
            DateTime dataInicio, DateTime dataFim, int currentNumber, int pagesize)
        {

            try
            {
                #region Query
                int maxPageSize = 50;
                pagesize = pagesize < maxPageSize ? pagesize : maxPageSize;

                int skip = (currentNumber - 1) * pagesize;
                int take = pagesize;


                var cond = string.Empty;
                if (!string.IsNullOrEmpty(prov))
                {
                    cond = cond + $" lTrim(rTrim(m.cprm)) = '{prov.Trim()}'";
                }

                if (!string.IsNullOrEmpty(dist))
                {
                    cond = cond + $" and lTrim(rTrim(prdist)) = '{dist.Trim()}'";
                }


                if (!string.IsNullOrEmpty(pad))
                {
                    cond = cond + $" and lTrim(rTrim(prpadm)) = '{pad.Trim()}'";
                }


                if (!string.IsNullOrEmpty(localid))
                {
                    cond = cond + $" and lTrim(rTrim(prlocalid)) = '{localid.Trim()}'";
                }

                var dataIni = Convert.ToDateTime(dataInicio);
                var dataFi = Convert.ToDateTime(dataFim);
                var periodo = $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataIni:yyyy/MM/dd}') and convert(datetime,'{dataFi:yyyy/MM/dd}')";

                var qry = $@"
                      select count(*) from mancebo m where {cond} and {periodo} and lTrim(rTrim(situacao)) ='{situacao.Trim()}'

                   select * from mancebo m where {cond} and {periodo} and lTrim(rTrim(situacao))='{situacao.Trim()}'
                   order by nim 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";

                var manceboDt = await _manceboRepository.GetObjectPagination(currentNumber, pagesize, qry);
                var result = ConvertToPaginationManceboDto(manceboDt);
                return await result;


                #endregion
            }
            catch
            {
                throw;
            }

        }

        public async Task<PaginationResponse<List<ManceboDto>>> GetMarcarCompilidoRefratario(string prov, string tipoSituacao, DateTime dataInicio, DateTime dataFim,
            int currentNumber, int pagesize)
        {
            try
            {
                #region Query
                int maxPageSize = 50;
                pagesize = pagesize < maxPageSize ? pagesize : maxPageSize;

                int skip = (currentNumber - 1) * pagesize;
                int take = pagesize;


                var cond = string.Empty;

                cond = cond + $" lTrim(rTrim(p.cprm))='{prov.Trim()}'";

                if (tipoSituacao.Trim() == "Conscrito".Trim())
                {
                    cond = cond + $" and centro=0 and lTrim(rTrim(situacao))='{tipoSituacao.Trim()}'";
                }
                else if (tipoSituacao.Trim() == "Alistado".Trim())
                {
                    cond = cond + $" and centro=1 and lTrim(rTrim(situacao))='{tipoSituacao.Trim()}'";
                }

                //var dataIni = Convert.ToDateTime();
                //var dataFi = Convert.ToDateTime();
                cond = cond + $" and convert(datetime, convert(varchar(10), p.qcdatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')";
                
                var qry = $@"
                      select count(*) from mancebo m inner join pics p on m.mancchave=p.mancchave where {cond}

                   select * from mancebo m inner join pics p on m.mancchave=p.mancchave where {cond}
                   order by m.nome 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";

                var manceboDt = await _manceboRepository.GetObjectPagination(currentNumber, pagesize, qry);
                var result = ConvertToPaginationManceboDto(manceboDt);
                return await result;

                #endregion
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<ManceboDto>> MarcarCompilidoRefratarios(string prov, string tipoSituacao, DateTime dataInicio, DateTime dataFim)
        {
            try
            {
                var cond = string.Empty;

                cond = cond + $" lTrim(rTrim(p.cprm))='{prov.Trim()}'";

                if (tipoSituacao.Trim() == "Conscrito".Trim())
                {
                    cond = cond + $" and centro=0 and lTrim(rTrim(situacao))='{tipoSituacao.Trim()}'";
                }
                else if (tipoSituacao.Trim() == "Alistado".Trim())
                {
                    cond = cond + $" and centro=1 and lTrim(rTrim(situacao))='{tipoSituacao.Trim()}'";
                }


                cond = cond + $" and convert(datetime, convert(varchar(10), p.qcdatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')";

                var qry = $"select * from mancebo m inner join pics p on m.mancchave=p.mancchave where {cond}";

                var manceboDt = await _manceboRepository.GetDataTable(qry);
                var manceboDto = new ManceboDto();
                var manceboList = GetObjectInstance.ConvertDataTable(manceboDt, manceboDto);

                var listaMancebo = MarcarCompilidoRefratario(manceboList, tipoSituacao);
                return await listaMancebo;


            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        

        private async Task<List<ManceboDto>> MarcarCompilidoRefratario(List<ManceboDto> manceboList,string situacao)
        {
            string tiposituacao;
            if (situacao.Trim() == "Conscrito".Trim())
            {
                tiposituacao = "Compelido".Trim();
                foreach (var mancebo in manceboList)
                {
                    //mancebo.Situacao = tiposituacao.Trim();
                    var result= await Editar(mancebo);
                }
            }
            else if (situacao.Trim() == "Alistado".Trim())
            {
                tiposituacao = "Refratario".Trim();
                foreach (var mancebo in manceboList)
                {
                    //mancebo.Situacao = tiposituacao.Trim();
                    var result = await Editar(mancebo);
                }
            }
            

            return manceboList;
        }


        private async Task<PaginationResponse<List<ManceboDto>>> ConvertToPaginationManceboDto(DAL.Repository.PaginationResponse<List<Mancebo>> mancebo)
        {
            var data=GetConvertToMancDto(mancebo.Data);

            var result = new PaginationResponse<List<ManceboDto>>(mancebo.TotalCount, data, mancebo.CurrentPageNumber, mancebo.PageSize);

            return result;
        }



        public async Task<ManceboDto> Criar(ManceboDto modelo)
        {
            try
            {
                if (modelo.Mancdoc != null && modelo.Mancdoc.Count>0)
                {
                    var manceboModelo = new Mancebo();
                    var model = GetModelMancebo(modelo);

                    var mancdocs = model.Mancdocs.ToList();
                    var mancdoc = mancdocs[0];
                    if (mancdoc.Descricao == @"B.I.")
                    {
                        if (await CheckBiExiste(mancdoc.Numdoc))
                        {
                            throw new TaskCanceledException("Já existe outra pessoa com o mesmo número do Bilhete de Indentidade");
                        }
                    }
                    else if (mancdoc.Descricao == @"Talão")
                    {
                        if (await CheckTalao(mancdoc.Numdoc))
                        {
                            throw new TaskCanceledException("Já existe outra pessoa com o mesmo número de Talão");
                        }
                    }
                    else if (mancdoc.Descricao == @"Cédula Pessoal")
                    {
                        if (await CheckCedulaPessoal(mancdoc.Numdoc))
                        {
                            throw new TaskCanceledException(@"Já existe outra pessoa com o mesmo número de Cédula Pessoal");
                        }
                    }



                    model.Mancchave = Pbl.Stamp();
                    var codCprm = GetCodcprm(modelo);
                    var nim = GetNim(codCprm, modelo.Datanasc);
                    if (ValidarDataNasc(modelo.Datanasc, modelo.Nome))
                    {
                        model.Datanasc = modelo.Datanasc;
                    }
                    model.Nim = nim;
                    model.Qcriou = modelo.Qcriou;
                    model.Qcdatahora = DateTime.Now;
                    model.Qalterou = "";
                    model.Qadatahora = Convert.ToDateTime(Pbl.SqlDateTime());

                    using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                    {
                        try
                        {
                            var manceboCriado = await _manceboRepository.Criar(_mapper.Map<Mancebo>(model));
                            if (string.IsNullOrEmpty(manceboCriado.Mancchave))
                            {
                                throw new TaskCanceledException("Não foi possivel criar mancebo");
                            }

                            var query = await _manceboRepository.Consultar(u => u.Mancchave == manceboCriado.Mancchave);

                            manceboModelo = query.First();
                            dbtransaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            dbtransaction.Rollback();
                            throw new TaskCanceledException("Erro: " + ex.Message);
                        }
                    }

                    return _mapper.Map<ManceboDto>(manceboModelo);
                }
                else
                {
                    throw new TaskCanceledException(@"O documento não pode estar vazio por favor!");
                }
                

            }
            catch (Exception ex)
            {
                var error = ex.Message;
                throw;
            }
        }

        private async Task<bool> CheckBiExiste(string bino)
        {
            var retorno = false;
            var qry=$"select bi from mancebo where bi ='{bino.Trim()}'";
            var dt = await _mancdocRepository.GetDataTable(qry);
            if (dt.Rows.Count == 0) return false;
            var valor = dt.Rows[0].Field<string>("bi");
            if (!string.IsNullOrEmpty(valor))
            {
                retorno = true;
            }
            return retorno;
        }

        private async Task<bool> CheckTalao(string talao)
        {
            var retorno = false;
            var qry = $"select talao from mancebo where talao ='{talao.Trim()}'";
            var dt = await _mancdocRepository.GetDataTable(qry);
            if (dt.Rows.Count == 0) return false;
            var valor = dt.Rows[0].Field<string>("talao");
            if (!string.IsNullOrEmpty(valor))
            {
                retorno = true;
            }
            return retorno;
        }

        private async Task<bool> CheckCedulaPessoal(string cedulapessoal)
        {
            var retorno = false;
            var qry = $"select ceduloPessoal from mancebo where ceduloPessoal ='{cedulapessoal.Trim()}'";
            var dt = await _mancdocRepository.GetDataTable(qry);
            if (dt.Rows.Count == 0) return false;
            var valor = dt.Rows[0].Field<string>("ceduloPessoal");
            if (!string.IsNullOrEmpty(valor))
            {
                retorno = true;
            }
            return retorno;
        }

        private string GetCodcprm(ManceboDto model)
        {
            var codcprm = string.Empty;
            if (!string.IsNullOrEmpty(model.Cprm))
            {
                var qry = $"select codunid from unidade where tipo=0 and Descricao='{model.Cprm!.Trim()}'";
                var mancDt =  _manceboRepository.GetDataTable(qry).Result;
                codcprm = mancDt.Rows[0]["codunid"].ToString();
                return codcprm;
            }
            else
            {
                return codcprm;
            }

            
        }


        public async Task<bool> Editar(ManceboDto modelo)
        {
            try
            {
                var model = GetModelMancebo(modelo);
                model.Nim = modelo.Nim;
                model.Qalterou = modelo.Qalterou;
                model.Qadatahora = DateTime.Now;
                var manceboModelo = _mapper.Map<Mancebo>(model);
                var manceboEncontrado = await _manceboRepository.Obter(u => u.Mancchave == modelo.Mancchave);
                if (ValidarDataNasc(manceboEncontrado.Datanasc, modelo.Nome))
                {
                    model.Datanasc = manceboEncontrado.Datanasc;
                }

                if (manceboEncontrado == null)
                {
                    throw new TaskCanceledException("Mancebo não existe");
                }

                #region Passagem de Parametros
                manceboEncontrado.Codmanc = manceboModelo.Codmanc;
                manceboEncontrado.Mancchave = manceboModelo.Mancchave;
                manceboEncontrado.Cprm = manceboModelo.Cprm;
                manceboEncontrado.Nome = manceboModelo.Nome;
                manceboEncontrado.Sexo = manceboModelo.Sexo;
                manceboEncontrado.Altura = manceboModelo.Altura;
                manceboEncontrado.Estcivil = manceboModelo.Estcivil;
                manceboEncontrado.Peso = manceboModelo.Peso;
                manceboEncontrado.Pai = manceboModelo.Pai;
                manceboEncontrado.Mae = manceboModelo.Mae;
                manceboEncontrado.Filhos = manceboModelo.Filhos;
                manceboEncontrado.Calcado = manceboModelo.Calcado;
                manceboEncontrado.Nim = manceboModelo.Nim;
                manceboEncontrado.Idadincorp = manceboModelo.Idadincorp;
                manceboEncontrado.Volunt = manceboModelo.Volunt;
                manceboEncontrado.Anoincorp = manceboModelo.Anoincorp;
                manceboEncontrado.Encfamil = manceboModelo.Encfamil;
                manceboEncontrado.Tipconvoc = manceboModelo.Tipconvoc;
                manceboEncontrado.Obsidade = manceboModelo.Obsidade;
                manceboEncontrado.Datanasc = manceboModelo.Datanasc;
                manceboEncontrado.Qcriou = manceboEncontrado.Qcriou;
                manceboEncontrado.Qcdatahora = manceboEncontrado.Qcdatahora;
                manceboEncontrado.Qalterou = manceboModelo.Qalterou;
                manceboEncontrado.Qadatahora = manceboModelo.Qadatahora;
                manceboEncontrado.Recens = manceboModelo.Recens;
                manceboEncontrado.Mpais = manceboModelo.Mpais;
                manceboEncontrado.Codmpais = manceboModelo.Codmpais;
                manceboEncontrado.Mprov = manceboModelo.Mprov;
                manceboEncontrado.Codmprov = manceboModelo.Codmprov;
                manceboEncontrado.Mdist = manceboModelo.Mdist;
                manceboEncontrado.Codmdist = manceboModelo.Codmdist;
                manceboEncontrado.Mpadm = manceboModelo.Mpadm;
                manceboEncontrado.Codmpadm = manceboModelo.Codmpadm;
                manceboEncontrado.Mlocalid = manceboModelo.Mlocalid;
                manceboEncontrado.Codmlocalid = manceboModelo.Codmlocalid;
                manceboEncontrado.Npais = manceboModelo.Npais;
                manceboEncontrado.Codnpais = manceboModelo.Codnpais;
                manceboEncontrado.Nprov = manceboModelo.Nprov;
                manceboEncontrado.Codnprov = manceboModelo.Codnprov;
                manceboEncontrado.Ndist = manceboModelo.Ndist;
                manceboEncontrado.Codndist = manceboModelo.Codndist;
                manceboEncontrado.Npadm = manceboModelo.Npadm;
                manceboEncontrado.Codnpadm = manceboModelo.Codnpadm;
                manceboEncontrado.Nlocalid = manceboModelo.Nlocalid;
                manceboEncontrado.Codnlocalid = manceboModelo.Codnlocalid;
                manceboEncontrado.Prpais = manceboModelo.Prpais;
                manceboEncontrado.Codprpais = manceboModelo.Codprpais;
                manceboEncontrado.Prprov = manceboModelo.Prprov;
                manceboEncontrado.Codprprov = manceboModelo.Codprprov;
                manceboEncontrado.Prdist = manceboModelo.Prdist;
                manceboEncontrado.Codprdist = manceboModelo.Codprdist;
                manceboEncontrado.Prpadm = manceboModelo.Prpadm;
                manceboEncontrado.Codprpadm = manceboModelo.Codprpadm;
                manceboEncontrado.Prlocalid = manceboModelo.Prlocalid;
                manceboEncontrado.Codprlocalid = manceboModelo.Codprlocalid;
                manceboEncontrado.Gruposang = manceboModelo.Gruposang;
                manceboEncontrado.Morada = manceboModelo.Morada;
                manceboEncontrado.Morquart = manceboModelo.Morquart;
                manceboEncontrado.Morncasa = manceboModelo.Morncasa;
                manceboEncontrado.Pais = manceboModelo.Pais;
                manceboEncontrado.Nacional = manceboModelo.Nacional;
                manceboEncontrado.Nascpd = manceboModelo.Nascpd;
                manceboEncontrado.Codnpad = manceboModelo.Codnpad;
                manceboEncontrado.Nasclocalid = manceboModelo.Nasclocalid;
                manceboEncontrado.Nascquart = manceboModelo.Nascquart;
                manceboEncontrado.Telef = manceboModelo.Telef;
                manceboEncontrado.Email = manceboModelo.Email;
                manceboEncontrado.Telef2 = manceboModelo.Telef2;
                manceboEncontrado.Nuit = manceboModelo.Nuit;
                manceboEncontrado.Situacao = manceboModelo.Situacao;
                manceboEncontrado.Codsit = manceboModelo.Codsit;
                manceboEncontrado.Niveltec = manceboModelo.Niveltec;
                manceboEncontrado.Codnivel = manceboModelo.Codnivel;
                manceboEncontrado.Conjugue = manceboModelo.Conjugue;
                manceboEncontrado.Bi = manceboModelo.Bi;
                manceboEncontrado.Talao = manceboModelo.Talao;
                manceboEncontrado.CeduloPessoal = manceboModelo.CeduloPessoal;
                manceboEncontrado.Gsangue = manceboModelo.Gsangue;
                manceboEncontrado.FotoMacebo = manceboModelo.FotoMacebo;
                manceboEncontrado.Turno = manceboModelo.Turno;
                manceboEncontrado.Cibm = manceboModelo.Cibm;
                manceboEncontrado.Curso = manceboModelo.Curso;
                manceboEncontrado.Codcprm = manceboModelo.Codcprm;
                manceboEncontrado.Destino = manceboModelo.Destino;
                manceboEncontrado.Teste = manceboModelo.Teste;
                manceboEncontrado.Opcaoanoincorporacao = manceboModelo.Opcaoanoincorporacao;
                manceboEncontrado.OrgaoStamp = manceboModelo.OrgaoStamp;
                manceboEncontrado.OrgaoDescricao = manceboModelo.OrgaoDescricao;
                manceboEncontrado.UnidadeOrgaoStamp = manceboModelo.UnidadeOrgaoStamp;
                manceboEncontrado.UnidadeDescricao = manceboModelo.UnidadeDescricao;
                manceboEncontrado.Anodesmobilizacao = manceboModelo.Anodesmobilizacao;
                manceboEncontrado.OrdemServico = manceboModelo.OrdemServico;
                manceboEncontrado.UnidadeSen = manceboModelo.UnidadeSen;
                manceboEncontrado.Patente = manceboModelo.Patente;
                manceboEncontrado.EspecialidadeMilitar = manceboModelo.EspecialidadeMilitar;
                //Filhas do mancebo
                //manceboEncontrado.Mancdocs = manceboModelo.Mancdocs;
                //manceboEncontrado.Formacs = manceboModelo.Formacs;
                //manceboEncontrado.Manclinguas = manceboModelo.Manclinguas;
                //manceboEncontrado.Mancfams = manceboModelo.Mancfams;
                #endregion



                using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        bool resposta = await _manceboRepository.Editar(manceboEncontrado);
                        if (!resposta)
                        {
                            throw new TaskCanceledException("Não foi possivel actualizar mancebo");
                        }
                        else
                        {
                            
                            #region Mancdocs

                            if (manceboModelo.Mancdocs != null && manceboModelo.Mancdocs.Count > 0)
                            {
                                var mancdocModelo = _mapper.Map<List<Mancdoc>>(manceboModelo.Mancdocs);
                                foreach (var mancdoc in mancdocModelo)
                                {
                                    var mancdocEncontrado = await _mancdocRepository.Obter(u => u.Mancdocchave == mancdoc.Mancdocchave);
                                    if (!string.IsNullOrEmpty(mancdoc.Mancdocchave) && mancdocEncontrado!=null)
                                    {
                                        mancdocEncontrado.Coddoc = mancdoc.Coddoc;
                                        mancdocEncontrado.Mancchave = manceboEncontrado.Mancchave;
                                        mancdocEncontrado.Tipodoc = mancdoc.Tipodoc;
                                        mancdocEncontrado.Descricao = mancdoc.Descricao;
                                        mancdocEncontrado.Numdoc = mancdoc.Numdoc;
                                        mancdocEncontrado.Dataemis = mancdoc.Dataemis;
                                        mancdocEncontrado.Datavalid = mancdoc.Datavalid;
                                        mancdocEncontrado.Localemis = !string.IsNullOrEmpty(mancdoc.Localemis) ? mancdoc.Localemis : "";
                                       
                                        mancdocEncontrado.Classe = mancdoc.Classe;
                                        mancdocEncontrado.Mancdocchave = mancdoc.Mancdocchave;
                                        mancdocEncontrado.TipoCartaConducao = mancdoc.TipoCartaConducao;
                                        bool respostaMancdoc = await _mancdocRepository.Editar(mancdocEncontrado);
                                        if (respostaMancdoc)
                                        {

                                        }

                                    }
                                    else if (mancdocEncontrado==null)
                                    {
                                        mancdoc.Mancchave = manceboEncontrado.Mancchave;
                                        var mancdocCriado = await _mancdocRepository.Criar(mancdoc);

                                        if (mancdocCriado != null)
                                        {

                                        }
                                    }
                                }
                            }

                            #endregion

                            #region Formacao

                            if (manceboModelo.Formacs != null && manceboModelo.Formacs.Count > 0)
                            {
                                var formacModelo = _mapper.Map<List<Formac>>(manceboModelo.Formacs);
                                foreach (var formac in formacModelo)
                                {
                                    var formacEncontrado = await _formacRepository.Obter(u => u.Formacchave == formac.Formacchave);
                                    if (!string.IsNullOrEmpty(formac.Formacchave) && formacEncontrado!=null)
                                    {
                                        formacEncontrado.Codformac = formac.Codformac;
                                        formacEncontrado.Formacchave = formac.Formacchave;
                                        formacEncontrado.Curso = formac.Curso;
                                        formacEncontrado.Datainic = formac.Datainic;
                                        formacEncontrado.Datafim = formac.Datafim;
                                        formacEncontrado.Nivel = formac.Nivel;
                                        formacEncontrado.Instit = formac.Instit;
                                        formacEncontrado.Paisformac = formac.Paisformac;
                                        formacEncontrado.Qalterou = formac.Qalterou;
                                        formacEncontrado.Qadatahora = formac.Qadatahora;
                                        formacEncontrado.Mancchave = formac.Mancchave;
                                        formacEncontrado.Duracao = formac.Duracao;
                                        formacEncontrado.Anofomacao = formac.Anofomacao;
                                        bool respostaFormac = await _formacRepository.Editar(formacEncontrado);
                                        if (respostaFormac)
                                        {

                                        }
                                    }
                                    else if (formacEncontrado==null)
                                    {
                                        //formac.Formacchave = Pbl.Stamp().Trim();
                                        formac.Mancchave = manceboEncontrado.Mancchave;
                                        formac.Qcriou = formac.Qcriou;
                                        formac.Qcdatahora = formac.Qcdatahora;
                                        formac.Qalterou = "";
                                        formac.Qadatahora = formac.Qadatahora;
                                        var formacCriado = await _formacRepository.Criar(formac);

                                        if (formacCriado != null)
                                        {

                                        }
                                    }
                                }
                            }

                            #endregion
                            
                            #region Manclingua

                            if (manceboModelo.Manclinguas != null && manceboModelo.Manclinguas.Count > 0)
                            {
                                var manclinguaModelo = _mapper.Map<List<Manclingua>>(manceboModelo.Manclinguas);
                                foreach (var manclingua in manclinguaModelo)
                                {
                                    var manclinguaEncontrado = await _manclinguaRepository.Obter(u => u.Manclinguastamp == manclingua.Manclinguastamp);
                                    if (!string.IsNullOrEmpty(manclingua.Manclinguastamp) &&  manclinguaEncontrado != null)
                                    {
                                        manclinguaEncontrado.Lingua = manclingua.Lingua;
                                        manclinguaEncontrado.Fala = manclingua.Fala;
                                        manclinguaEncontrado.Leitura = manclingua.Leitura;
                                        manclinguaEncontrado.Escrita = manclingua.Escrita;
                                        manclinguaEncontrado.Comp = manclingua.Comp;
                                        manclinguaEncontrado.Materna = manclingua.Materna;
                                        manclinguaEncontrado.Manclinguastamp = manclingua.Manclinguastamp;
                                        manclinguaEncontrado.Mancchave = manceboEncontrado.Mancchave;
                                        bool respostaManclingua = await _manclinguaRepository.Editar(manclinguaEncontrado);
                                        if (respostaManclingua)
                                        {

                                        }
                                    }
                                    else if (manclinguaEncontrado==null)
                                    {
                                        //manclingua.Manclinguastamp = Pbl.Stamp().Trim();
                                        manclingua.Mancchave = manceboEncontrado.Mancchave;
                                        var formacCriado = await _manclinguaRepository.Criar(manclingua);

                                        if (formacCriado != null)
                                        {

                                        }
                                    }

                                }
                            }

                            #endregion
                            
                            #region Mancfam

                            if (manceboModelo.Mancfams != null && manceboModelo.Mancfams.Count > 0)
                            {
                                var mancfamModelo = _mapper.Map<List<Mancfam>>(manceboModelo.Mancfams);
                                foreach (var mancfam in mancfamModelo)
                                {
                                    var mancfamEncontrado = await _mancfamRepository.Obter(u => u.Mancfamchave == mancfam.Mancfamchave);
                                    if (!string.IsNullOrEmpty(mancfam.Mancfamchave) && mancfamEncontrado!=null)
                                    {
                                        mancfamEncontrado.Nome = mancfam.Nome;
                                        mancfamEncontrado.Grau = mancfam.Grau;
                                        mancfamEncontrado.Morada = mancfam.Morada;
                                        mancfamEncontrado.Prov = mancfam.Prov;
                                        mancfamEncontrado.Codprov = mancfam.Codprov;
                                        mancfamEncontrado.Dist = mancfam.Dist;
                                        mancfamEncontrado.Coddist = mancfam.Coddist;
                                        mancfamEncontrado.Pad = mancfam.Pad;
                                        mancfamEncontrado.Codpad = mancfam.Codpad;
                                        mancfamEncontrado.Ncasa = mancfam.Ncasa;
                                        mancfamEncontrado.Contacto = mancfam.Contacto;
                                        mancfamEncontrado.Mancchave = mancfam.Mancchave;
                                        mancfamEncontrado.Mancfamchave = mancfam.Mancfamchave;
                                        mancfamEncontrado.Contact = mancfam.Contact;
                                        bool respostaMancfam = await _mancfamRepository.Editar(mancfamEncontrado);
                                        if (respostaMancfam)
                                        {

                                        }
                                    }
                                    else if (mancfamEncontrado==null)
                                    {
                                        //mancfam.Mancfamchave = Pbl.Stamp().Trim();
                                        mancfam.Mancchave = manceboEncontrado.Mancchave;
                                        var mancdocCriado = await _mancfamRepository.Criar(mancfam);
                                        if (mancdocCriado != null)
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
                var error=ex.Message;
                throw;
            }
        }

       

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var manceboEncontrado = await _manceboRepository.Obter(u =>
                    u.Mancchave == id);
                if (manceboEncontrado == null)
                {
                    throw new TaskCanceledException("Mancebo nao existe");
                }

                bool resposta = await _manceboRepository.Eliminar(manceboEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar mancebo");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        
        public bool CheckInt(string parametro)
        {
            long number;
            if (long.TryParse(parametro,out number))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private List<ManceboDto> GetMancebo(IQueryable<Mancebo> listaMancebo)
        {
            var listMancebos = new List<ManceboDto>();
            foreach (var mancebo in listaMancebo)
            {
                var manceboDto=GetMancebo(mancebo);
                listMancebos.Add(manceboDto);
            }

            return listMancebos;
        }

        private List<ManceboDto> GetConvertToMancDto(List<Mancebo> manceboData)
        {
            var listMancebos = new List<ManceboDto>();

            foreach (var mancebo in manceboData)
            {
                var manceboDto = GetMancebo(mancebo);
                listMancebos.Add(manceboDto);
            }
            return listMancebos;
        }

        private ManceboDto GetMancebo(Mancebo mancebo)
        {
            var manc = new ManceboDto();
            manc.Codmanc = mancebo.Codmanc;
            manc.Mancchave = mancebo.Mancchave;
            manc.Cprm = mancebo.Cprm;
            manc.Nome = mancebo.Nome;
            manc.Sexo = mancebo.Sexo;
            manc.Altura = mancebo.Altura;
            manc.Estcivil = mancebo.Estcivil;
            manc.Peso = mancebo.Peso;
            manc.Pai = mancebo.Pai;
            manc.Mae = mancebo.Mae;
            manc.Filhos = mancebo.Filhos;
            manc.Calcado = mancebo.Calcado;
            manc.Nim = mancebo.Nim;
            manc.Idadincorp = mancebo.Idadincorp;
            manc.Volunt = mancebo.Volunt;
            manc.Anoincorp = mancebo.Anoincorp.ToString(CultureInfo.InvariantCulture);
            manc.Encfamil = mancebo.Encfamil;
            manc.Tipconvoc = mancebo.Tipconvoc;
            manc.Obsidade = mancebo.Obsidade;
            manc.Datanasc = mancebo.Datanasc;
            manc.Qcriou = mancebo.Qcriou;
            manc.Qcdatahora = mancebo.Qcdatahora;
            manc.Qalterou = mancebo.Qalterou;
            manc.Qadatahora = mancebo.Qadatahora;
            manc.Recens = mancebo.Recens;
            manc.Mpais = mancebo.Mpais;
            manc.Codmpais = mancebo.Codmpais;
            manc.Mprov = mancebo.Mprov;
            manc.Codmprov = mancebo.Codmprov;
            manc.Mdist = mancebo.Mdist;
            manc.Codmdist = mancebo.Codmdist;
            manc.Mpadm = mancebo.Mpadm;
            manc.Codmpadm = mancebo.Codmpadm;
            manc.Mlocalid = mancebo.Mlocalid;
            manc.Codmlocalid = mancebo.Codmlocalid;
            manc.Npais = mancebo.Npais;
            manc.Codnpais = mancebo.Codnpais;
            manc.Nprov = mancebo.Nprov;
            manc.Codnprov = mancebo.Codnprov;
            manc.Ndist = mancebo.Ndist;
            manc.Codndist = mancebo.Codndist;
            manc.Npadm = mancebo.Npadm;
            manc.Codnpadm = mancebo.Codnpadm;
            manc.Nlocalid = mancebo.Nlocalid;
            manc.Codnlocalid = mancebo.Codnlocalid;
            manc.Prpais = mancebo.Prpais;
            manc.Codprpais = mancebo.Codprpais;
            manc.Prprov = mancebo.Prprov;
            manc.Codprprov = mancebo.Codprprov;
            manc.Prdist = mancebo.Prdist;
            manc.Codprdist = mancebo.Codprdist;
            manc.Prpadm = mancebo.Prpadm;
            manc.Codprpadm = mancebo.Codprpadm;
            manc.Prlocalid = mancebo.Prlocalid;
            manc.Codprlocalid = mancebo.Codprlocalid;
            manc.Gruposang = mancebo.Gruposang;
            manc.Morada = mancebo.Morada;
            manc.Morquart = mancebo.Morquart;
            manc.Morncasa = mancebo.Morncasa;
            manc.Pais = mancebo.Pais;
            manc.Nacional = mancebo.Nacional;
            manc.Nascpd = mancebo.Nascpd;
            manc.Codnpad = mancebo.Codnpad;
            manc.Nasclocalid = mancebo.Nasclocalid;
            manc.Nascquart = mancebo.Nascquart;
            manc.Telef = mancebo.Telef;
            manc.Email = mancebo.Email;
            manc.Telef2 = mancebo.Telef2;
            manc.Nuit = mancebo.Nuit;
            manc.Situacao = mancebo.Situacao;
            manc.Codsit = mancebo.Codsit;
            manc.Niveltec = mancebo.Niveltec;
            manc.Codnivel = mancebo.Codnivel;
            manc.Conjugue = mancebo.Conjugue;
            manc.Bi = mancebo.Bi;
            manc.Talao = mancebo.Talao;
            manc.CeduloPessoal = mancebo.CeduloPessoal;
            manc.Gsangue = mancebo.Gsangue;
            manc.FotoMacebo = mancebo.FotoMacebo;
            manc.Turno = mancebo.Turno;
            manc.Cibm = mancebo.Cibm;
            manc.Curso = mancebo.Curso;
            manc.Codcprm = mancebo.Codcprm;
            manc.Destino = mancebo.Destino;
            manc.Teste = mancebo.Teste;
            manc.Opcaoanoincorporacao = mancebo.Opcaoanoincorporacao;
            manc.OrgaoStamp = mancebo.OrgaoStamp;
            manc.OrgaoDescricao = mancebo.OrgaoDescricao;
            manc.UnidadeOrgaoStamp = mancebo.UnidadeOrgaoStamp;
            manc.UnidadeDescricao = mancebo.UnidadeDescricao;
            manc.Anodesmobilizacao = mancebo.Anodesmobilizacao.ToString(CultureInfo.InvariantCulture);
            manc.OrdemServico = mancebo.OrdemServico;
            manc.UnidadeSen = mancebo.UnidadeSen;
            manc.Patente = mancebo.Patente;
            manc.EspecialidadeMilitar = mancebo.EspecialidadeMilitar;
            manc.Celula = mancebo.Celula;
            manc.Mancdoc = GetMancdoc(mancebo.Mancchave);
            manc.Formac = GetFormac(mancebo.Mancchave); 
            manc.Manclingua = GetMancLingua(mancebo.Mancchave);
            manc.Mancfam = GetMancfam(mancebo.Mancchave);
            return manc;
        }

        
        public async Task<bool> Desmobilizacao(ManceboDto modelo)
        {
            try
            {
                var manceboModelo = _mapper.Map<Mancebo>(modelo);
                var manceboEncontrado = await _manceboRepository.Obter(u => u.Mancchave == modelo.Mancchave);
                if (manceboEncontrado == null)
                {
                    throw new TaskCanceledException("Mancebo não existe");
                }

                #region Passagem de Parametros
                manceboEncontrado.Situacao = manceboModelo.Situacao;
                manceboEncontrado.OrgaoStamp = manceboModelo.OrgaoStamp;
                manceboEncontrado.OrgaoDescricao = manceboModelo.OrgaoDescricao;
                manceboEncontrado.UnidadeOrgaoStamp = manceboModelo.UnidadeOrgaoStamp;
                manceboEncontrado.UnidadeDescricao = manceboModelo.UnidadeDescricao;
                manceboEncontrado.Anodesmobilizacao = manceboModelo.Anodesmobilizacao;
                manceboEncontrado.OrdemServico = manceboModelo.OrdemServico;
                #endregion
                bool resposta = await _manceboRepository.Editar(manceboEncontrado);
                if (!resposta)
                {
                    throw new TaskCanceledException("Não foi possivel actualizar mancebo");
                }
                else
                {
                    return resposta;
                }
                    
               
            }
            catch (Exception e)
            {
                throw;
            }
        }

        #region Remover filhas
        public async Task<string> RemoverMancdoc(string mancdocchave)
        {
            string result;
            var qry = $"delete from mancdoc where lTrim(rTrim(mancdocchave))='{mancdocchave.Trim()}' select @@ROWCOUNT";
            var mancdocDt = await _manceboRepository.GetDataTable(qry);
            if (mancdocDt.Rows.Count > 0)
            {
                var resultado = mancdocDt.Rows[0][0].ToString();
                if (resultado != null && resultado.Trim() == "1")
                {
                    result = "Documento removido com sucesso";
                }
                else
                {
                    result = "Não foi possivel remover documento";
                }
            }
            else
            {
                result = "Não foi possivel remover documento";
            }

            return result;
        }

        public async Task<string> RemoverFormacao(string formacchave)
        {
            string result;
            var qry = $"delete from formac where lTrim(rTrim(formacchave))='{formacchave.Trim()}' select @@ROWCOUNT";
            var formacDt = await _manceboRepository.GetDataTable(qry);
            if (formacDt.Rows.Count > 0)
            {
                var resultado = formacDt.Rows[0][0].ToString();
                if (resultado != null && resultado.Trim() == "1")
                {
                    result = "Formação removida com sucesso";
                }
                else
                {
                    result = "Não foi possivel remover formação";
                }
            }
            else
            {
                result = "Não foi possivel remover formação";
            }

            return result;
        }

        public async Task<string> RemoverManclingua(string manclinguastamp)
        {
            string result;
            var qry = $"delete from Manclingua where lTrim(rTrim(manclinguastamp))='{manclinguastamp.Trim()}' select @@ROWCOUNT";
            var manclinguastampDt = await _manceboRepository.GetDataTable(qry);
            if (manclinguastampDt.Rows.Count > 0)
            {
                var resultado = manclinguastampDt.Rows[0][0].ToString();
                if (resultado != null && resultado.Trim() == "1")
                {
                    result = "Lingua removida com sucesso";
                }
                else
                {
                    result = "Não foi possivel remover a lingua";
                }
            }
            else
            {
                result = "Não foi possivel remover a lingua";
            }

            return result;
        }

        public async Task<string> RemoverMancfam(string mancfamchave)
        {
            string result;
            var qry = $"delete from Mancfam where lTrim(rTrim(mancfamchave))='{mancfamchave.Trim()}' select @@ROWCOUNT";
            var mancfamchaveDt = await _manceboRepository.GetDataTable(qry);
            if (mancfamchaveDt.Rows.Count > 0)
            {
                var resultado = mancfamchaveDt.Rows[0][0].ToString();
                if (resultado != null && resultado.Trim() == "1")
                {
                    result = "Agregado familiar removido com sucesso";
                }
                else
                {
                    result = "Não foi possivel remover agregado familiar";
                }
            }
            else
            {
                result = "Não foi possivel remover agregado familiar";
            }

            return result;
        }

        public async Task<string> RemoverConheTecnico(string conheTecnicochave)
        {
            string result;
            var qry = $"delete from conheTecnico where lTrim(rTrim(conheTecnicochave))='{conheTecnicochave.Trim()}' select @@ROWCOUNT";
            var conheTecnicoDt = await _manceboRepository.GetDataTable(qry);
            if (conheTecnicoDt.Rows.Count > 0)
            {
                var resultado = conheTecnicoDt.Rows[0][0].ToString();
                if (resultado != null && resultado.Trim() == "1")
                {
                    result = "Conhecimento Técnico removido com sucesso";
                }
                else
                {
                    result = "Não foi possivel remover conhecimento técnico";
                }
            }
            else
            {
                result = "Não foi possivel remover conhecimento técnico";
            }

            return result;
        }

        public async Task<string> RemoverConheDesportivo(string conheDesportivochave)
        {
            string result;
            var qry = $"delete from conheDesportivo where lTrim(rTrim(conheDesportivochave))='{conheDesportivochave.Trim()}' select @@ROWCOUNT";
            var conheTecnicoDt = await _manceboRepository.GetDataTable(qry);
            if (conheTecnicoDt.Rows.Count > 0)
            {
                var resultado = conheTecnicoDt.Rows[0][0].ToString();
                if (resultado != null && resultado.Trim() == "1")
                {
                    result = "Conhecimento desportivo removido com sucesso";
                }
                else
                {
                    result = "Não foi possivel remover conhecimento desportivo";
                }
            }
            else
            {
                result = "Não foi possivel remover conhecimento desportivo";
            }

            return result;
        }

        
        public async Task<List<ManceboDto>> ConvocacaoManceboPcs(ManceboConvocacaoDto manceboConvocacao)
        {
            var condicao = string.Empty;

            var qry = string.Empty;


            if (string.IsNullOrEmpty(manceboConvocacao.Prprov))
            {
                throw new TaskCanceledException(@"Por favor preencha a província!");
            }

            if (!string.IsNullOrEmpty(manceboConvocacao.Recprovchave))
            {
                condicao = $"codprprov = {_provService.GetProvByChave(manceboConvocacao.Recprovchave.Trim()).Codprov} ";
            }

            if (!string.IsNullOrEmpty(manceboConvocacao.Prdist))
            {
                condicao = condicao + $" and prdist = '{manceboConvocacao.Prdist.Trim()}'";
            }

            if (!string.IsNullOrEmpty(manceboConvocacao.Prpadm))
            {
                condicao = condicao + $" and prpadm = '{manceboConvocacao.Prpadm.Trim()}'";
            }
            if (!string.IsNullOrEmpty(manceboConvocacao.Reclocalidchave))
            {
                condicao = condicao + $" and codprlocalid = {_localidService.GetLocalidByChave(manceboConvocacao.Reclocalidchave.Trim()).Codlocalid} ";
            }
            if (!string.IsNullOrEmpty(manceboConvocacao.NivelAcademico))
            {
                condicao = condicao + $" and niveltec in('{manceboConvocacao.NivelAcademico.Trim()}') ";
            }

            if (!manceboConvocacao.AmbosSexos)
            {
                if (!string.IsNullOrEmpty(manceboConvocacao.Sexo))
                {
                    condicao = condicao + $" and sexo ='{manceboConvocacao.Sexo.Trim()}'";
                }
                else
                {
                    throw new TaskCanceledException(@"Escolhe Sexo Por Favor!");
                }
            }
            else
            {
                condicao = condicao + $"";
            }

            if (manceboConvocacao.IntervaloAnos)
            {
                condicao = condicao + $" and year(datanasc) >={manceboConvocacao.DataNascInicio.Year} and year(datanasc) <={manceboConvocacao.DataNascFim.Year}";
            }
            else
            {
                condicao = condicao + $" and year(datanasc) ={manceboConvocacao.DataNascInicio.Year}";
            }

            if (!string.IsNullOrEmpty(manceboConvocacao.Curso))
            {
                condicao = condicao + $" and curso ='{manceboConvocacao.Curso.Trim()}'";
            }


            qry = $@" select * from ( select nim,nome,mancchave,cprm ,prprov,codprprov,prdist,codprdist,prpadm,codprpadm,prlocalid,codprlocalid, situacao,diferenca=isnull((select mancchave from pics where mancchave =mancebo.mancchave),'') 
                            from mancebo where {condicao}) tmp1 where diferenca = '' ORDER BY nim,nome";

            var manceboDtoList = new List<ManceboDto>();
            try
            {
                var manceboDt = await _manceboRepository.GetDataTable(qry);
                manceboDtoList = GetManceboConvocar(manceboDt);
               
            }
            catch (Exception ex)
            {

            }

            return manceboDtoList;
        }

        private List<ManceboDto> GetManceboConvocar(DataTable manceboDt)
        {
            var manceboDtoList = new List<ManceboDto>();
            foreach (DataRow item in manceboDt.Rows)
            {
                var manceboDto = new ManceboDto();
                manceboDto.Nim = Convert.ToInt64(item["nim"]);
                manceboDto.Nome = item["nome"].ToString();
                manceboDtoList.Add(manceboDto);
            }

            return manceboDtoList;
        }


        

        private List<ManceboDto> GetManceboList(DataTable manceboDt)
        {
            var manceboList = new List<ManceboDto>();
            foreach (DataRow item in manceboDt.Rows)
            {
                var manc = new ManceboDto();
                
                manc.Nim = Convert.ToInt64(item["nim"]);
                manc.Nome = item["nome"].ToString();
                manc.Mancchave = item["mancchave"].ToString();
                manc.Cprm = item["cprm"].ToString();
                manc.Prprov = item["prprov"].ToString();
                manc.Codprprov = Convert.ToDecimal(item["codprprov"]);
                manc.Prdist = item["prdist"].ToString();
                manc.Codprdist = Convert.ToDecimal(item["codprdist"]);
                manc.Prpadm = item["prpadm"].ToString();
                manc.Codprpadm = Convert.ToDecimal(item["codprpadm"]);
                manc.Prlocalid = item["prlocalid"].ToString();
                manc.Codprlocalid = Convert.ToDecimal(item["codprlocalid"]);
                manc.Situacao = item["situacao"].ToString();
                manc.Diferenca= item["diferenca"].ToString();
                manceboList.Add(manc);
            }

            return manceboList;
        }

        public async Task<string> ConvocarManceboPcs(string prprov, string prdist, string prpadm, string prlocalid, string tipoconvocacao, DateTime dataApresentacao, string especialidade,string sessao, List<ManceboDto> mancebolist)
        {

            try
            {
                using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        foreach (var manceboDto in mancebolist)
                        {
                            var pic = new Pic();
                            pic.Codpics = 0.ToString();
                            pic.Picschave = Pbl.Stamp();
                            pic.Cprm = prprov;
                            pic.Qcriou = sessao;
                            pic.Qcdatahora = DateTime.Now;
                            pic.Qalterou = "";
                            pic.Qadatahora = DateTime.Now;
                            pic.Mancchave = manceboDto.Mancchave;
                            pic.Nim = manceboDto.Nim;
                            pic.Nome = manceboDto.Nome;
                            pic.Centro = false;
                            pic.TipoConvocacao = tipoconvocacao;
                            pic.Datapres = dataApresentacao;
                            pic.PassouPcs = false;
                            pic.Especialdad = especialidade;


                            pic.Prprov = prprov;
                            pic.Codprprov = _provService.GetProvDesc(prprov).Codprov;

                            if (!string.IsNullOrEmpty(prdist))
                            {
                                pic.Prdist = prdist;
                                pic.Codprdist = _distritoService.GetDistDesc(prdist).Coddist;
                            }
                            else if (!string.IsNullOrEmpty(manceboDto.Prdist))
                            {
                                pic.Prdist = manceboDto.Prdist;
                                pic.Codprdist = _distritoService.GetDistDesc(manceboDto.Prdist).Coddist;
                            }

                            if (!string.IsNullOrEmpty(prpadm))
                            {
                                pic.Prpadm = prpadm;
                                pic.Codprpadm = _padService.GetPadDesc(prpadm).Codpad;
                            }
                            else if (!string.IsNullOrEmpty(manceboDto.Prpadm))
                            {
                                pic.Prpadm = manceboDto.Prpadm;
                                pic.Codprpadm = _padService.GetPadDesc(manceboDto.Prpadm).Codpad;
                            }
                            else
                            {
                                pic.Prpadm = string.Empty;
                            }

                            if (!string.IsNullOrEmpty(prlocalid))
                            {
                                pic.Prlocalid = prlocalid;
                                pic.Codprlocalid = _localidService.GetLocalidDesc(prlocalid).Codlocalid;
                            }
                            else if (!string.IsNullOrEmpty(manceboDto.Prlocalid))
                            {
                                pic.Prlocalid = manceboDto.Prlocalid;
                                pic.Codprlocalid = _localidService.GetLocalidDesc(manceboDto.Prlocalid).Codlocalid;
                            }
                            else
                            {
                                pic.Prlocalid = string.Empty;
                            }

                            var result = await _picRepository.Criar(pic);
                            if (result != null)
                            {
                                var manceboEncontrado = await _manceboRepository.Obter(u => u.Mancchave == manceboDto.Mancchave);
                                manceboEncontrado.Situacao = "Conscrito";
                                var manceboModelo = _mapper.Map<Mancebo>(manceboEncontrado);
                                bool resultMancebo = await _manceboRepository.Editar(manceboModelo);
                                if (resultMancebo)
                                {
                                    
                                }
                            }
                        }

                        dbtransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        dbtransaction.Rollback();
                        throw new TaskCanceledException("Erro: " + ex.Message);
                    }
                }
                return "Os Mancebos foram seleccionados com sucesso.";

            }
            catch (Exception ex)
            {
                var error = ex.Message;
                return "Não foi possivel seleccionar mancebos.";
            }


        }

        public async Task<ManceboDto> GetConvocacaoDirectaPcs(string nimNome)
        {
            ManceboDto manceboDto;
            try
            {
                if (!string.IsNullOrEmpty(nimNome))
                {
                    var cond = CheckInt(nimNome) ? $" nim={nimNome}" : $" lTrim(rTrim(nome)) like '%{nimNome.Trim()}%'";
                    var qry = "select * from mancebo where lTrim(rTrim(situacao)) in ('Pronto a Classificar','Conscrito') and " + cond;
                    var manceboDt = await _manceboRepository.GetDataTable(qry);
                    manceboDto= ConvertDataTableToManceboDto(manceboDt);

                    if (manceboDto.Nome!=null)
                    {
                        return manceboDto;
                    }
                    else
                    {
                        return null;
                    }

                    
                }
                else
                {
                    return null;
                }

            }
            catch
            {
                throw;
            }
        }

        public async Task<string> ConvocacaoDirectaManceboPcs(string tipoconvocacao, DateTime dataApresentacao, string especialidade, string sessao,ManceboDto mancebo)
        {
            var resultado = string.Empty;

            var pic = new Pic();
            pic.Codpics = 0.ToString();
            pic.Picschave = Pbl.Stamp();
            pic.Qcriou = sessao;
            pic.Qcdatahora = DateTime.Now;
            pic.Qalterou = "";
            pic.Qadatahora = DateTime.Now;
            pic.Mancchave = mancebo.Mancchave;
            pic.Nim = mancebo.Nim;
            pic.Nome = mancebo.Nome;
            pic.Centro = false;
            pic.TipoConvocacao = tipoconvocacao;
            pic.Datapres = dataApresentacao;
            pic.PassouPcs = false;
            pic.Especialdad = especialidade;


            try
            {
                using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(mancebo.Prprov))
                        {
                            if (!string.IsNullOrEmpty(mancebo.Cprm))
                            {
                                if (mancebo.Prprov.Trim() == mancebo.Cprm.Trim())
                                {
                                    if (!string.IsNullOrEmpty(mancebo.Prdist))
                                    {
                                        if (!string.IsNullOrEmpty(mancebo.Prpadm))
                                        {
                                            pic.Prprov = mancebo.Prprov;
                                            pic.Codprprov = _provService.GetProvDesc(mancebo.Prprov).Codprov;
                                            pic.Cprm = mancebo.Cprm;
                                            pic.Prdist = mancebo.Prdist;
                                            pic.Codprdist = _distritoService.GetDistDesc(mancebo.Prdist).Coddist;
                                            pic.Prpadm = mancebo.Prpadm;
                                            pic.Codprpadm = _padService.GetPadDesc(mancebo.Prpadm).Codpad;
                                            pic.Prlocalid = mancebo.Prlocalid;
                                            pic.Codprlocalid = _localidService.GetLocalidDesc(mancebo.Prlocalid).Codlocalid;

                                            var qry = $"select * from pics where nim={Convert.ToInt64(pic.Nim)}";
                                            var picDt = await _manceboRepository.GetDataTable(qry);
                                            if (picDt.Rows.Count == 0)
                                            {
                                                var result = await _picRepository.Criar(pic);
                                                if (result != null)
                                                {
                                                    var manceboEncontrado = await _manceboRepository.Obter(u => u.Mancchave == mancebo.Mancchave);
                                                    manceboEncontrado.Situacao = "Conscrito";
                                                    var manceboModelo = _mapper.Map<Mancebo>(manceboEncontrado);
                                                    bool resultMancebo = await _manceboRepository.Editar(manceboModelo);
                                                    if (resultMancebo)
                                                    {
                                                        resultado = "O Mancebo seleccionado com sucesso";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                resultado = "O Mancebo já foi seleccionado";
                                            }
                                        }

                                    }
                                    else
                                    {
                                        resultado = "O Distrito onde recenseou não pode estar vazio por favor";
                                    }

                                }
                                else
                                {
                                    resultado = "O nome do CPRM e nome da Província do CPRM não pode ser diferente, actualiza nome CPRM ou  Província do CPRM por favor!";
                                }

                            }
                            else
                            {
                                resultado = "O nome do CPRM não pode estar vazio, tem que actualizar por favor!";
                            }

                        }
                        else
                        {
                            resultado = "O nome da Província do CPRM não pode estar vazio, tem que actualizar por favor!";
                        }

                        dbtransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        dbtransaction.Rollback();
                        throw new TaskCanceledException("Erro: " + ex.Message);
                    }
                }
                return resultado;
            }
            catch (Exception ex)
            {
                var error = ex.Message;
                resultado = "Não foi possivel seleccionar mancebos.";
                return resultado;
            }
            
        }

        public async Task<List<ConvocacaoIncorpDto>> GetConvocacaoManceboIncorporacao(string prprov, string prdist,string prpadm, string prlocalid, DateTime dataNascInicio,
            DateTime dataNascFim, bool intervaloAnos, string nivelAcademico, string especialidade, DateTime dataRealizPcsInicio,
            DateTime dataRealizPcsFim, bool intervaloData)
        {
            string cond = string.Empty;

            if (!string.IsNullOrEmpty(prprov))
            {
                cond = $" and pics.prprov = '{prprov.Trim()}' ";
            }
            if (!string.IsNullOrEmpty(prdist))
            {
                cond = cond + $" and pics.prdist = '{prdist.Trim()}'";
            }
            if (!string.IsNullOrEmpty(prpadm))
            {
                cond = cond + $" and pics.prpadm = '{prpadm.Trim()}' ";
            }
            if (!string.IsNullOrEmpty(prlocalid))
            {
                cond = cond + $" and pics.prlocalid = '{prlocalid.Trim()}' ";
            }


            if (!string.IsNullOrEmpty(especialidade))
            {
                cond = cond + $" and espcialdadOrient = '{especialidade.Trim()}'";
            }

            if (intervaloAnos)
            {
                cond = cond + $" and year(datanasc) >={dataNascInicio.Year} and year(datanasc) <={dataNascFim.Year}";
            }
            else
            {
                cond = cond + $" and year(datanasc) ={dataNascInicio.Year}";
            }

            if (intervaloData)
            {
                cond = cond + $" and convert(datetime, convert(varchar(10), dataReal, 102)) >= convert(datetime,'{dataRealizPcsInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), dataReal, 102)) <= convert(datetime,'{dataRealizPcsFim:yyyy/MM/dd}')";
            }
            else
            {
                cond = cond + $" and convert(datetime, convert(varchar(10), dataReal, 102)) = convert(datetime,'{dataRealizPcsInicio:yyyy/MM/dd}')";
            }

            if (!string.IsNullOrEmpty(nivelAcademico))
            {
                if (nivelAcademico.Trim() == "NIVEL BASICO")
                {
                    cond = cond + $" and niveltec in (select descricao from nivel where codnivel>=6 and  codnivel<=12)";
                }
                else
                {
                    cond = cond + $" and niveltec='{nivelAcademico.Trim()}'";
                }
            }
            
            var qry = $@"select  pics.cprm,sum(iif(sexo='M',1,0)) as MM, sum(iif(sexo='F',1,0)) as FF, 0 as M2, 0 as F2
                      from pics inner join mancebo on pics.mancchave=mancebo.mancchave inner join psicot on pics.picschave=psicot.picschave  inner join orient on orient.picschave=pics.picschave
                      where pics.cprm='{prprov.Trim()}' {cond} and situacao='Pronto a Incorporar' and centro=0
                      group by pics.cprm";

            var resultDt = await _manceboRepository.GetDataTable(qry);

            if (resultDt.Rows.Count > 0)
            {
               var convocacaoIncorp = GetConvocacaoIncorp(resultDt);
                return convocacaoIncorp;
            }
            else
            {
                //throw new Exception("A sua pesquisa não tem registos.");
                return null;
            }
        }

        public async Task<List<PicDto>> GetConvocacaoIncorporacao(ConvocacaoIncorpDto convocacaoIncorp)
        {
            string cond = string.Empty;

            if (!string.IsNullOrEmpty(convocacaoIncorp.Prprov))
            {
                cond = $" and pics.prprov = '{convocacaoIncorp.Prprov.Trim()}' ";
            }
            if (!string.IsNullOrEmpty(convocacaoIncorp.Prdist))
            {
                cond = cond + $" and pics.prdist = '{convocacaoIncorp.Prdist.Trim()}'";
            }
            if (!string.IsNullOrEmpty(convocacaoIncorp.Prpadm))
            {
                cond = cond + $" and pics.prpadm = '{convocacaoIncorp.Prpadm.Trim()}' ";
            }
            if (!string.IsNullOrEmpty(convocacaoIncorp.Prlocalid))
            {
                cond = cond + $" and pics.prlocalid = '{convocacaoIncorp.Prlocalid.Trim()}' ";
            }


            if (!string.IsNullOrEmpty(convocacaoIncorp.Especialidade))
            {
                cond = cond + $" and espcialdadOrient = '{convocacaoIncorp.Especialidade.Trim()}'";
            }

            if (convocacaoIncorp.IntervaloAnos)
            {
                cond = cond + $" and year(datanasc) >={convocacaoIncorp.DataNascInicio.Year} and year(datanasc) <={convocacaoIncorp.DataNascFim.Year}";
            }
            else
            {
                cond = cond + $" and year(datanasc) ={convocacaoIncorp.DataNascInicio.Year}";
            }

            if (convocacaoIncorp.IntervaloData)
            {
                cond = cond + $" and convert(datetime, convert(varchar(10), dataReal, 102)) >= convert(datetime,'{convocacaoIncorp.DataRealizPcsInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), dataReal, 102)) <= convert(datetime,'{convocacaoIncorp.DataRealizPcsFim:yyyy/MM/dd}')";
            }
            else
            {
                cond = cond + $" and convert(datetime, convert(varchar(10), dataReal, 102)) = convert(datetime,'{convocacaoIncorp.DataRealizPcsInicio:yyyy/MM/dd}')";
            }

            if (!string.IsNullOrEmpty(convocacaoIncorp.NivelAcademico))
            {
                if (convocacaoIncorp.NivelAcademico.Trim() == "NIVEL BASICO")
                {
                    cond = cond + $" and niveltec in (select descricao from nivel where codnivel>=6 and  codnivel<=12)";
                }
                else
                {
                    cond = cond + $" and niveltec='{convocacaoIncorp.NivelAcademico.Trim()}'";
                }
            }

            if (string.IsNullOrEmpty(convocacaoIncorp.NrMasculinoIntroduzir))
            {
                convocacaoIncorp.NrMasculinoIntroduzir = "0";
            }

            if (string.IsNullOrEmpty(convocacaoIncorp.NrFemininoIntroduzir))
            {
                convocacaoIncorp.NrFemininoIntroduzir = "0";
            }

            var qry = $@"select top {convocacaoIncorp.NrMasculinoIntroduzir.Trim()} pics.nim, pics.nome from  mancebo join pics on pics.mancchave=mancebo.mancchave inner join psicot on pics.picschave=psicot.picschave inner join orient on orient.picschave=pics.picschave where pics.cprm='{convocacaoIncorp.Cprm.Trim()}' and centro=0 and situacao='Pronto a Incorporar' {cond} and  sexo='M' 
                            union all
                            select top {convocacaoIncorp.NrFemininoIntroduzir.Trim()} pics.nim, pics.nome from  mancebo join pics on pics.mancchave = mancebo.mancchave inner join psicot on pics.picschave=psicot.picschave inner join orient on orient.picschave=pics.picschave where pics.cprm = '{convocacaoIncorp.Cprm.Trim()}' and centro=0 and situacao='Pronto a Incorporar' {cond} and sexo = 'F' ";

            var resultDt = await _manceboRepository.GetDataTable(qry);
            if (resultDt.Rows.Count>0)
            {
                var picDtoList = GetConvocacaoIncorpMancebo(resultDt);
                return picDtoList;
            }
            else
            {
                return null;
            }
        }

        public async Task<string> ConvocacaoIncorporacaoMancebo(string especialidade, string destino, string cib, string turno,string sessao, List<PicDto> picList)
        {
            

            try
            {
                using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        foreach (var picDto in picList)
                        {
                            var picEncontrado = await _picRepository.Obter(u => u.Nim == picDto.Nim);
                            picEncontrado.Centro = true;
                            picEncontrado.Especialdad = especialidade;
                            picEncontrado.Qalterou = sessao;
                            picEncontrado.Qadatahora = DateTime.Now;
                            bool resultPic = await _picRepository.Editar(picEncontrado);
                            if (resultPic)
                            {
                                var manceboEncontrado = await _manceboRepository.Obter(u => u.Nim == picDto.Nim);
                                manceboEncontrado.Situacao = "Alistado";
                                manceboEncontrado.Anoincorp = DateTime.Now;
                                manceboEncontrado.Turno = turno;
                                manceboEncontrado.Cibm = cib;
                                manceboEncontrado.Destino = destino;
                                bool resultMancebo = await _manceboRepository.Editar(manceboEncontrado);
                                if (resultMancebo)
                                {
                                    
                                }
                            }

                        }
                        dbtransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        dbtransaction.Rollback();
                        throw new TaskCanceledException("Erro: " + ex.Message);
                    }
                }

                return "Mancebo incorporado com sucesso";
            }
            catch (Exception ex)
            {
                var error = ex.Message;
                return "Não foi possivel incorporar mancebos.";
            }
        }

        public async Task<ManceboDto> GetConvocacaoDirectaIncorporacao(string nimNome)
        {
            ManceboDto manceboDto;
            try
            {
                if (!string.IsNullOrEmpty(nimNome))
                {
                    var cond = CheckInt(nimNome) ? $" nim={nimNome}" : $" lTrim(rTrim(nome)) like '%{nimNome.Trim()}%'";
                    var qry = "select nim,nome,mancchave,cprm,situacao from mancebo where lTrim(rTrim(situacao)) in ('Pronto a Incorporar','Alistado') and " + cond;
                    var manceboDt = await _manceboRepository.GetDataTable(qry);
                    manceboDto = ConvertDataTableToManceboDtoIncorp(manceboDt);

                    if (manceboDto.Nome != null)
                    {
                        return manceboDto;
                    }
                    else
                    {
                        return null;
                    }


                }
                else
                {
                    return null;
                }

            }
            catch
            {
                throw;
            }
        }

        public async Task<string> ConvocacaoDirectaManceboIncorp(string especialidade, string destino, string cib, string turno, string sessao,
            ManceboDto mancebo)
        {
            try
            {
                using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        var picEncontrado = await _picRepository.Obter(u => u.Nim == mancebo.Nim);
                        if (!picEncontrado.Centro)
                        {
                            picEncontrado.Centro = true;
                            picEncontrado.Especialdad = especialidade;
                            picEncontrado.Qalterou = sessao;
                            picEncontrado.Qadatahora = DateTime.Now;
                            bool resultPic = await _picRepository.Editar(picEncontrado);
                            if (resultPic)
                            {
                                var manceboEncontrado = await _manceboRepository.Obter(u => u.Nim == mancebo.Nim);
                                manceboEncontrado.Situacao = "Alistado";
                                manceboEncontrado.Anoincorp = DateTime.Now;
                                manceboEncontrado.Turno = turno;
                                manceboEncontrado.Cibm = cib;
                                manceboEncontrado.Destino = destino;
                                bool resultMancebo = await _manceboRepository.Editar(manceboEncontrado);
                                if (resultMancebo)
                                {

                                }
                            }
                        }
                        else
                        {
                            return "Não foi possivel apurar mancebo porque já foi apurado.";
                        }

                        


                        dbtransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        dbtransaction.Rollback();
                        throw new TaskCanceledException("Erro: " + ex.Message);
                    }
                }
                return "Mancebo incorporado com sucesso";
            }

            catch (Exception ex)
            {
                var error = ex.Message;
                return "Não foi possivel incorporar mancebos.";
            }
        }

        public async Task<ManceboDto> GetIncorporarMancebo(string nimNome)
        {
            ManceboDto manceboDto;
            try
            {
                if (!string.IsNullOrEmpty(nimNome))
                {
                    var cond = CheckInt(nimNome) ? $" nim={nimNome}" : $" lTrim(rTrim(nome)) like '%{nimNome.Trim()}%'";
                    var qry = "select nim,nome,mancchave,cprm,situacao from mancebo where lTrim(rTrim(situacao)) in ('Alistado','Recruta Incorporado') and " + cond;
                    var manceboDt = await _manceboRepository.GetDataTable(qry);
                    manceboDto = ConvertDataTableToManceboDtoIncorp(manceboDt);

                    if (manceboDto.Nome != null)
                    {
                        return manceboDto;
                    }
                    else
                    {
                        return null;
                    }


                }
                else
                {
                    return null;
                }

            }
            catch
            {
                throw;
            }
        }

        public async Task<string> IncorporarMancebo(string situacao, DateTime anoincorp, string centronstrucaobasica, string sessao,ManceboDto mancebo)
        {
            try
            {
                using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        var picEncontrado = await _picRepository.Obter(u => u.Nim == mancebo.Nim);
                        if (picEncontrado.Centro)
                        {

                            var manceboEncontrado = await _manceboRepository.Obter(u => u.Nim == mancebo.Nim);
                            manceboEncontrado.Situacao = situacao.Trim();
                            manceboEncontrado.Anoincorp = anoincorp;
                            manceboEncontrado.Cibm = centronstrucaobasica;
                            manceboEncontrado.Qalterou = sessao;
                            manceboEncontrado.Qadatahora = DateTime.Now;
                            bool resultMancebo = await _manceboRepository.Editar(manceboEncontrado);
                            if (resultMancebo)
                            {

                            }
                        }
                        else
                        {
                            return "Não foi possivel incorporar mancebo.";
                        }




                        dbtransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        dbtransaction.Rollback();
                        throw new TaskCanceledException("Erro: " + ex.Message);
                    }
                }
                return "Mancebo incorporado com sucesso";
            }

            catch (Exception ex)
            {
                var error = ex.Message;
                return "Não foi possivel incorporar mancebos.";
            }
        }

        public async Task<List<ManceboDto>> GetManceboOcorrencia(string tipoocorrencia)
        {
            var ano = DateTime.Now.ToString("yyyy-MM-dd");
            var ocorrenciaDt = await _manceboRepository.GetDataTable($"select mancebo.nim,mancebo.nome,ocorrencias.mancchave from mancebo join ocorrencias on mancebo.mancchave=ocorrencias.mancchave where ocorrencias.datainicio<'{ano}' and ocorrencias.descricao='{tipoocorrencia.Trim()}'");
            var manceboDto =  GetOcorrencia(ocorrenciaDt);
            return manceboDto;
        }

        

        public async Task<List<ManceboDto>> GetConvocadoPcs(ManceboConvocacaoDto manceboConvocacao)
        {
            var condicao = string.Empty;
            var qry = string.Empty;


            if (string.IsNullOrEmpty(manceboConvocacao.Prprov))
            {
                throw new TaskCanceledException(@"Por favor preencha a província!");
            }

            if (!string.IsNullOrEmpty(manceboConvocacao.Recprovchave))
            {
                condicao = $"codprprov = {_provService.GetProvByChave(manceboConvocacao.Recprovchave.Trim()).Codprov} ";
            }

            if (!string.IsNullOrEmpty(manceboConvocacao.Prdist))
            {
                condicao = condicao + $" and prdist = '{manceboConvocacao.Prdist.Trim()}'";
            }

            if (!string.IsNullOrEmpty(manceboConvocacao.Prpadm))
            {
                condicao = condicao + $" and prpadm = '{manceboConvocacao.Prpadm.Trim()}'";
            }
            if (!string.IsNullOrEmpty(manceboConvocacao.Reclocalidchave))
            {
                condicao = condicao + $" and codprlocalid = {_localidService.GetLocalidByChave(manceboConvocacao.Reclocalidchave.Trim()).Codlocalid} ";
            }
            if (!string.IsNullOrEmpty(manceboConvocacao.NivelAcademico))
            {
                condicao = condicao + $" and niveltec in('{manceboConvocacao.NivelAcademico.Trim()}') ";
            }

            if (!manceboConvocacao.AmbosSexos)
            {
                if (!string.IsNullOrEmpty(manceboConvocacao.Sexo))
                {
                    condicao = condicao + $" and sexo ='{manceboConvocacao.Sexo.Trim()}'";
                }
                else
                {
                    throw new TaskCanceledException(@"Escolhe Sexo Por Favor!");
                }
            }
            else
            {
                condicao = condicao + $"";
            }

            if (manceboConvocacao.IntervaloAnos)
            {
                condicao = condicao + $" and year(datanasc) >={manceboConvocacao.DataNascInicio.Year} and year(datanasc) <={manceboConvocacao.DataNascFim.Year}";
            }
            else
            {
                condicao = condicao + $" and year(datanasc) ={manceboConvocacao.DataNascInicio.Year}";
            }

            if (!string.IsNullOrEmpty(manceboConvocacao.Curso))
            {
                condicao = condicao + $" and curso ='{manceboConvocacao.Curso.Trim()}'";
            }
             qry = $"SELECT nim,nome,mancchave,cprm from mancebo  where {condicao} and situacao='Conscrito' ";


            var manceboList = new List<ManceboDto>();
            try
            {
                var manceboDt = await _manceboRepository.GetDataTable(qry);
                manceboList = GetManceboConvocadoPcs(manceboDt);
                return manceboList;
            }
            catch (Exception ex)
            {
                return manceboList;

            }
        }

        public async Task<List<ManceboDto>> GetControlIncorporacao(string prov, string turno, string sexo, string nivelAcademico, DateTime dataIncorpInicio,
            DateTime dataIncorpFim, bool intervaloAnos, string situacao)
        {
            var cond = string.Empty;
            if (!string.IsNullOrEmpty(situacao))
            {
                cond = $" situacao='{situacao.Trim()}'";
            }

            if (!string.IsNullOrEmpty(prov))
            {
                cond = cond + $" and cprm='{prov.Trim()}'";
            }
            if (!string.IsNullOrEmpty(turno))
            {
                cond = cond + $" and turno='{turno.Trim()}'";
            }

            if (sexo == @"Masculino".Trim())
            {
                cond = cond + $" and sexo='M'";
            }
            else if (sexo == @"Feminino".Trim())
            {
                cond = cond + $" and sexo='F'";
            }

            if (!string.IsNullOrEmpty(nivelAcademico))
            {
                cond = cond + $" and niveltec='{nivelAcademico.Trim()}'";
            }

            if (intervaloAnos)
            {
                cond = cond + $" and convert(datetime, convert(varchar(10), anoincorp, 102)) >= convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), anoincorp, 102)) <= convert(datetime,'{dataIncorpFim:yyyy/MM/dd}')";
            }
            else
            {
                cond = cond + $" and convert(datetime, convert(varchar(10), anoincorp, 102)) = convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}')";
            }

            var qry = $"select nim,nome,cprm,mancchave from mancebo where  {cond}";
            var manceboDt = await _manceboRepository.GetDataTable(qry);
            var result = GetManceboConvocadoPcs(manceboDt);
            return result;

        }

        public async Task<ManceboDto> GetManceboDeclaracao(string nimNome)
        {
            ManceboDto manceboDto;
            try
            {
                if (!string.IsNullOrEmpty(nimNome))
                {
                    var cond = CheckInt(nimNome) ? $" nim={nimNome}" : $" lTrim(rTrim(nome)) like '%{nimNome.Trim()}%'";
                    var qry = "select * from mancebo where " + cond;
                    var manceboDt = await _manceboRepository.GetDataTable(qry);
                    manceboDto = ConvertDataTableToManceboDto(manceboDt);

                    if (manceboDto.Nome != null)
                    {
                        return manceboDto;
                    }
                    else
                    {
                        return null;
                    }


                }
                else
                {
                    return null;
                }

            }
            catch
            {
                throw;
            }
        }
        
        public async Task<bool> CheckNumeroDocumentos(string numdoc)
        {
            var qry = $"select numdoc from mancdoc where lTrim(rTrim(numdoc))='{numdoc}'";
            var mancDt = await _mancdocRepository.GetDataTable(qry);
            return mancDt.Rows.Count != 0;
        }

        private List<ManceboDto> GetManceboConvocadoPcs(DataTable manceboDt)
        {
            var manceboList = new List<ManceboDto>();
            foreach (DataRow item in manceboDt.Rows)
            {
                var manceboDto = new ManceboDto();
                manceboDto.Nim = Convert.ToInt64(item["nim"]);
                manceboDto.Nome = item["nome"].ToString();
                manceboDto.Mancchave = item["mancchave"].ToString();
                manceboDto.Cprm = item["cprm"].ToString();
                manceboList.Add(manceboDto);
            }

            return manceboList;
        }

        private List<ManceboDto> GetOcorrencia(DataTable ocorrenciaDt)
        {
            var manceboDtoList = new List<ManceboDto>();
            foreach (DataRow item in ocorrenciaDt.Rows)
            {
                var manceboDto = new ManceboDto();
                manceboDto.Nim = Convert.ToInt64(item["nim"]);
                manceboDto.Nome = item["nome"].ToString();
                manceboDto.Mancchave = item["mancchave"].ToString();
                manceboDtoList.Add(manceboDto);
            }

            return manceboDtoList;
        }


        private List<ConvocacaoIncorpDto> GetConvocacaoIncorp(DataTable resultDt)
        {
            var convocacaoIncorpList = new List<ConvocacaoIncorpDto>();
            foreach (DataRow item in resultDt.Rows)
            {
                var convocacaoIncorp = new ConvocacaoIncorpDto();
                convocacaoIncorp.Masculino = Convert.ToInt32(item["MM"]);
                convocacaoIncorp.Feminino = Convert.ToInt32(item["FF"]);
                convocacaoIncorp.Cprm = item["cprm"].ToString();
                convocacaoIncorpList.Add(convocacaoIncorp);
            }

            return convocacaoIncorpList;
        }

        private List<PicDto> GetConvocacaoIncorpMancebo(DataTable resultDt)
        {
            var picList = new List<PicDto>();
            foreach (DataRow item in resultDt.Rows)
            {
                var pic = new PicDto();
                pic.Nim = Convert.ToInt64(item["nim"]);
                pic.Nome = item["nome"].ToString();
                picList.Add(pic);
            }

            return picList;
        }

        #endregion


        private ManceboDto ConvertDataTableToManceboDto(DataTable table)
        {
            var manceboDto = new ManceboDto();
            foreach (DataRow item in table.Rows)
            {
                manceboDto.Codmanc = !string.IsNullOrEmpty(item["codmanc"].ToString()) ? Convert.ToDecimal(item["codmanc"]) : 0;
                manceboDto.Mancchave = item["mancchave"].ToString();
                manceboDto.Cprm = item["cprm"].ToString();
                manceboDto.Nome = item["nome"].ToString();
                manceboDto.Sexo = item["sexo"].ToString();
                manceboDto.Altura = item["altura"].ToString();
                manceboDto.Estcivil = item["estcivil"].ToString();
                manceboDto.Peso = !string.IsNullOrEmpty(item["peso"].ToString()) ? Convert.ToDecimal(item["peso"]) : 0;
                manceboDto.Pai = item["pai"].ToString();
                manceboDto.Mae = item["mae"].ToString();
                manceboDto.Filhos = !string.IsNullOrEmpty(item["filhos"].ToString()) ? Convert.ToDecimal(item["filhos"]) : 0;
                manceboDto.Calcado = item["calcado"].ToString();
                manceboDto.Nim = Convert.ToInt64(item["nim"]);
                manceboDto.Idadincorp = !string.IsNullOrEmpty(item["idadincorp"].ToString()) ? Convert.ToDecimal(item["idadincorp"]) : 0;
                manceboDto.Volunt = item["volunt"].ToString()!=null && Convert.ToBoolean(item["volunt"]);
                manceboDto.Anoincorp = item["anoincorp"].ToString();
                manceboDto.Encfamil = !string.IsNullOrEmpty(item["encfamil"].ToString()) ? Convert.ToDecimal(item["encfamil"]) : 0;
                manceboDto.Tipconvoc = item["tipconvoc"].ToString();
                manceboDto.Obsidade = !string.IsNullOrEmpty(item["obsidade"].ToString()) ? Convert.ToDecimal(item["obsidade"]) : 0;
                manceboDto.Datanasc = Convert.ToDateTime(item["datanasc"]);
                manceboDto.Recens = item["recens"].ToString();
                manceboDto.Mpais = item["mpais"].ToString();
                manceboDto.Codmpais = !string.IsNullOrEmpty(item["codmpais"].ToString()) ? Convert.ToDecimal(item["codmpais"]) : 0;
                manceboDto.Mprov = item["mprov"].ToString();
                manceboDto.Codmprov = !string.IsNullOrEmpty(item["codmprov"].ToString()) ? Convert.ToDecimal(item["codmprov"]) : 0;
                manceboDto.Mdist = item["mdist"].ToString();
                manceboDto.Codmdist = !string.IsNullOrEmpty(item["codmdist"].ToString()) ? Convert.ToDecimal(item["codmdist"]) : 0;
                manceboDto.Mpadm = item["mpadm"].ToString();
                manceboDto.Codmpadm = !string.IsNullOrEmpty(item["codmpadm"].ToString()) ? Convert.ToDecimal(item["codmpadm"]) : 0;
                manceboDto.Mlocalid = item["mlocalid"].ToString();
                manceboDto.Codmlocalid = !string.IsNullOrEmpty(item["codmlocalid"].ToString()) ? Convert.ToDecimal(item["codmlocalid"]) : 0;
                manceboDto.Npais = item["npais"].ToString();
                manceboDto.Codnpais = !string.IsNullOrEmpty(item["codnpais"].ToString()) ? Convert.ToDecimal(item["codnpais"]) : 0;
                manceboDto.Nprov = item["nprov"].ToString();
                manceboDto.Codnprov = !string.IsNullOrEmpty(item["codnprov"].ToString()) ? Convert.ToDecimal(item["codnprov"]) : 0;
                manceboDto.Ndist = item["ndist"].ToString();
                manceboDto.Codndist = !string.IsNullOrEmpty(item["codndist"].ToString()) ? Convert.ToDecimal(item["codndist"]) : 0;
                manceboDto.Npadm = item["npadm"].ToString();
                manceboDto.Codnpadm = !string.IsNullOrEmpty(item["codnpadm"].ToString()) ? Convert.ToDecimal(item["codnpadm"]) : 0;
                manceboDto.Nlocalid = item["nlocalid"].ToString();
                manceboDto.Codnlocalid = !string.IsNullOrEmpty(item["codnlocalid"].ToString()) ? Convert.ToDecimal(item["codnlocalid"]) : 0;
                manceboDto.Prpais = item["prpais"].ToString();
                manceboDto.Codprpais = !string.IsNullOrEmpty(item["codprpais"].ToString()) ? Convert.ToDecimal(item["codprpais"]) : 0;
                manceboDto.Prprov = item["prprov"].ToString();
                manceboDto.Codprprov = !string.IsNullOrEmpty(item["codprprov"].ToString()) ? Convert.ToDecimal(item["codprprov"]) : 0;
                manceboDto.Prdist = item["prdist"].ToString();
                manceboDto.Codprdist = !string.IsNullOrEmpty(item["codprdist"].ToString()) ? Convert.ToDecimal(item["codprdist"]) : 0;
                manceboDto.Prpadm = item["prpadm"].ToString();
                manceboDto.Codprpadm = !string.IsNullOrEmpty(item["codprpadm"].ToString()) ? Convert.ToDecimal(item["codprpadm"]) : 0;
                manceboDto.Prlocalid = item["prlocalid"].ToString();
                manceboDto.Codprlocalid = !string.IsNullOrEmpty(item["codprlocalid"].ToString()) ? Convert.ToDecimal(item["codprlocalid"]) : 0;
                manceboDto.Gruposang = item["gruposang"].ToString();
                manceboDto.Morada = item["morada"].ToString();
                manceboDto.Morquart = item["morquart"].ToString();
                manceboDto.Morncasa = item["morncasa"].ToString();
                manceboDto.Pais = item["pais"].ToString();
                manceboDto.Nacional = item["nacional"].ToString();
                manceboDto.Nascpd = item["nascpd"].ToString();
                manceboDto.Codnpad = !string.IsNullOrEmpty(item["codnpad"].ToString()) ? Convert.ToDecimal(item["codnpad"]) : 0;
                manceboDto.Nasclocalid = item["nasclocalid"].ToString();
                manceboDto.Nascquart = item["nascquart"].ToString();
                manceboDto.Telef = !string.IsNullOrEmpty(item["telef"].ToString()) ? Convert.ToDecimal(item["telef"]) : 0;
                manceboDto.Email = item["email"].ToString();
                manceboDto.Telef2 = !string.IsNullOrEmpty(item["telef2"].ToString()) ? Convert.ToDecimal(item["telef2"]) : 0;
                manceboDto.Nuit = !string.IsNullOrEmpty(item["nuit"].ToString()) ? Convert.ToDecimal(item["nuit"]) : 0;
                manceboDto.Situacao = item["situacao"].ToString();
                manceboDto.Codsit = !string.IsNullOrEmpty(item["codsit"].ToString()) ? Convert.ToDecimal(item["codsit"]) : 0;
                manceboDto.Niveltec = item["niveltec"].ToString();
                manceboDto.Codnivel = !string.IsNullOrEmpty(item["codnivel"].ToString()) ? Convert.ToDecimal(item["codnivel"]) : 0;
                manceboDto.Conjugue = item["conjugue"].ToString();
                manceboDto.Bi = item["bi"].ToString();
                manceboDto.Talao = item["talao"].ToString();
                manceboDto.CeduloPessoal = item["ceduloPessoal"].ToString();
                manceboDto.Gsangue = item["gsangue"].ToString();
                manceboDto.Turno = item["turno"].ToString();
                manceboDto.Cibm = item["cibm"].ToString();
                manceboDto.Curso = item["curso"].ToString();
                manceboDto.Codcprm = item["codcprm"].ToString();
                manceboDto.Destino = item["destino"].ToString();
                manceboDto.Opcaoanoincorporacao = item["opcaoanoincorporacao"].ToString();
                manceboDto.OrgaoStamp = item["orgaoStamp"].ToString();
                manceboDto.OrgaoDescricao = item["orgaoDescricao"].ToString();
                manceboDto.UnidadeOrgaoStamp = item["unidadeOrgaoStamp"].ToString();
                manceboDto.UnidadeDescricao = item["unidadeDescricao"].ToString();
                manceboDto.Anodesmobilizacao = item["anodesmobilizacao"].ToString();
                manceboDto.OrdemServico = item["ordemServico"].ToString();
                manceboDto.UnidadeSen = item["unidadeSen"].ToString();
                manceboDto.Patente = item["patente"].ToString();
                manceboDto.EspecialidadeMilitar = item["especialidadeMilitar"].ToString();
                manceboDto.Celula = item["celula"].ToString();
            }

            return manceboDto;
        }

        private ManceboDto ConvertDataTableToManceboDtoIncorp(DataTable table)
        {
            var manceboDto = new ManceboDto();
            foreach (DataRow item in table.Rows)
            {
                
                manceboDto.Nim = Convert.ToInt64(item["nim"]);
                manceboDto.Nome = item["nome"].ToString();
                manceboDto.Mancchave = item["mancchave"].ToString();
                manceboDto.Cprm = item["cprm"].ToString();
                manceboDto.Situacao = item["situacao"].ToString();
                
            }

            return manceboDto;
        }

        private List<MancfamDto> GetMancfam(string mancchave)
        {
            var mancList = new List<MancfamDto>();
            var qry = $"select * from Mancfam where lTrim(rTrim(mancchave)) ='{mancchave.Trim()}' order by codpad";
            var mancfamDt = _manceboRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in mancfamDt.Rows)
            {
                var mancfam = new MancfamDto();
                mancfam.Nome = dr["nome"].ToString();
                mancfam.Grau = dr["grau"].ToString();
                mancfam.Grauchave= _unidadeService.GetUnidadechave(dr["grau"].ToString()).Result;
                mancfam.Morada = dr["morada"].ToString();
                mancfam.Prov = dr["prov"].ToString();
                mancfam.Provfamchave= _provService.GetProvchaves(dr["prov"].ToString()).Result;
                mancfam.Codprov = Convert.ToDecimal(dr["codprov"]);
                mancfam.Dist = dr["dist"].ToString();
                mancfam.Distfamchave= _distritoService.GetDistchave(dr["dist"].ToString()).Result;
                mancfam.Coddist = Convert.ToDecimal(dr["coddist"]);
                mancfam.Pad = dr["pad"].ToString();
                mancfam.Padfamchave= _padService.GetPadchaveByPad(dr["pad"].ToString()).Result;
                mancfam.Codpad = Convert.ToDecimal(dr["codpad"]);
                mancfam.Ncasa = dr["ncasa"].ToString();
                mancfam.Contacto = dr["contacto"].ToString();
                mancfam.Mancchave = dr["mancchave"].ToString();
                mancfam.Mancfamchave = dr["mancfamchave"].ToString();
                mancfam.Contact = Convert.ToBoolean(dr["contact"]);
                mancList.Add(mancfam);
            }
            return mancList;

        }
        private List<ManclinguaDto> GetMancLingua(string mancchave)
        {
            var manlingList = new List<ManclinguaDto>();
            var qry = $"select * from Manclingua where lTrim(rTrim(mancchave)) ='{mancchave.Trim()}'";
            var linguaDt = _manceboRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in linguaDt.Rows)
            {
                var manclingua = new ManclinguaDto();
                manclingua.Lingua = dr["lingua"].ToString();
                manclingua.Linguachave= _sitService.GetSitDescChave(dr["lingua"].ToString()).Result;
                manclingua.Fala = dr["fala"].ToString();
                manclingua.Falachave = _sitService.GetSitDescChave(dr["fala"].ToString()).Result;
                manclingua.Leitura = dr["leitura"].ToString();
                manclingua.Leiturachave = _sitService.GetSitDescChave(dr["leitura"].ToString()).Result;
                manclingua.Escrita = dr["escrita"].ToString();
                manclingua.Escritachave = _sitService.GetSitDescChave(dr["escrita"].ToString()).Result;
                manclingua.Comp = dr["comp"].ToString();
                manclingua.Compchave = _sitService.GetSitDescChave(dr["comp"].ToString()).Result;
                manclingua.Materna = Convert.ToBoolean(dr["materna"]);
                manclingua.Manclinguastamp = dr["manclinguastamp"].ToString();
                manclingua.Mancchave = dr["mancchave"].ToString();
                manlingList.Add(manclingua);
            }

            return manlingList;
        }
        private List<MancdocDto> GetMancdoc(string mancchave)
        {
            var mancdocList = new List<MancdocDto>();
            var qry = $"select coddoc,mancchave,tipodoc,descricao,numdoc,dataemis,datavalid,localemis,classe,mancdocchave,ISNULL(tipoCartaConducao, 0 ) as tipoCartaConducao from mancdoc where lTrim(rTrim(mancchave))='{mancchave.Trim()}'";
            var mancdocDt = _manceboRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in mancdocDt.Rows)
            {
                var mancdoc = new MancdocDto();
                mancdoc.Coddoc = Convert.ToDecimal(dr["coddoc"]);
                mancdoc.Mancchave = dr["mancchave"].ToString();
                mancdoc.Tipodoc = dr["tipodoc"].ToString();
                mancdoc.Descricao = dr["descricao"].ToString();
                mancdoc.Numdoc = dr["numdoc"].ToString();
                mancdoc.Dataemis = Convert.ToDateTime(dr["dataemis"]).ToString("dd/MM/yyyy");
                mancdoc.Datavalid = Convert.ToDateTime(dr["datavalid"]).ToString("dd/MM/yyyy");
                mancdoc.Localemis=_provService.GetProvchaves(dr["localemis"].ToString()).Result;
                mancdoc.Classe = dr["classe"].ToString();
                mancdoc.Mancdocchave = dr["mancdocchave"].ToString();
                mancdoc.TipoCartaConducao = Convert.ToBoolean(dr["tipoCartaConducao"]);
                mancdoc.Docchave = _docService.GetDocumentoDesc(mancdoc.Descricao).Result;


                mancdocList.Add(mancdoc);
            }
            return mancdocList;
        }

        private List<FormacDto> GetFormac(string mancchave)
        {
            var qry = $"select * from formac where lTrim(rTrim(mancchave))='{mancchave.Trim()}'";
            var formacDt = _manceboRepository.GetDataTable(qry).Result;
            var formacList = new List<FormacDto>();
            foreach (DataRow dr in formacDt.Rows)
            {
                var formac = new FormacDto();
                formac.Codformac = Convert.ToDecimal(dr["codformac"]);
                formac.Formacchave = dr["formacchave"].ToString();
                formac.Curso = dr["curso"].ToString();
                formac.Cursochave = _cursoService.GetCursochave(dr["curso"].ToString()).Result;
                formac.Datainic = dr["datainic"].ToString();
                formac.Datafim = dr["datafim"].ToString();
                formac.Nivel = dr["nivel"].ToString();
                formac.Nivelchave = _nivelService.GetNivelDesc(dr["nivel"].ToString()).Result;
                formac.Instit = dr["instit"].ToString();
                formac.Unidchave = _unidadeService.GetUnidadechave(dr["instit"].ToString()).Result;
                formac.Paisformac = dr["paisformac"].ToString();
                formac.Paiseschave = _paisService.GetPaischave(dr["paisformac"].ToString()).Result;
                formac.Qcriou = dr["qcriou"].ToString();
                formac.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
                formac.Qalterou = dr["qalterou"].ToString();
                formac.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
                formac.Mancchave = dr["mancchave"].ToString();
                formac.Duracao = Convert.ToInt32(dr["duracao"]);
                formac.Anofomacao = dr["anofomacao"].ToString();
                formacList.Add(formac);
            }

            return formacList;
        }
        private Mancebo GetModelMancebo(ManceboDto modelo)
        {
            var manc = new Mancebo();
            manc.Codmanc = modelo.Codmanc;
            manc.Mancchave = modelo.Mancchave;
            manc.Cprm = modelo.Cprm;
            manc.Nome = modelo.Nome;
            manc.Sexo = modelo.Sexo;
            manc.Altura = modelo.Altura;
            manc.Estcivil = modelo.Estcivil;
            manc.Peso = modelo.Peso;
            manc.Pai = modelo.Pai;
            manc.Mae = modelo.Mae;
            manc.Filhos = modelo.Filhos;
            manc.Calcado = modelo.Calcado;
            manc.Idadincorp = modelo.Idadincorp;
            manc.Volunt = modelo.Volunt;
            manc.Anoincorp = Convert.ToDateTime(Pbl.SqlDateTime());
            manc.Encfamil = modelo.Encfamil;
            manc.Tipconvoc = modelo.Tipconvoc;
            manc.Obsidade = modelo.Obsidade;
            manc.Recens = modelo.Recens;
            manc.Mpais = modelo.Mpais;
            manc.Codmpais = modelo.Codmpais;
            manc.Mprov = modelo.Mprov;
            manc.Codmprov = GetCodprov(modelo.Mprovchave);
            manc.Mdist = modelo.Mdist;
            manc.Codmdist = GetCoddist(modelo.Mdistchave);
            manc.Mpadm = modelo.Mpadm;
            manc.Codmpadm = GetCodpad(modelo.Mpadchave);
            manc.Mlocalid = modelo.Mlocalid;
            manc.Codmlocalid = GetCodlocalid(modelo.Mlocalidchave);
            manc.Npais = modelo.Npais;
            manc.Codnpais = modelo.Codnpais;
            manc.Nprov = modelo.Nprov;
            manc.Codnprov = GetCodprov(modelo.Nascprovchave);
            manc.Ndist = modelo.Ndist;
            manc.Codndist = GetCoddist(modelo.Nascdistchave);
            manc.Npadm = modelo.Npadm;
            manc.Codnpadm = GetCodpad(modelo.Nascpadchave);
            manc.Nlocalid = modelo.Nlocalid;
            manc.Codnlocalid = GetCodlocalid(modelo.Nasclocalidchave);
            manc.Prpais = modelo.Prpais;
            manc.Codprpais = modelo.Codprpais;
            manc.Prprov = modelo.Prprov;
            manc.Codprprov = GetCodprov(modelo.Recprovchave);
            manc.Prdist = modelo.Prdist;
            manc.Codprdist = GetCoddist(modelo.Recdistchave);
            manc.Prpadm = modelo.Prpadm;
            manc.Codprpadm = GetCodpad(modelo.Recpadchave);
            manc.Prlocalid = modelo.Prlocalid;
            manc.Codprlocalid = GetCodlocalid(modelo.Reclocalidchave);
            manc.Gruposang = modelo.Gruposang;
            manc.Morada = modelo.Morada;
            manc.Morquart = modelo.Morquart;
            manc.Morncasa = modelo.Morncasa;
            manc.Pais = modelo.Pais;
            manc.Nacional = modelo.Nacional;
            manc.Nascpd = modelo.Nascpd;
            manc.Codnpad = modelo.Codnpad;
            manc.Nasclocalid = modelo.Nasclocalid;
            manc.Nascquart = modelo.Nascquart;
            manc.Telef = modelo.Telef;
            manc.Email = modelo.Email;
            manc.Telef2 = modelo.Telef2;
            manc.Nuit = modelo.Nuit;
            manc.Situacao = modelo.Situacao;
            manc.Codsit = modelo.Codsit;
            manc.Niveltec = modelo.Niveltec;
            manc.Codnivel = modelo.Codnivel;
            manc.Conjugue = modelo.Conjugue;

            if (modelo.Mancdoc != null && modelo.Mancdoc.Count>0)
            {
                var doc = modelo.Mancdoc[0];
                var docResult=ValidarBiTalaoCedula(doc);

                manc.Bi = docResult.bi;
                manc.Talao = docResult.talao;
                manc.CeduloPessoal = docResult.ceduloPessoal;
            }

            

            manc.Gsangue = modelo.Gsangue;
            manc.FotoMacebo = modelo.FotoMacebo;
            manc.Turno = modelo.Turno;
            manc.Cibm = modelo.Cibm;
            manc.Curso = modelo.Curso;
            manc.Codcprm = GetCodprov(modelo.Cprmchave).ToString(CultureInfo.InvariantCulture); 
            manc.Destino = modelo.Destino;
            manc.Teste = modelo.Teste;
            manc.Opcaoanoincorporacao = modelo.Opcaoanoincorporacao;
            manc.OrgaoStamp = modelo.OrgaoStamp;
            manc.OrgaoDescricao = modelo.OrgaoDescricao;
            manc.UnidadeOrgaoStamp = modelo.UnidadeOrgaoStamp;
            manc.UnidadeDescricao = modelo.UnidadeDescricao;
            manc.Anodesmobilizacao = Convert.ToDateTime(Pbl.SqlDateTime());
            manc.OrdemServico = modelo.OrdemServico;
            manc.UnidadeSen = modelo.UnidadeSen;
            manc.Patente = modelo.Patente;
            manc.EspecialidadeMilitar = modelo.EspecialidadeMilitar;
            manc.Celula = modelo.Celula;
            manc.Mancdocs = GetMancdocumento(modelo.Mancdoc);
            manc.Formacs = GetFormacs(modelo.Formac);
            manc.Manclinguas = GetManclingua(modelo.Manclingua);
            manc.Mancfams = GetMancfams(modelo.Mancfam);


            return manc;

        }

        


        private long GetNim(string codCprm,DateTime datanasc)
        {
            var qry = $"select isnull(MAX(CONVERT(int,SUBSTRING(Convert(varchar,nim),5,10))),0)+1 as nim  from mancebo where lTrim(rTrim(codcprm))={codCprm.Trim()}";
            var nimDt = _manceboRepository.GetDataTable(qry).Result;
            var num = nimDt.Rows[0]["nim"].ToString();
            var ano = new DateTime(datanasc.Year + 18, 1, 1);

            var nim = Pbl.GetNimMask(num, $"{codCprm.Trim()}", ano.Year.ToString().Substring(2, 2));
            return Convert.ToInt64(nim);
        }



        private bool ValidarDataNasc(DateTime datanasc,string nome)
        {
            var anoMenorMaior = DateTime.Now.Year - datanasc.Year;
            bool valido = false;
            if (anoMenorMaior < 18)
            {
                valido = false;
                throw new TaskCanceledException(nome + @" não tem idade suficiente para recensear!");
            }
            else if (anoMenorMaior >= 36)
            {
                valido = false;
                throw new TaskCanceledException(nome + @" não tem idade suficiente para recensear!");
            }
            else
            {
                valido = true;
            }

            return valido;
        }
        #region Validar Documento: Bi,Talao e Cedula
        private (string bi, string talao, string ceduloPessoal) ValidarBiTalaoCedula(MancdocDto mancdocDto)
        {
            string biDoc = string.Empty, talao = string.Empty, cedula = string.Empty;
            mancdocDto.Descricao= _docService.GetDocByDocchave(mancdocDto.Docchave).Descricao;
            var list = new List<string>
            {
                "A","B","C","D","E","F","G","H","I","J","K",
                "L","M","N","O","P","Q","R","S","T","V","U",
                "W","X","Y","Z"
            };

            if (mancdocDto.Descricao.Trim() == @"B.I.".Trim())
            {
                if (string.IsNullOrEmpty(mancdocDto.Numdoc))
                {
                    throw new TaskCanceledException(@"O número do Bilhete de Identidade não pode estar vazio!");
                }

                if (mancdocDto.Numdoc.Length != 13)
                {
                    throw new TaskCanceledException(@"O número do Bilhete de Identidade deve ter 13 Dígitos!");
                }

                var bi = mancdocDto.Numdoc.Trim();
                var bia = Convert.ToInt64(bi.Remove(12));
                if (Convert.ToInt64(bi.Remove(12)) != bia)
                {
                    throw new TaskCanceledException(@"O número do BI começa por 12 número e termina com Letra, por favor!");
                }
                if (!list.Contains(bi.Substring(12).ToUpper()))
                {
                    throw new TaskCanceledException(@"O número do BI termina por uma letra, por favor!");
                }
                var bii = bi.Remove(12) + bi.Substring(12).ToUpper();
                biDoc = bii;
                talao = "Tem BI";
                cedula = "Tem BI";
            }
            else if (mancdocDto.Descricao.Trim() == @"Talão".Trim())
            {
                try
                {
                    if (string.IsNullOrEmpty(mancdocDto.Numdoc))
                    {
                        throw new TaskCanceledException(@"O número do Talão não pode estar vazio, por favor!");
                    }

                    var reg = new Regex("^\\d{8}$");
                    var reg1 = new Regex("^\\d{9}$");
                    var reg2 = new Regex("^\\d{10}$");
                    var reg3 = new Regex("^\\d{11}$");
                    var reg4 = new Regex("^\\d{12}$");
                    var reg5 = new Regex("^\\d{13}$");
                    var reg6 = new Regex("^\\d{14}$");
                    var regx = new Regex("^\\d{15}$");
                     if (reg.IsMatch(mancdocDto.Numdoc) || reg1.IsMatch(mancdocDto.Numdoc) || reg2.IsMatch(mancdocDto.Numdoc) || reg3.IsMatch(mancdocDto.Numdoc) || reg4.IsMatch(mancdocDto.Numdoc) || reg5.IsMatch(mancdocDto.Numdoc) || reg6.IsMatch(mancdocDto.Numdoc) || regx.IsMatch(mancdocDto.Numdoc))
                    
                    {
                        var ta = Convert.ToInt64(mancdocDto.Numdoc.Trim());
                        var tal = Convert.ToInt64(mancdocDto.Numdoc.Trim());
                        if (Convert.ToInt64(ta) != tal)
                        {
                            throw new TaskCanceledException(@"O número do talão não tem letra por favor!");
                        }
                        biDoc = "Não tem BI";
                        talao = mancdocDto.Numdoc.Trim();
                        cedula = "Não tem BI";
                    }
                    else
                    {
                        throw new TaskCanceledException(@"O número do Talão deve ter de 8 ou 15 Dígitos (constituido por número)!");
                    }

                }
                catch (Exception ex)
                {
                    var exs = ex.Message;
                    throw new TaskCanceledException(@"O número Talão deve ter 8 ou 15 Dígitos!");
                }
            }
            else if (mancdocDto.Descricao.Trim() == @"Cédula Pessoal" || mancdocDto.Descricao.Trim() == @"Cedula Pessoal")
            {
                try
                {
                    if (string.IsNullOrEmpty(mancdocDto.Numdoc))
                    {
                        throw new TaskCanceledException(@"O número da Cédula Pessoal não pode estar vazio, por favor!");
                    }

                    var reg = new Regex("^\\d{1}$");
                    var reg1 = new Regex("^\\d{2}$");
                    var reg2 = new Regex("^\\d{3}$");
                    var reg3 = new Regex("^\\d{4}$");
                    var reg4 = new Regex("^\\d{5}$");
                    var reg5 = new Regex("^\\d{6}$");
                    var reg6 = new Regex("^\\d{7}$");
                    var reg7 = new Regex("^\\d{8}$");
                    var reg8 = new Regex("^\\d{9}$");
                    if (reg.IsMatch(mancdocDto.Numdoc) || reg1.IsMatch(mancdocDto.Numdoc) ||  reg2.IsMatch(mancdocDto.Numdoc) || reg3.IsMatch(mancdocDto.Numdoc) || reg4.IsMatch(mancdocDto.Numdoc) || reg5.IsMatch(mancdocDto.Numdoc) || reg6.IsMatch(mancdocDto.Numdoc) || reg7.IsMatch(mancdocDto.Numdoc) || reg8.IsMatch(mancdocDto.Numdoc))
                    {
                        biDoc = "Não tem BI";
                        talao = "Não tem BI";
                        cedula = mancdocDto.Numdoc.Trim();
                    }
                    else
                    {
                        throw new TaskCanceledException(@"O número da Cédula Pessoal deve ter de 1 até 9 Dígitos, por favor!");
                    }
                       
                }
                catch (Exception ex)
                {
                    var exs = ex.Message;
                    throw new TaskCanceledException(@"Erro: A Cédula Pessoal só tem 6 números.");
                }
            }

            return (biDoc, talao, cedula);
        }
        #endregion
        private decimal GetCodlocalid(string reclocalidchave)
        {
            var localidDto = _localidService.GetLocalidByChave(reclocalidchave);
            if (localidDto != null)
            {
                return localidDto.Codpad;
            }
            else
            {
                return 0;
            }
        }

        private decimal GetCodpad(string recpadchave)
        {
            var padDto = _padService.GetPadByChave(recpadchave);
            if (padDto!=null)
            {
                return padDto.Codpad;
            }
            else
            {
                return 0;
            }
        }

        private decimal GetCoddist(string recdistchave)
        {
            var distDto = _distritoService.GetDistByChave(recdistchave);
            if (distDto!=null)
            {
                return distDto.Coddist;
            }
            else
            {
                return 0;
            }
        }

        private decimal GetCodprov(string recprovchave)
        {
            var provDto = _provService.GetProvByChave(recprovchave);
            if (provDto!=null)
            {
                
                return provDto.Codprov;
            }
            else
            {
                return 0;
            }
        }

        private List<Mancdoc> GetMancdocumento(List<MancdocDto> mancdocList)
        {
            var mdocList = new List<Mancdoc>();
            if (mancdocList != null)
            {
                foreach (var mancdocDto in mancdocList)
                {
                    var mancdoc = new Mancdoc();
                    mancdoc.Coddoc = mancdocDto.Coddoc;
                    mancdoc.Mancchave = mancdocDto.Mancchave;
                    mancdoc.Tipodoc = string.IsNullOrEmpty(mancdoc.Tipodoc) ? "" : mancdocDto.Tipodoc;
                    mancdoc.Descricao = _docService.GetDocByDocchave(mancdocDto.Docchave).Descricao;
                    mancdoc.Numdoc = mancdocDto.Numdoc;
                    mancdoc.Dataemis = Convert.ToDateTime(!string.IsNullOrEmpty(mancdocDto.Dataemis) ? mancdocDto.Dataemis : "01-01-1753");
                    mancdoc.Datavalid = Convert.ToDateTime(!string.IsNullOrEmpty(mancdocDto.Datavalid) ? mancdocDto.Datavalid : "01-01-1753");
                    mancdoc.Localemis = _provService.GetProvByChave(mancdocDto.Localemis).Descricao;
                    mancdoc.Classe = string.IsNullOrEmpty(mancdocDto.Classe) ? "" : mancdocDto.Classe;
                    mancdoc.TipoCartaConducao = mancdocDto.TipoCartaConducao;
                    mancdoc.Mancdocchave = string.IsNullOrEmpty(mancdocDto.Mancdocchave) ? Pbl.Stamp() : mancdocDto.Mancdocchave;
                    mdocList.Add(mancdoc);
                }

                return mdocList;
            }
            else
            {
                return mdocList;
            }
        }

        private List<Formac> GetFormacs(List<FormacDto> formacList)
        {
            var listFormac = new List<Formac>();
            if (formacList != null)
            {
                foreach (var formDto in formacList)
                {
                    var formac = new Formac();
                    formac.Codformac = formDto.Codformac;
                    formac.Formacchave = string.IsNullOrEmpty(formDto.Formacchave) ? Pbl.Stamp() : formDto.Formacchave;
                    formac.Curso = _cursoService.GetCursoByChave(formDto.Cursochave).Descricao;
                    formac.Datainic = Convert.ToDateTime(!string.IsNullOrEmpty(formDto.Datainic) ? formDto.Datainic : "01-01-1753");
                    formac.Datafim = Convert.ToDateTime(!string.IsNullOrEmpty(formDto.Datafim) ? formDto.Datafim : "01-01-1753");
                    formac.Nivel = _nivelService.GetNiveByChave(formDto.Nivelchave).Descricao;
                    formac.Instit = _unidadeService.GetUnidadeByChave(formDto.Unidchave).Descricao;
                    formac.Paisformac = _paisService.GetPaisByChave(formDto.Paiseschave).Descricao;
                    formac.Qcriou = formDto.Qcriou;
                    formac.Qcdatahora = formDto.Qcdatahora;
                    formac.Qalterou = formDto.Qalterou;
                    formac.Qadatahora = formDto.Qadatahora;
                    formac.Mancchave = formDto.Mancchave;
                    formac.Duracao = formDto.Duracao;
                    formac.Anofomacao = GetAnoFormacao(formDto.Anofomacaochave);
                    listFormac.Add(formac);
                }

                return listFormac;
            }
            else
            {
                return listFormac;
            }
        }

        

        private List<Manclingua> GetManclingua(List<ManclinguaDto> modeloManclingua)
        {
            var mancLinguaList = new List<Manclingua>();
            if (modeloManclingua != null)
            {
                foreach (var manclinguaDto in modeloManclingua)
                {
                    var manclingua = new Manclingua();
                    manclingua.Lingua = _sitService.GetSitByChave(manclinguaDto.Linguachave).Descricao;
                    manclingua.Fala = _sitService.GetSitByChave(manclinguaDto.Falachave).Descricao;
                    manclingua.Leitura = _sitService.GetSitByChave(manclinguaDto.Leiturachave).Descricao;
                    manclingua.Escrita = _sitService.GetSitByChave(manclinguaDto.Escritachave).Descricao;
                    manclingua.Comp = _sitService.GetSitByChave(manclinguaDto.Compchave).Descricao;
                    manclingua.Materna = manclinguaDto.Materna;
                    manclingua.Manclinguastamp = string.IsNullOrEmpty(manclinguaDto.Manclinguastamp) ? Pbl.Stamp() : manclinguaDto.Manclinguastamp;
                
                    manclingua.Mancchave = manclinguaDto.Mancchave;
                    mancLinguaList.Add(manclingua);
                }

                return mancLinguaList;
            }
            else
            {
                return mancLinguaList;
            }
        }
        private List<Mancfam> GetMancfams(List<MancfamDto> modeloMancfam)
        {
            var mancfamList = new List<Mancfam>();
            if (modeloMancfam != null)
            {
                foreach (var mancfamDto in modeloMancfam)
                {
                    var mancfam = new Mancfam();
                    mancfam.Nome = mancfamDto.Nome;
                    mancfam.Grau = _unidadeService.GetUnidadeByChave(mancfamDto.Grauchave).Descricao;
                    mancfam.Morada = mancfamDto.Morada;
                    mancfam.Prov = _provService.GetProvByChave(mancfamDto.Provfamchave).Descricao;
                    mancfam.Codprov = _provService.GetProvByChave(mancfamDto.Provfamchave).Codprov;
                    mancfam.Dist = _distritoService.GetDistByChave(mancfamDto.Distfamchave).Descricao;
                    mancfam.Coddist = _distritoService.GetDistByChave(mancfamDto.Distfamchave).Coddist;
                    mancfam.Pad = _padService.GetPadByChave(mancfamDto.Padfamchave).Pad;
                    mancfam.Codpad = _padService.GetPadByChave(mancfamDto.Padfamchave).Codpad;
                    mancfam.Ncasa = mancfamDto.Ncasa;
                    mancfam.Contacto = mancfamDto.Contacto;
                    mancfam.Mancchave = mancfamDto.Mancchave;
                    mancfam.Mancfamchave = string.IsNullOrEmpty(mancfamDto.Mancfamchave) ? Pbl.Stamp() : mancfamDto.Mancfamchave;
                    mancfam.Contact = mancfamDto.Contact;
                    mancfamList.Add(mancfam);
                }

                return mancfamList;
            }
            else
            {
                return mancfamList;
            }
        }

        

        private string GetAnoFormacao(string anofomacao)
        {
            var nivel = string.Empty;
            if (anofomacao.Trim() == "1".Trim())
            {
                nivel = "1º";
            }
            else if (anofomacao.Trim() == "2".Trim())
            {
                nivel = "2º";
            }
            else if (anofomacao.Trim() == "3".Trim())
            {
                nivel = "3º";
            }
            else if (anofomacao.Trim() == "4".Trim())
            {
                nivel = "4º";
            }
            else if (anofomacao.Trim() == "5".Trim())
            {
                nivel = "5º";
            }

            return nivel;

        }


        
    }
}
