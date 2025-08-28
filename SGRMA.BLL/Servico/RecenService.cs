using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository;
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

        public async Task<List<RecenDto>> Lista(string nome, string cprm,string rol, int tipo)
        {
            try
            {
                var qry = string.Empty;
                var cond= string.Empty;
                if (!string.IsNullOrEmpty(rol) && rol.Trim() == "Utilizador Normal".Trim() || rol.Trim() == "Chefe da Repartição".Trim())
                {
                    cond += $"and lTrim(rTrim(cprm))='{cprm.Trim()}'";
                }

                var dia = DateTime.Now;
                var data = $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) = convert(datetime,'{dia:yyyy/MM/dd}')";


                if (!string.IsNullOrEmpty(nome))
                {
                    if (tipo == 1)
                    {
                        qry = @$"select * from Recen where lTrim(rTrim(nome)) like '%{nome.Trim()}%' and nome<>'' and no=(select max(no) from Recen where nome like '%{nome.Trim()}%') {cond} and tipo=1 
                       order by qcdatahora";
                    }
                    else if (tipo == 0)
                    {
                        qry = @$"select * from Recen where lTrim(rTrim(nome)) like '%{nome.Trim()}%' and nome<>'' {cond} and tipo=0 
                       order by qcdatahora";
                    }
                }
                else if (string.IsNullOrEmpty(nome))
                {
                    if (tipo == 1)
                    {
                        qry = @$"select * from Recen where nome<>'' {cond} {data}  and  tipo=1 order by qcdatahora";
                    }
                    else if (tipo == 0)
                    {
                        qry = @$"select * from Recen where nome<>'' {cond} {data} and tipo=0  order by qcdatahora";
                    }
                }
                
                var recenDt = await _recenRepository.GetObjectList(qry);
                return !string.IsNullOrEmpty(nome) ? await GetRecenDtoObjects(recenDt) : await GetRecenObject(recenDt);
                
            }
            catch
            {
                throw;
            }
        }

        

        

        private async Task<List<RecenDto>> GetRecenObject(List<Recen> recen)
        {
            var result= new List<RecenDto>();
            foreach (var recenDt in recen.AsEnumerable())
            {
                var recenDto =await GetRecen(recenDt);
                result.Add(recenDto);
            }
            return result;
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


                var recen = await _recenRepository.GetObjectList(qry);
                var result =await  GetRecenDtoObjects(recen);
                return result;
            }
            catch
            {
                throw;
            }
        }
        

        private async Task<List<RecenDto>> GetRecenDtoObjects(List<Recen> recenData)
        {
            var listRecens = new List<RecenDto>();
            foreach (var listRecen in recenData)
            {
                var recenDto =await GetRecen(listRecen);
                listRecens.Add(recenDto);
            }
            return listRecens;
        }

        private async Task<RecenDto> GetRecen(Recen recen)
        {
            var recenDto = new RecenDto();
            recenDto.Recenchave = recen.Recenchave;
            recenDto.No = recen.No;
            recenDto.Nome = recen.Nome;
            recenDto.Morada = recen.Morada;
            var provDto = await _provService.GetProvDesc(recen.Morprov);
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

            var padDto =await _postoAdministrativoService.GetPadDesc(recen.Morpad);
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



            var nascprov =await _provService.GetProvDesc(recen.Nascprov);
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
            
            
            var cprm =await _provService.GetProvDesc(recen.Cprm);
            if (cprm != null)
            {
                recenDto.ProvchaveCprm = cprm.Provchave;
                recenDto.Cprm = cprm.Descricao;
            }

            var patente = _auxiliarService.GetAuxiliarByDesc(recen.Patente).Result;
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
            var contratoDt = await _contratoRepository.GetObjectList(qry);
            var contratoDtoList = _mapper.Map<List<Contrato>, List<ContratoDto>>(contratoDt);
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
                    var provDto = await _provService.GetProvDesc(modelo.Morprov);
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
                    var padDto = await _postoAdministrativoService.GetPadDesc(modelo.Morpad);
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

                    var nascprov =await _provService.GetProvDesc(modelo.Nascprov);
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
            var provDto =await _provService.GetProvDesc(modelo.Morprov);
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
            var padDto =await _postoAdministrativoService.GetPadDesc(modelo.Morpad);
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

            var nascprov =await _provService.GetProvDesc(modelo.Nascprov);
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
                    if (!recenEncontrado.Tipo)
                    {
                        recenEncontrado.Qcdatahora = recenModelo.Qcdatahora;
                    }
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
                var ano = DateTime.Now;


                if (!string.IsNullOrEmpty(cprm))
                {
                    if (cprm.Contains("Zamb"))
                    {
                        cprm = @"Zambezia";
                    }

                    if (opcao == 1)
                    {
                        recenList = await GetRecenceador(cprm, "", ano.Year, 1);
                    }
                    else if (opcao == 2)
                    {
                        recenList = !string.IsNullOrEmpty(recenNome)
                            ? await GetRecenceador(cprm, recenNome, 0, 2)
                            : await GetRecenceador(cprm, "", ano.Year, 2);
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

        private async Task<List<RecenDto>> GetRecenceadorPorNome(string nome)
        {
            var recenQuery = await _recenRepository.Consultar();

            var listaRecen=new List<RecenDto>();
            var listaRes = await recenQuery.Where(x => x.Nome.Equals(nome.Trim())).ToListAsync();

            if (listaRes.Count>0)
            {
                var ultimoItem =  listaRes.OrderByDescending(x => x.Qcdatahora).FirstOrDefault();
                listaRecen = await GetRecenContrato(ultimoItem);
            }


            return listaRecen;

        }

        private async Task<List<RecenDto>> GetRecenContrato(Recen listaRes)
        {
            var recenDtoList = new List<RecenDto>();
            var recenList = _mapper.Map<Recen, RecenDto>(listaRes);
            recenDtoList.Add(recenList);
            var recenContrato = await (await _contratoRepository.Consultar(d => d.Recenchave.Equals(listaRes.Recenchave))).ToListAsync();
            if (recenContrato.Count>0)
            {
                var recenDict = recenContrato.GroupBy(d => d.Recenchave).ToDictionary(g => g.Key, g => g.ToList());

                foreach (var recenDto in recenDtoList)
                {
                    if (recenDto != null)
                    {
                        recenDto.Contrato = _mapper.Map<List<Contrato>, List<ContratoDto>>(recenDict.GetValueOrDefault(recenDto.Recenchave) ?? new List<Contrato>());
                    }
                }
                
            }


            return recenDtoList;
        }


        private async Task<List<RecenDto>> GetRecenceador(string cprmFilter, string nome, int anoFilter, int valor)
        {
            var listaRecen = new List<RecenDto>();

            switch (valor)
            {
                case 1:
                {
                    listaRecen= await ConsultarRecenContrato(cprmFilter, anoFilter);
                    break;
                }
                case 2:
                {
                    listaRecen= !string.IsNullOrEmpty(nome) ? await GetRecenceadorPorNome(nome) : await ConsultarRecenContrato(cprmFilter, anoFilter);

                    break;
                }
                default:
                {
                    break;
                }
            }


            
            return listaRecen;
        }


        public async Task<List<RecenDto>> ConsultarRecenContrato(string cprm,int ano)
        {
            try
            {
                var recenQuery = await _recenRepository.Consultar();
                var contratoQuery = await _contratoRepository.Consultar();
                var listaRecen = new List<RecenDto>();

               var litaRetorno = recenQuery
                   .Join(contratoQuery, r => r.Recenchave, c => c.Recenchave, (r, c) => new { r, c })
                   .Where(x => x.r.Cprm.Trim() == cprm && x.r.ActivarDesactivar && x.r.Tipo)
                   .Select(x => new RecenDto
                   {
                       Recenchave = x.r.Recenchave,
                       Nome = x.r.Nome,
                       Cprm = x.r.Cprm,
                       Qcdatahora = x.r.Qcdatahora,
                       DataAssinatura = x.c.DataAssinatura
                   });
                var lista =  litaRetorno.Where(x => x.Qcdatahora.Year == ano || x.DataAssinatura.Year == ano); 
                var count5 = lista.Count();

                if (lista.Any())
                {
                    listaRecen = await lista.ToListAsync();
                }
                
                return listaRecen;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao consultar dados.", ex);
            }
        }


        public async Task<List<RecenDto>> GetRecenceadorAct(string cprm, string nome)
        {
            var ano = DateTime.Now.Year;
            var boleano = true;

            Expression<Func<Recen, bool>> filtro = recen =>
                recen.Cprm.Trim().ToLower() == cprm.Trim().ToLower() &&
                recen.Qcdatahora.Year == ano && 
                recen.ActivarDesactivar == boleano && 
                recen.Tipo == boleano &&
                recen.Contratos.Any(c => c.DataAssinatura.Year == ano);

            var query = await _recenRepository.Consultar(filtro);
            //var recenList = await query
            //    .Select(recen => new RecenDto
            //    {
            //        Recenchave = recen.Recenchave,
            //        Nome = recen.Nome,
            //        Cprm = recen.Cprm
            //    })
            //    .Distinct()
            //    .ToListAsync();

            var listRecen = await query.Distinct().ToListAsync();
            var recenList = _mapper.Map<List<Recen>, List<RecenDto>>(listRecen);

            return recenList;
        }




        public async Task<string> GetRecenseadorByNome(string nome,string tipo)
        {
            try
            {
                if (!string.IsNullOrEmpty(nome) && !string.IsNullOrEmpty(tipo))
                {
                    var nomequotes =await _recenRepository.CheckSingleQuote(nome);
                    var qry = $"select * from recen where lower(lTrim(rTrim(nome))) ='{nomequotes.ToLower().Trim()}' and tipo={tipo}";
                    var recen = await _recenRepository.GetObject(qry);
                    return recen!=null ? recen.Recenchave.Trim() : "";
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

        
        public async Task<List<RecenDto>> GetNomeContralador(string prov, string funcao)
        {
            try
            {
                if (!string.IsNullOrEmpty(prov))
                {
                    var recenQuery = (await _recenRepository.Consultar()).AsNoTracking();
                    var recen = await recenQuery.Where(x => x.Cprm.Equals(prov) && !x.Tipo && x.Funcao.Equals(funcao)).ToListAsync();
                    var recenList = _mapper.Map<List<Recen>, List<RecenDto>>(recen);
                    return recenList;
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

        public async Task<List<RecenDto>> GetControladorByNome(string nome)
        {
            try
            {
                if (!string.IsNullOrEmpty(nome))
                {
                    var recenQuery = (await _recenRepository.Consultar()).AsNoTracking();
                    var recen = await recenQuery.Where(x => x.Nome.Equals(nome)).ToListAsync();
                    var recenDados = recen.DistinctBy(x => x.Nome).ToList();
                    var recenList = _mapper.Map<List<Recen>, List<RecenDto>>(recenDados);
                    return recenList;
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

        public async Task<string> GetCprmByNome(string nome)
        {
            if (!string.IsNullOrEmpty(nome))
            {
                var nomequotes = await _recenRepository.CheckSingleQuote(nome);
                var qry = $"select cprm from recen where lower(lTrim(rTrim(nome))) ='{nomequotes.ToLower().Trim()}'";
                var recen = await _recenRepository.GetObject(qry);
                return recen != null ? recen.Cprm.Trim() : "";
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
                var prov = (await _provService.GetProvByChave(provchave))?.Descricao ??"";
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
                var recenDt = await _recenRepository.GetObject(qry);
                return recenDt!=null ? recenDt.Nome.Trim() : "";
            }
            else
            {
                return "";
            }
        }
    }
}
