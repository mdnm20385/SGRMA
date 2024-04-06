using System;
using System.Collections.Generic;
using System.Data;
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
    public class RecenService : IRecenService
    {
        private readonly IGenericRepository<Recen> _recenRepository;
        private readonly IGenericRepository<Contrato> _contratoRepository;
        private readonly IProvService _provService;
        private readonly IDistritoService _distritoService;
        private readonly IPostoAdministrativoService _postoAdministrativoService;
        private readonly ILocalidService _localidService;
        private readonly IDocService _docService;
        private readonly INivelService _nivelService;
        private readonly IAuxiliarService _auxiliarService;
        private readonly ISitService _sitService;
        private readonly IMapper _mapper;

        public RecenService(IGenericRepository<Recen> recenRepository, IMapper mapper, IGenericRepository<Contrato> contratoRepository, IProvService provService, IDistritoService distritoService, IPostoAdministrativoService postoAdministrativoService, ILocalidService localidService, IDocService docService, INivelService nivelService, IAuxiliarService auxiliarService, ISitService sitService)
        {
            _recenRepository = recenRepository;
            _mapper = mapper;
            _contratoRepository = contratoRepository;
            _provService = provService;
            _distritoService = distritoService;
            _postoAdministrativoService = postoAdministrativoService;
            _localidService = localidService;
            _docService = docService;
            _nivelService = nivelService;
            _auxiliarService = auxiliarService;
            _sitService = sitService;
        }
        public async Task<List<RecenDto>> Lista()
        {
            try
            {
                var listaRoles = await _recenRepository.Consultar();
                return _mapper.Map<List<RecenDto>>(listaRoles.ToList());
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<RecenDto>> Lista(string nome, int tipo)
        {
            try
            {
                var qry = string.Empty;
                if (!string.IsNullOrEmpty(nome))
                {
                    if (tipo == 1)
                    {
                        qry = @$"select * from Recen where lTrim(rTrim(nome)) like '%{nome.Trim()}%' and nome<>'' and  tipo=1 
                       order by qcdatahora";
                    }
                    else if (tipo == 0)
                    {
                        qry = @$"select * from Recen where lTrim(rTrim(nome)) like '%{nome.Trim()}%' and nome<>'' and tipo=0 
                       order by qcdatahora";
                    }
                }
                else if (string.IsNullOrEmpty(nome))
                {
                    if (tipo == 1)
                    {
                        qry = @$"select * from Recen where nome<>'' and  tipo=1 
                       order by qcdatahora";
                    }
                    else if (tipo == 0)
                    {
                        qry = @$"select * from Recen where nome<>'' and tipo=0 
                       order by qcdatahora";
                    }
                }

                //var recenList = await _recenRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationRecenDto(recenList);
                var recenDt = await _recenRepository.GetDataTable(qry);
                var result = await GetRecenDt(recenDt);
                return result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<RecenDto>> GetRecenDt(DataTable recenDt)
        {
            var recenList = new List<RecenDto>();
            foreach (var dr in recenDt.AsEnumerable())
            {
                var recen = GetRecenDtDr(dr);
                recenList.Add(recen);
            }
            return recenList;
        }

        private RecenDto GetRecenDtDr(DataRow dr)
        {
            var recen = new RecenDto();
            recen.No = !string.IsNullOrEmpty(dr["no"].ToString()) ? Convert.ToDecimal(dr["no"]) : 0;
            recen.Recenchave = dr["Recenchave"].ToString()!.Trim();
            recen.Nome = dr["nome"].ToString();
            recen.Morada = dr["morada"].ToString();
            recen.Codmprov = !string.IsNullOrEmpty(dr["codmprov"].ToString()) ? Convert.ToDecimal(dr["codmprov"]) : 0;
            recen.Morprov = dr["morprov"].ToString();
            recen.Codmdist = !string.IsNullOrEmpty(dr["codmdist"].ToString()) ? Convert.ToDecimal(dr["codmdist"]) : 0;
            recen.Mordist = dr["mordist"].ToString();
            recen.Codmpad = !string.IsNullOrEmpty(dr["codmpad"].ToString()) ? Convert.ToDecimal(dr["codmpad"]) : 0;
            recen.Morpad = dr["morpad"].ToString();
            recen.Morlocalidade = dr["morlocalidade"].ToString();
            recen.Codnprov = !string.IsNullOrEmpty(dr["codnprov"].ToString()) ? Convert.ToDecimal(dr["codnprov"]) : 0;
            recen.Nascprov = dr["nascprov"].ToString();
            recen.Telef = dr["telef"].ToString();
            recen.Nuit = dr["nuit"].ToString();
            recen.Documento = dr["documento"].ToString();
            recen.Numdoc = dr["numdoc"].ToString();
            recen.Nivel = dr["nivel"].ToString();
            recen.Codnivel = !string.IsNullOrEmpty(dr["codnivel"].ToString()) ? Convert.ToDecimal(dr["codnivel"]) : 0;
            recen.Sexo = dr["sexo"].ToString();
            recen.Datanasc = Convert.ToDateTime(dr["datanasc"]);
            recen.Datanascimento = Convert.ToDateTime(recen.Datanasc).ToString("dd/MM/yyyy");
            var anoNasc = recen.Datanasc.Year;
            var anoActual = DateTime.Now.Year;
            var idate = anoActual - anoNasc;
            recen.Idade = idate.ToString();
            recen.Cprm = dr["cprm"].ToString();
            recen.Patente = dr["patente"].ToString();
            recen.Funcao = dr["funcao"].ToString();
            recen.Tipo = Convert.ToBoolean(dr["tipo"]);
            recen.Militar = Convert.ToBoolean(dr["militar"]);
            recen.Qcriou = dr["qcriou"].ToString();
            recen.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
            recen.Qalterou = dr["qalterou"].ToString();
            recen.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
            recen.ActivarDesactivar = Convert.ToBoolean(dr["activarDesactivar"]);
            return recen;
        }

        public async Task<List<RecenDto>> GetRecenceador(string prov, DateTime dataInicio, DateTime dataFim)
        {
            try
            {

                var qry = string.Empty;

                var cond = string.Empty;
                cond = cond + $"lTrim(rTrim(cprm))='{prov.Trim()}'";
                var periodo = $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')";


                qry = $@"select * from Recen where {cond} {periodo} and tipo=1
                            order by nome";


                var recenList = await _recenRepository.GetDataTable(qry);
                var result = GetRecenceadorDt(recenList);
                return await result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<RecenDto>> GetRecenceadorDt(DataTable table)
        {
            var recenList = new List<RecenDto>();
            var count = table.Rows.Count;
            foreach (DataRow dr in table.Rows)
            {
                var recen = GetRecenceadorDtDr(dr);
                recenList.Add(recen);
            }

            return recenList;
        }

        private RecenDto GetRecenceadorDtDr(DataRow dr)
        {
            var recenDto = new RecenDto();

            recenDto.Recenchave = dr["Recenchave"].ToString();
            recenDto.No = !string.IsNullOrEmpty(dr["no"].ToString()) ? Convert.ToDecimal(dr["no"]) : 0;
            recenDto.Nome = dr["nome"].ToString();
            recenDto.Morada = dr["morada"].ToString();

            var provDto = _provService.GetProvDesc(dr["morprov"].ToString());
            if (provDto != null)
            {
                recenDto.Codmprov = provDto.Codprov;
                recenDto.Provchave = provDto.Provchave;
                recenDto.Morprov = provDto.Descricao;
            }
            else
            {
                recenDto.Provchave = "";
                recenDto.Morprov = "";
                recenDto.Codmprov = 0;
            }

            var distritoDto = _distritoService.GetDistDesc(dr["mordist"].ToString());

            if (distritoDto != null)
            {
                recenDto.Codmdist = distritoDto.Coddist;
                recenDto.Distchave = distritoDto.Distchave;
                recenDto.Mordist = distritoDto.Descricao;
            }
            else
            {
                recenDto.Codmdist = 0;
                recenDto.Distchave = "";
                recenDto.Mordist = "";
            }

            var padDto = _postoAdministrativoService.GetPadDesc(dr["morpad"].ToString());
            if (padDto != null)
            {
                recenDto.Codmpad = padDto.Codpad;
                recenDto.Padchave = padDto.Padchave;
                recenDto.Morpad = padDto.Pad;
            }


            var localidDto = _localidService.GetLocalidDesc(dr["morlocalidade"].ToString());
            if (localidDto != null)
            {
                recenDto.Localidchave = localidDto.Localidchave;
                recenDto.Morlocalidade = localidDto.Descricao;
            }
            else
            {
                recenDto.Localidchave = "";
                recenDto.Morlocalidade = "";
            }



            var nascprov = _provService.GetProvDesc(dr["nascprov"].ToString());
            if (nascprov != null)
            {
                recenDto.Codnprov = nascprov.Codprov;
                recenDto.Nascprov = nascprov.Descricao;
                recenDto.Nascprovchave = nascprov.Provchave;
            }
            else
            {
                recenDto.Codnprov = 0;
                recenDto.Morlocalidade = "";
                recenDto.Nascprovchave = "";
            }

            recenDto.Telef = dr["telef"].ToString();
            recenDto.Nuit = dr["nuit"].ToString();

            if (!string.IsNullOrEmpty(dr["documento"].ToString()))
            {
                var docDto = _docService.GetDoc(dr["documento"].ToString());
                if (docDto != null)
                {
                    recenDto.Documento = docDto.Descricao.Trim();
                    recenDto.Docchave = docDto.Docchave.Trim();
                    recenDto.Numdoc = dr["numdoc"].ToString();
                }
                else
                {
                    recenDto.Documento = "";
                    recenDto.Docchave = "";
                }
            }




            var niveldto = _nivelService.GetNivel(dr["nivel"].ToString());
            if (niveldto != null)
            {
                recenDto.Codnivel = niveldto.Codnivel;
                recenDto.Nivelchave = niveldto.Nivelchave;
                recenDto.Nivel = niveldto.Descricao;
            }
            else
            {
                recenDto.Codnivel = 0;
                recenDto.Nivelchave = "";
                recenDto.Nivel = "";
            }





            recenDto.Sexo = dr["sexo"].ToString();
            recenDto.Datanasc = Convert.ToDateTime(dr["datanasc"]);
            recenDto.Datanascimento = Convert.ToDateTime(dr["datanasc"]).ToString("dd/MM/yyyy");
            var anoNasc = recenDto.Datanasc.Year;
            var anoActual = DateTime.Now.Year;
            var idate = anoActual - anoNasc;
            recenDto.Idade = idate.ToString();


            var cprm = _provService.GetProvDesc(dr["cprm"].ToString());
            if (cprm != null)
            {
                recenDto.ProvchaveCprm = cprm.Provchave;
                recenDto.Cprm = cprm.Descricao;
            }

            var patente = _auxiliarService.GetAuxiliarDesc(dr["patente"].ToString());
            if (patente != null)
            {
                recenDto.Patentechave = patente.Auxiliarchave;
                recenDto.Patente = patente.Descricao;
            }

            if (!string.IsNullOrEmpty(dr["funcao"].ToString()))
            {
                var funcao = _sitService.GetSitDesc(dr["funcao"].ToString());
                if (funcao != null)
                {
                    recenDto.Funcaochave = funcao.Sitchave;
                    recenDto.Funcao = funcao.Descricao;
                }
            }

            recenDto.Tipo = Convert.ToBoolean(dr["tipo"].ToString());
            recenDto.Militar = Convert.ToBoolean(dr["militar"].ToString());
            recenDto.Qcriou = dr["qcriou"].ToString();
            recenDto.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"].ToString());
            recenDto.Qalterou = dr["qalterou"].ToString();
            recenDto.Qadatahora = Convert.ToDateTime(dr["qadatahora"].ToString());
            recenDto.ActivarDesactivar = Convert.ToBoolean(dr["activarDesactivar"]);
            recenDto.Contrato = GetContrato(dr["recenchave"].ToString()).Result;
            return recenDto;
        }


        private async Task<PaginationResponse<List<RecenDto>>> ConvertToPaginationRecenDto(DAL.Repository.PaginationResponse<List<Recen>> recen)
        {
            var data = GetConvertToRecenDto(recen.Data);

            var result = new PaginationResponse<List<RecenDto>>(recen.TotalCount, data, recen.CurrentPageNumber, recen.PageSize);

            return result;
        }

        private List<RecenDto> GetConvertToRecenDto(List<Recen> recenData)
        {
            var listRecens = new List<RecenDto>();
            foreach (var listRecen in recenData)
            {
                var recenDto = GetRecen(listRecen);
                listRecens.Add(recenDto);
            }
            return listRecens;
        }

        private RecenDto GetRecen(Recen recen)
        {
            var recenDto = new RecenDto();
            recenDto.Recenchave = recen.Recenchave;
            recenDto.No = recen.No;
            recenDto.Nome = recen.Nome;
            recenDto.Morada = recen.Morada;

            var provDto = _provService.GetProvDesc(recen.Morprov);
            if (provDto != null)
            {
                recenDto.Codmprov = provDto.Codprov;
                recenDto.Provchave = provDto.Provchave;
                recenDto.Morprov = provDto.Descricao;
            }
            else
            {
                recenDto.Provchave = "";
                recenDto.Morprov = "";
                recenDto.Codmprov = 0;
            }

            var distritoDto = _distritoService.GetDistDesc(recen.Mordist);

            if (distritoDto != null)
            {
                recenDto.Codmdist = distritoDto.Coddist;
                recenDto.Distchave = distritoDto.Distchave;
                recenDto.Mordist = distritoDto.Descricao;
            }
            else
            {
                recenDto.Codmdist = 0;
                recenDto.Distchave = "";
                recenDto.Mordist = "";
            }

            var padDto = _postoAdministrativoService.GetPadDesc(recen.Morpad);
            if (padDto != null)
            {
                recenDto.Codmpad = padDto.Codpad;
                recenDto.Padchave = padDto.Padchave;
                recenDto.Morpad = padDto.Pad;
            }


            var localidDto = _localidService.GetLocalidDesc(recen.Morlocalidade);
            if (localidDto != null)
            {
                recenDto.Localidchave = localidDto.Localidchave;
                recenDto.Morlocalidade = localidDto.Descricao;
            }
            else
            {
                recenDto.Localidchave = "";
                recenDto.Morlocalidade = "";
            }



            var nascprov = _provService.GetProvDesc(recen.Nascprov);
            if (nascprov != null)
            {
                recenDto.Codnprov = nascprov.Codprov;
                recenDto.Nascprov = nascprov.Descricao;
                recenDto.Nascprovchave = nascprov.Provchave;
            }
            else
            {
                recenDto.Codnprov = 0;
                recenDto.Morlocalidade = "";
                recenDto.Nascprovchave = "";
            }

            recenDto.Telef = recen.Telef;
            recenDto.Nuit = recen.Nuit;

            if (!string.IsNullOrEmpty(recen.Documento))
            {
                var docDto = _docService.GetDoc(recen.Documento);
                if (docDto != null)
                {
                    recenDto.Documento = docDto.Descricao.Trim();
                    recenDto.Docchave = docDto.Docchave.Trim();
                    recenDto.Numdoc = recen.Numdoc;
                }
                else
                {
                    recenDto.Documento = "";
                    recenDto.Docchave = "";
                }
            }




            var niveldto = _nivelService.GetNivel(recen.Nivel);
            if (niveldto != null)
            {
                recenDto.Codnivel = niveldto.Codnivel;
                recenDto.Nivelchave = niveldto.Nivelchave;
                recenDto.Nivel = niveldto.Descricao;
            }
            else
            {
                recenDto.Codnivel = 0;
                recenDto.Nivelchave = "";
                recenDto.Nivel = "";
            }





            recenDto.Sexo = recen.Sexo;
            recenDto.Datanasc = recen.Datanasc;
            recenDto.Datanascimento = Convert.ToDateTime(recen.Datanasc).ToString("dd/MM/yyyy");
            var anoNasc = recen.Datanasc.Year;
            var anoActual = DateTime.Now.Year;
            var idate = anoActual - anoNasc;
            recenDto.Idade = idate.ToString();


            var cprm = _provService.GetProvDesc(recen.Cprm);
            if (cprm != null)
            {
                recenDto.ProvchaveCprm = cprm.Provchave;
                recenDto.Cprm = cprm.Descricao;
            }

            var patente = _auxiliarService.GetAuxiliarDesc(recen.Patente);
            if (patente != null)
            {
                recenDto.Patentechave = patente.Auxiliarchave;
                recenDto.Patente = patente.Descricao;
            }

            if (!string.IsNullOrEmpty(recen.Funcao))
            {
                var funcao = _sitService.GetSitDesc(recen.Funcao);
                if (funcao != null)
                {
                    recenDto.Funcaochave = funcao.Sitchave;
                    recenDto.Funcao = funcao.Descricao;
                }
            }

            recenDto.Tipo = recen.Tipo;
            recenDto.Militar = recen.Militar;
            recenDto.Qcriou = recen.Qcriou;
            recenDto.Qcdatahora = recen.Qcdatahora;
            recenDto.Qalterou = recen.Qalterou;
            recenDto.Qadatahora = recen.Qadatahora;
            recenDto.ActivarDesactivar = recen.ActivarDesactivar;
            recenDto.Contrato = GetContrato(recen.Recenchave).Result;
            return recenDto;
        }

        private async Task<List<ContratoDto>> GetContrato(string recenchave)
        {
            var qry = $"select * from contrato where lTrim(rTrim(Recenchave))='{recenchave.Trim()}'";
            var contratoDt = await _recenRepository.GetDataTable(qry);
            List<ContratoDto> contratoDtoList = new List<ContratoDto>();
            foreach (DataRow item in contratoDt.Rows)
            {
                var contrato = new ContratoDto();
                contrato.Contractochave = item["contractochave"].ToString();
                contrato.Nomecontrato = item["nomecontrato"].ToString();
                contrato.LocalRealizacao = item["localRealizacao"].ToString();
                contrato.DataAssinatura = Convert.ToDateTime(item["dataAssinatura"]);
                contrato.Recenchave = item["Recenchave"].ToString();

                contratoDtoList.Add(contrato);

            }

            return contratoDtoList;
        }

        public async Task<RecenDto> Criar(RecenDto modelo)
        {
            Recen recenModelo = new Recen();

            using (var dbtransaction = _recenRepository.ReturnDataBaseContext().BeginTransaction())
            {
                try
                {
                    modelo.Recenchave = Pbl.Stamp().Trim();
                    modelo.Qalterou = "";
                    var provDto = _provService.GetProvDesc(modelo.Morprov);
                    if (provDto != null)
                    {
                        modelo.Codmprov = provDto.Codprov;
                        modelo.Provchave = provDto.Provchave;
                        modelo.Morprov = provDto.Descricao;
                    }
                    var distritoDto = _distritoService.GetDistDesc(modelo.Mordist);
                    if (distritoDto != null)
                    {
                        modelo.Codmdist = distritoDto.Coddist;
                        modelo.Distchave = distritoDto.Distchave;
                        modelo.Mordist = distritoDto.Descricao;
                    }
                    var padDto = _postoAdministrativoService.GetPadDesc(modelo.Morpad);
                    if (padDto != null)
                    {
                        modelo.Codmpad = padDto.Codpad;
                        modelo.Padchave = padDto.Padchave;
                        modelo.Morpad = padDto.Pad;
                    }

                    var localidDto = _localidService.GetLocalidDesc(modelo.Morlocalidade);
                    if (localidDto != null)
                    {
                        modelo.Localidchave = localidDto.Localidchave;
                        modelo.Morlocalidade = localidDto.Descricao;
                    }

                    var nascprov = _provService.GetProvDesc(modelo.Nascprov);
                    if (nascprov != null)
                    {
                        modelo.Codnprov = nascprov.Codprov;
                        modelo.Nascprov = nascprov.Descricao;
                    }

                    var recen = _mapper.Map<Recen>(modelo);
                    var entity = GetObjectInstance.TrimEntity(recen);

                    var recenCriado = await _recenRepository.Criar(entity);
                    if (string.IsNullOrEmpty(recenCriado.Recenchave))
                    {
                        throw modelo.Tipo switch
                        {
                            true => new TaskCanceledException("Não foi possivel criar recenseador"),
                            false => new TaskCanceledException("Não foi possivel criar técnico do CPRM")
                        };
                    }

                    var query = await _recenRepository.Consultar(u => u.Recenchave == recenCriado.Recenchave);


                    if (modelo.Contrato != null && !string.IsNullOrEmpty(recenCriado.Recenchave) && modelo.Contrato.Count > 0)
                    {
                        var modeloContrato = _mapper.Map<List<Contrato>>(modelo.Contrato);
                        foreach (var contrato in modeloContrato)
                        {
                            contrato.Contractochave = Pbl.Stamp().Trim();
                            contrato.Recenchave = recenCriado.Recenchave;
                            var contratoCriado = await _contratoRepository.Criar(contrato);

                            if (string.IsNullOrEmpty(contratoCriado.Contractochave))
                            {
                                dbtransaction.Rollback();
                            }
                        }

                    }


                    recenModelo = query.First();
                    dbtransaction.Commit();

                }
                catch (Exception ex)
                {
                    dbtransaction.Rollback();
                    throw new TaskCanceledException("Erro: " + ex.Message);
                }
            }
            return _mapper.Map<RecenDto>(recenModelo);
        }

        public async Task<bool> Editar(RecenDto modelo)
        {
            var provDto = _provService.GetProvDesc(modelo.Morprov);
            if (provDto != null)
            {
                modelo.Codmprov = provDto.Codprov;
                modelo.Provchave = provDto.Provchave;
                modelo.Morprov = provDto.Descricao;
            }
            else
            {
                modelo.Codmprov = 0;
                modelo.Provchave = "";
                modelo.Morprov = "";
            }
            var distritoDto = _distritoService.GetDistDesc(modelo.Mordist);
            if (distritoDto != null)
            {
                modelo.Codmdist = distritoDto.Coddist;
                modelo.Distchave = distritoDto.Distchave;
                modelo.Mordist = distritoDto.Descricao;
            }
            else
            {
                modelo.Codmdist = 0;
                modelo.Distchave = "";
                modelo.Mordist = "";
            }
            var padDto = _postoAdministrativoService.GetPadDesc(modelo.Morpad);
            if (padDto != null)
            {
                modelo.Codmpad = padDto.Codpad;
                modelo.Padchave = padDto.Padchave;
                modelo.Morpad = padDto.Pad;
            }
            else
            {
                modelo.Codmpad = 0;
                modelo.Padchave = "";
                modelo.Morpad = "";
            }

            var localidDto = _localidService.GetLocalidDesc(modelo.Morlocalidade);
            if (localidDto != null)
            {
                modelo.Localidchave = localidDto.Localidchave;
                modelo.Morlocalidade = localidDto.Descricao;
            }
            else
            {
                modelo.Localidchave = "";
                modelo.Morlocalidade = "";
            }

            var nascprov = _provService.GetProvDesc(modelo.Nascprov);
            if (nascprov != null)
            {
                modelo.Codnprov = nascprov.Codprov;
                modelo.Nascprov = nascprov.Descricao;
            }
            else
            {
                modelo.Codnprov = 0;
                modelo.Nascprov = "";
            }


            using (var dbtransaction = _recenRepository.ReturnDataBaseContext().BeginTransaction())
            {
                try
                {
                    var recenModelo = _mapper.Map<Recen>(modelo);
                    var recenEncontrado = await _recenRepository.Obter(u => u.Recenchave == modelo.Recenchave);
                    //var recenEncontrado = await GetRecen(modelo.Recenchave);

                    if (modelo.Tipo)
                    {
                        if (recenEncontrado == null)
                        {
                            throw new TaskCanceledException("Recenseador não existe");
                        }
                    }
                    else
                    {
                        if (recenEncontrado == null)
                        {
                            throw new TaskCanceledException("Técnico do CPRM não existe");
                        }
                    }


                    #region Passarem de Parametro
                    recenEncontrado.No = recenModelo.No;
                    recenEncontrado.Nome = recenModelo.Nome;
                    recenEncontrado.Morada = recenModelo.Morada;
                    recenEncontrado.Codmprov = recenModelo.Codmprov;
                    recenEncontrado.Morprov = recenModelo.Morprov;
                    recenEncontrado.Codmdist = recenModelo.Codmdist;
                    recenEncontrado.Mordist = recenModelo.Mordist;
                    recenEncontrado.Codmpad = recenModelo.Codmpad;
                    recenEncontrado.Morpad = recenModelo.Morpad;
                    //if (!string.IsNullOrEmpty(recenModelo.Morlocalidade))
                    //{
                    //    recenEncontrado.Morlocalidade = recenModelo.Morlocalidade;
                    //}
                    //else
                    //{
                    //    recenEncontrado.Morlocalidade = "";
                    //}
                    recenEncontrado.Morlocalidade = recenModelo.Morlocalidade;
                    recenEncontrado.Codnprov = recenModelo.Codnprov;
                    recenEncontrado.Nascprov = recenModelo.Nascprov;
                    recenEncontrado.Telef = recenModelo.Telef;
                    recenEncontrado.Nuit = recenModelo.Nuit;
                    recenEncontrado.Documento = recenModelo.Documento;
                    recenEncontrado.Numdoc = recenModelo.Numdoc;
                    recenEncontrado.Nivel = recenModelo.Nivel;
                    recenEncontrado.Codnivel = recenModelo.Codnivel;
                    recenEncontrado.Sexo = recenModelo.Sexo;
                    recenEncontrado.Datanasc = recenModelo.Datanasc;
                    recenEncontrado.Cprm = recenModelo.Cprm;
                    recenEncontrado.Patente = recenModelo.Patente;
                    recenEncontrado.Funcao = recenModelo.Funcao;
                    recenEncontrado.Tipo = recenModelo.Tipo;
                    recenEncontrado.Militar = recenModelo.Militar;
                    recenEncontrado.Qalterou = recenModelo.Qalterou;
                    recenEncontrado.Qadatahora = recenModelo.Qadatahora;
                    recenEncontrado.ActivarDesactivar = recenModelo.ActivarDesactivar;
                    #endregion

                    var entity = GetObjectInstance.TrimEntity(recenEncontrado);

                    bool resposta = await _recenRepository.Editar(entity);
                    if (!resposta)
                    {
                        throw new TaskCanceledException("Não foi possivel actualizar recen");
                    }
                    else
                    {
                        #region Contrato

                        if (modelo.Contrato != null && modelo.Contrato.Count > 0)
                        {
                            var contratoModelo = _mapper.Map<List<Contrato>>(modelo.Contrato);
                            foreach (var contrato in contratoModelo)
                            {
                                if (!string.IsNullOrEmpty(contrato.Contractochave))
                                {
                                    var contratoEncontrado = await _contratoRepository.Obter(u => u.Contractochave == contrato.Contractochave);
                                    contratoEncontrado.Nomecontrato = contrato.Nomecontrato;
                                    contratoEncontrado.LocalRealizacao = contrato.LocalRealizacao;
                                    contratoEncontrado.DataAssinatura = contrato.DataAssinatura;
                                    contratoEncontrado.Contractochave = contrato.Contractochave;
                                    contratoEncontrado.Recenchave = modelo.Recenchave;
                                    bool respostaContrato = await _contratoRepository.Editar(contratoEncontrado);
                                    if (respostaContrato)
                                    {

                                    }
                                    else
                                    {

                                    }
                                }
                                else
                                {
                                    contrato.Contractochave = Pbl.Stamp().Trim();
                                    contrato.Recenchave = modelo.Recenchave;
                                    var contratoCriado = await _contratoRepository.Criar(contrato);

                                    if (contratoCriado != null)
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

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var recenEncontrado = await _recenRepository.Obter(u =>
                    u.Recenchave == id);
                if (recenEncontrado == null)
                {
                    throw new TaskCanceledException("Recen nao existe");
                }

                bool resposta = await _recenRepository.Eliminar(recenEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar recen");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo(int tipo)
        {
            var condicao = string.Empty;
            if (tipo == 0)
            {
                condicao = $"tipo={tipo}";
            }
            else if (tipo == 1)
            {
                condicao = $"tipo={tipo}";
            }
            int codRece = await _recenRepository.Maxiomo("Recen", "no", condicao);
            return codRece;
        }

        public async Task<List<RecenDto>> GetRecenceadorActivo(string cprm, string recenNome, int opcao)
        {
            try
            {
                var recenList = new List<RecenDto>();
                var qry = string.Empty;
                var ano = DateTime.Now;


                if (!string.IsNullOrEmpty(cprm))
                {
                    if (cprm.Contains("Zamb"))
                    {
                        cprm = @"Zambezia";
                    }

                    if (opcao == 1)
                    {
                        //Inserir Mancebo
                        qry = $"select * from Recen where lTrim(rTrim(cprm)) ='{cprm.Trim()}' and year(qcdatahora) = {ano.Year.ToString().Trim()} and activarDesactivar=1 and tipo=1";

                    }
                    else if (opcao == 2)
                    {
                        //Actualizar Mancebo

                        if (!string.IsNullOrEmpty(recenNome))
                        {
                            qry = $"select * from Recen where lTrim(rTrim(cprm)) ='{cprm.Trim()}' and tipo=1";
                        }
                        else
                        {
                            qry = $"select * from Recen where lTrim(rTrim(cprm)) ='{cprm.Trim()}' and year(qcdatahora) = {ano.Year.ToString().Trim()} and activarDesactivar=1 and tipo=1";
                        }

                    }





                    var dt = await _recenRepository.GetDataTable(qry);


                    foreach (DataRow dr in dt.Rows)
                    {
                        var recenDto = new RecenDto();
                        recenDto.Recenchave = dr["recenchave"].ToString();
                        recenDto.Nome = dr["nome"].ToString();
                        recenList.Add(recenDto);
                    }

                    return recenList;
                }
                else
                {
                    return recenList;
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

        }


        public async Task<string> GetRecenseadorByNome(string nome)
        {
            try
            {
                if (!string.IsNullOrEmpty(nome))
                {
                    var qry = $"select * from recen where lTrim(rTrim(nome)) ='{nome.Trim()}' and tipo=1";
                    var dt = await _recenRepository.GetDataTable(qry);
                    if (dt.Rows.Count > 0)
                    {
                        var result = dt.Rows[0]["Recenchave"].ToString()!.Trim();
                        return result;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return "";
                }

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

        }



        public async Task<List<RecenDto>> GetNomeContralador(string prov, string cond)
        {
            try
            {
                var recenList = new List<RecenDto>();
                if (!string.IsNullOrEmpty(prov))
                {
                    var qry = $"select * from recen where lTrim(rTrim(cprm)) ='{prov.Trim()}' and tipo=0 " + cond;
                    var recenDt = await _recenRepository.GetDataTable(qry);
                    foreach (DataRow dr in recenDt.Rows)
                    {
                        var recen = new RecenDto();
                        recen.Recenchave = dr["recenchave"].ToString()!.Trim();
                        recen.No = Convert.ToDecimal(dr["no"]);
                        recen.Nome = dr["nome"].ToString();
                        recen.Morada = dr["morada"].ToString();
                        recen.Codmprov = Convert.ToDecimal(dr["codmprov"]);
                        recen.Morprov = dr["morprov"].ToString();
                        recen.Codmdist = Convert.ToDecimal(dr["codmdist"]);
                        recen.Mordist = dr["mordist"].ToString();
                        recen.Codmpad = Convert.ToDecimal(dr["codmpad"]);
                        recen.Morpad = dr["morpad"].ToString();
                        recen.Morlocalidade = dr["morlocalidade"].ToString();
                        recen.Codnprov = Convert.ToDecimal(dr["codnprov"]);
                        recen.Nascprov = dr["nascprov"].ToString();
                        recen.Telef = dr["telef"].ToString();
                        recen.Nuit = dr["nuit"].ToString();
                        recen.Documento = dr["documento"].ToString();
                        recen.Numdoc = dr["numdoc"].ToString();
                        recen.Nivel = dr["nivel"].ToString();
                        recen.Codnivel = Convert.ToDecimal(dr["codnivel"]);
                        recen.Sexo = dr["sexo"].ToString();
                        recen.Datanasc = Convert.ToDateTime(dr["datanasc"]);
                        recen.Cprm = dr["cprm"].ToString();
                        recen.Patente = dr["patente"].ToString();
                        recen.Funcao = dr["funcao"].ToString();
                        recen.Tipo = Convert.ToBoolean(dr["tipo"]);
                        recen.Militar = Convert.ToBoolean(dr["militar"]);
                        recen.Qcriou = dr["qcriou"].ToString();
                        recen.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
                        recen.Qalterou = dr["qalterou"].ToString();
                        recen.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
                        recen.ActivarDesactivar = Convert.ToBoolean(dr["activarDesactivar"]);
                        recenList.Add(recen);
                    }

                    return recenList;
                }
                else
                {
                    return recenList;
                }

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<string> GetCprmByNome(string nome)
        {
            if (!string.IsNullOrEmpty(nome))
            {
                var qry = $"select cprm from recen where lTrim(rTrim(nome)) ='{nome.Trim()}'";
                var recenDt = await _recenRepository.GetDataTable(qry);
                return recenDt.Rows.Count > 0 ? recenDt.Rows[0][0].ToString() : "";
            }
            else
            {
                return "";
            }
        }

        public async Task<List<RecenDto>> PresidenteJuntaByprov(string provchave)
        {
            List<RecenDto> rec = new List<RecenDto>();
            if (!string.IsNullOrEmpty(provchave))
            {
                var prov = _provService.GetProvByChave(provchave).Descricao;
                if (!string.IsNullOrEmpty(prov))
                {
                    rec = await GetNomeContralador(prov, "");
                    return rec;
                }
                else
                {
                    return rec;
                }
            }
            else
            {
                return rec;
            }
        }

        public async Task<string> GetRecenByChave(string recenchave)
        {
            if (!string.IsNullOrEmpty(recenchave))
            {
                var qry = $"select nome from recen where lTrim(rTrim(recenchave)) ='{recenchave.Trim()}'";
                var recenDt = await _recenRepository.GetDataTable(qry);
                return recenDt.Rows.Count > 0 ? recenDt.Rows[0][0].ToString() : "";
            }
            else
            {
                return "";
            }
        }
    }
}
