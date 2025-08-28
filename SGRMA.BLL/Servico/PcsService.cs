using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class PcsService : IPcsService
    {
        private readonly IGenericRepository<Pic> _picRepository;
        private readonly IGenericRepository<Mancebo> _manceboRepository;
        private readonly IGenericRepository<Psicot> _psicotRepository;
        private readonly IGenericRepository<ExmeMedicAux> _exmeMedicAuxRepository;
        private readonly IGenericRepository<Orient> _orientRepository; 
        private readonly IGenericRepository<Junta> _juntaRepository;
        private readonly IGenericRepository<Manclingua> _manclinguaRepository;
        private readonly IGenericRepository<ConheTecnico> _conheTecnicoRepository;
        private readonly IGenericRepository<ConheDesportivo> _conheDesportivoRepository;
        private readonly IProvService _provService;
        private readonly IRecenService _recenService;
        private readonly IDistritoService _distritoService;
        private readonly IPostoAdministrativoService _padService;
        private readonly IAuxiliarService _auxiliarService;
        private readonly IUnidadeService _unidadeService;
        private readonly ISitService _sitService;

        private readonly IMapper _mapper;

        public PcsService(IGenericRepository<Pic> picRepository, IMapper mapper, IGenericRepository<Mancebo> manceboRepository, IProvService provService, IRecenService recenService, IDistritoService distritoService, IAuxiliarService auxiliarService, IUnidadeService unidadeService, ISitService sitService, IPostoAdministrativoService padService, IGenericRepository<Psicot> psicotRepository, IGenericRepository<ExmeMedicAux> exmeMedicAuxRepository, IGenericRepository<Orient> orientRepository, IGenericRepository<Junta> juntaRepository, IGenericRepository<Manclingua> manclinguaRepository, IGenericRepository<ConheTecnico> conheTecnicoRepository, IGenericRepository<ConheDesportivo> conheDesportivoRepository)
        {
            _picRepository = picRepository;
            _mapper = mapper;
            _manceboRepository = manceboRepository;
            _provService = provService;
            _recenService = recenService;
            _distritoService = distritoService;
            _auxiliarService = auxiliarService;
            _unidadeService = unidadeService;
            _sitService = sitService;
            _padService = padService;
            _psicotRepository = psicotRepository;
            _exmeMedicAuxRepository = exmeMedicAuxRepository;
            _orientRepository = orientRepository;
            _juntaRepository = juntaRepository;
            _manclinguaRepository = manclinguaRepository;
            _conheTecnicoRepository = conheTecnicoRepository;
            _conheDesportivoRepository = conheDesportivoRepository;
        }

        public async Task<List<PicDto>> Lista()
        {
            try
            {
                var picMancebo = await _picRepository.Consultar();
                return _mapper.Map<List<PicDto>>(picMancebo.ToList());
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<PcsManceboDto>> GetPics(string nimNome, string login, string rol)
        {
            try
            {
                var manceboQuery = (await _manceboRepository.Consultar()).AsNoTracking();
                var picQuery = (await _picRepository.Consultar()).AsNoTracking();
                var pcsManceboList = new List<PcsManceboDto>();
                var dia = DateTime.Now;

                if (!string.IsNullOrEmpty(nimNome))
                {
                    if (CheckIntOrString(nimNome))
                    {
                        var nim = Convert.ToInt64(nimNome);
                        var pcsResultado = await picQuery.Join(manceboQuery, p => p.Mancchave, m => m.Mancchave,
                                (p, m) => new { Pics = p, Mancebo = m }).Where(x => !x.Mancebo.Situacao.Contains("Pronto a Classificar") && x.Pics.Nim.Equals(nim))
                            .OrderBy(x => x.Pics.Nome).ToListAsync();
                        var pcsResultadoTupla = pcsResultado.Select(x => (x.Pics, x.Mancebo)).ToList();

                        var pcsManceboDtoList = GetPcsManceboPic(pcsResultadoTupla);
                        pcsManceboList = await GetPicMancebo(pcsManceboDtoList);
                    }
                    else
                    {
                        var pcsResultado = await picQuery.Join(manceboQuery, p => p.Mancchave, m => m.Mancchave,
                                (p, m) => new { Pics= p, Mancebo=m }).Where(x => !x.Mancebo.Situacao.Contains("Pronto a Classificar") && x.Pics.Nome.Contains(nimNome))
                            .OrderBy(x => x.Pics.Nome).ToListAsync();
                        var pcsResultadoTupla = pcsResultado.Select(x => (x.Pics, x.Mancebo)).ToList();

                        var pcsManceboDtoList = GetPcsManceboPic(pcsResultadoTupla);
                        pcsManceboList =await GetPicMancebo(pcsManceboDtoList);

                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(rol) && rol.Trim() == "Utilizador Normal".Trim())
                    {
                        var pcsResultado = await picQuery.Join(manceboQuery, p => p.Mancchave, m => m.Mancchave,
                                (p, m) => new { Pics = p, Mancebo = m }).Where(x => !x.Mancebo.Situacao.Contains("Pronto a Classificar") && x.Pics.Qcriou.Equals(login) && x.Pics.Qcdatahora.Date.Equals(dia.Date))
                            .OrderBy(x => x.Pics.Nome).ToListAsync();
                        var pcsResultadoTupla = pcsResultado.Select(x => (x.Pics, x.Mancebo)).ToList();

                        var pcsManceboDtoList = GetPcsManceboPic(pcsResultadoTupla);
                        pcsManceboList = await GetPicMancebo(pcsManceboDtoList);
                    }

                }
                
                return pcsManceboList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

      

        private List<PcsManceboDto> GetPcsManceboPic(List<(Pic Pics, Mancebo Mancebo)> pcsResultado)
        {
            var resultadoFinal = _mapper.Map<List<PcsManceboDto>>(pcsResultado.Select(x => x.Mancebo).ToList());
            for (int i = 0; i < resultadoFinal.Count; i++)
            {
                resultadoFinal[i].Picschave = pcsResultado[i].Pics.Picschave; // Adiciona Picschave
            }
            return resultadoFinal;
        }

        //private async Task<List<PcsManceboDto>> GetPicMancebo(List<PcsManceboDto> pcsManceboDtoList)
        //{
        //    var mancchavesList = pcsManceboDtoList.Select(m => m.Mancchave.Trim()).Distinct().ToList();
        //    var picschavesList = pcsManceboDtoList.Select(m => m.Picschave.Trim()).Distinct().ToList();

        //    var psicot = await(await _psicotRepository.Consultar(d => picschavesList.Contains(d.Picschave))).ToListAsync();
        //    var exmeMedic = await(await _exmeMedicAuxRepository.Consultar(d => picschavesList.Contains(d.Picschave))).ToListAsync();
        //    var orient = await(await _orientRepository.Consultar(d => picschavesList.Contains(d.Picschave))).ToListAsync();
        //    var junta = await(await _juntaRepository.Consultar(d => picschavesList.Contains(d.Picschave))).ToListAsync();
        //    var manclingua = await(await _manclinguaRepository.Consultar(d => mancchavesList.Contains(d.Mancchave))).ToListAsync();
        //    var conheTecnico = await(await _conheTecnicoRepository.Consultar(d => mancchavesList.Contains(d.Mancchave))).ToListAsync();
        //    var conheDesportivo = await(await _conheDesportivoRepository.Consultar(d => mancchavesList.Contains(d.Mancchave))).ToListAsync();


        //    var psicotDict = psicot.GroupBy(d => d.Picschave).ToDictionary(g => g.Key, g => g.ToList());
        //    var exmeMedicDict = exmeMedic.GroupBy(d => d.Picschave).ToDictionary(g => g.Key, g => g.ToList());
        //    var orientDict = orient.GroupBy(d => d.Picschave).ToDictionary(g => g.Key, g => g.ToList());
        //    var juntaDict = junta.GroupBy(d => d.Picschave).ToDictionary(g => g.Key, g => g.ToList());
        //    var manclinguaDict = manclingua.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
        //    var conheTecnicoDict = conheTecnico.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
        //    var conheDesportivoDict = conheDesportivo.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
        //    pcsManceboDtoList = pcsManceboDtoList.Select(picMancebo =>
        //    {
        //        if (picMancebo != null)
        //        {
        //            picMancebo.Psicot = _mapper.Map<List<PsicotDto>>(psicotDict.GetValueOrDefault(picMancebo.Picschave) ?? new List<Psicot>());
        //            picMancebo.ExmeMedicAux = _mapper.Map<List<ExmeMedicAuxDto>>(exmeMedicDict.GetValueOrDefault(picMancebo.Picschave) ?? new List<ExmeMedicAux>());
        //            picMancebo.Orient = _mapper.Map<List<OrientDto>>(orientDict.GetValueOrDefault(picMancebo.Picschave) ?? new List<Orient>());
        //            picMancebo.Junta = _mapper.Map<List<JuntaDto>>(juntaDict.GetValueOrDefault(picMancebo.Picschave) ?? new List<Junta>());
        //            picMancebo.Manclingua = _mapper.Map<List<ManclinguaDto>>(manclinguaDict.GetValueOrDefault(picMancebo.Mancchave) ?? new List<Manclingua>());
        //            picMancebo.ConheTecnico = _mapper.Map<List<ConheTecnicoDto>>(conheTecnicoDict.GetValueOrDefault(picMancebo.Mancchave) ?? new List<ConheTecnico>());
        //            picMancebo.ConheDesportivo = _mapper.Map<List<ConheDesportivoDto>>(conheDesportivoDict.GetValueOrDefault(picMancebo.Mancchave) ?? new List<ConheDesportivo>());
        //        }
        //        return picMancebo;
        //    }).ToList();
        //    return pcsManceboDtoList;
        //}

        private async Task<List<PcsManceboDto>> GetPicMancebo(List<PcsManceboDto> pcsManceboDtoList)
        {
            try
            {
                const int batchSize = 2000;

                var mancchavesList = pcsManceboDtoList.Select(m => m.Mancchave.Trim()).Distinct().ToList();
                var picschavesList = pcsManceboDtoList.Select(m => m.Picschave.Trim()).Distinct().ToList();

                var psicot = new List<Psicot>();
                var exmeMedic = new List<ExmeMedicAux>();
                var orient = new List<Orient>();
                var junta = new List<Junta>();
                var manclingua = new List<Manclingua>();
                var conheTecnico = new List<ConheTecnico>();
                var conheDesportivo = new List<ConheDesportivo>();

                // -------- Batch para Picschave --------
                for (int i = 0; i < picschavesList.Count; i += batchSize)
                {
                    var batch = picschavesList.Skip(i).Take(batchSize).ToList();

                    psicot.AddRange(await (await _psicotRepository
                            .Consultar(d => batch.Contains(d.Picschave)))
                        .AsNoTracking()
                        .ToListAsync());

                    exmeMedic.AddRange(await (await _exmeMedicAuxRepository
                            .Consultar(d => batch.Contains(d.Picschave)))
                        .AsNoTracking()
                        .ToListAsync());

                    orient.AddRange(await (await _orientRepository
                            .Consultar(d => batch.Contains(d.Picschave)))
                        .AsNoTracking()
                        .ToListAsync());

                    junta.AddRange(await (await _juntaRepository
                            .Consultar(d => batch.Contains(d.Picschave)))
                        .AsNoTracking()
                        .ToListAsync());
                }

                // -------- Batch para Mancchave --------
                for (int i = 0; i < mancchavesList.Count; i += batchSize)
                {
                    var batch = mancchavesList.Skip(i).Take(batchSize).ToList();

                    manclingua.AddRange(await (await _manclinguaRepository
                            .Consultar(d => batch.Contains(d.Mancchave)))
                        .AsNoTracking()
                        .ToListAsync());

                    conheTecnico.AddRange(await (await _conheTecnicoRepository
                            .Consultar(d => batch.Contains(d.Mancchave)))
                        .AsNoTracking()
                        .ToListAsync());

                    conheDesportivo.AddRange(await (await _conheDesportivoRepository
                            .Consultar(d => batch.Contains(d.Mancchave)))
                        .AsNoTracking()
                        .ToListAsync());
                }

                // -------- Dicionários --------
                var psicotDict = psicot.GroupBy(d => d.Picschave).ToDictionary(g => g.Key, g => g.ToList());
                var exmeMedicDict = exmeMedic.GroupBy(d => d.Picschave).ToDictionary(g => g.Key, g => g.ToList());
                var orientDict = orient.GroupBy(d => d.Picschave).ToDictionary(g => g.Key, g => g.ToList());
                var juntaDict = junta.GroupBy(d => d.Picschave).ToDictionary(g => g.Key, g => g.ToList());
                var manclinguaDict = manclingua.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
                var conheTecnicoDict = conheTecnico.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
                var conheDesportivoDict = conheDesportivo.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());

                // -------- Mapeamento --------
                pcsManceboDtoList = pcsManceboDtoList.Select(picMancebo =>
                {
                    if (picMancebo != null)
                    {
                        picMancebo.Psicot = _mapper.Map<List<PsicotDto>>(psicotDict.GetValueOrDefault(picMancebo.Picschave) ?? new List<Psicot>());
                        picMancebo.ExmeMedicAux = _mapper.Map<List<ExmeMedicAuxDto>>(exmeMedicDict.GetValueOrDefault(picMancebo.Picschave) ?? new List<ExmeMedicAux>());
                        picMancebo.Orient = _mapper.Map<List<OrientDto>>(orientDict.GetValueOrDefault(picMancebo.Picschave) ?? new List<Orient>());
                        picMancebo.Junta = _mapper.Map<List<JuntaDto>>(juntaDict.GetValueOrDefault(picMancebo.Picschave) ?? new List<Junta>());
                        picMancebo.Manclingua = _mapper.Map<List<ManclinguaDto>>(manclinguaDict.GetValueOrDefault(picMancebo.Mancchave) ?? new List<Manclingua>());
                        picMancebo.ConheTecnico = _mapper.Map<List<ConheTecnicoDto>>(conheTecnicoDict.GetValueOrDefault(picMancebo.Mancchave) ?? new List<ConheTecnico>());
                        picMancebo.ConheDesportivo = _mapper.Map<List<ConheDesportivoDto>>(conheDesportivoDict.GetValueOrDefault(picMancebo.Mancchave) ?? new List<ConheDesportivo>());
                    }
                    return picMancebo;
                }).ToList();

                return pcsManceboDtoList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }


        private async Task<string> GetPicschave(long nim)
        {
            var picQuery = (await _picRepository.Consultar()).AsNoTracking();
            var pic = await picQuery.Where(x => x.Nim.Equals(nim)).FirstOrDefaultAsync();
            return pic.Picschave;
        }
        



        public async Task<PicDto> Criar(PicDto modelo)
        {
            try
            {
                var picCriado = await _picRepository.Criar(_mapper.Map<Pic>(modelo));
                if (string.IsNullOrEmpty(picCriado.Mancchave))
                {
                    throw new TaskCanceledException("Nao foi possivel criar pcs");
                }

                var query = await _picRepository.Consultar(u => u.Picschave == picCriado.Picschave);
                picCriado = query.First();

                return _mapper.Map<PicDto>(picCriado);

            }
            catch(Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<bool> Editar(PicDto modelo)
        {
            try
            {
                var model =await GetModelPicMancebo(modelo);
                var picEncontrado = await _picRepository.Obter(u => u.Picschave == model.Picschave);
                if (picEncontrado == null)
                {
                    throw new TaskCanceledException("Mancebo não existe");
                }
                
                #region Passagem de Parametros

                picEncontrado.Codpics = model.Codpics;
                picEncontrado.Picschave = model.Picschave;
                picEncontrado.PassouPcs = model.PassouPcs;
                picEncontrado.Qalterou = model.Qalterou;
                picEncontrado.Qadatahora = model.Qadatahora;
                //picEncontrado.Cprm = model.Cprm;
                //picEncontrado.Mancchave = model.Mancchave;
                //picEncontrado.Nim = model.Nim;
                //picEncontrado.Nome = model.Nome;
                //picEncontrado.Centro = model.Centro;
                //picEncontrado.TipoConvocacao = model.TipoConvocacao;
                //picEncontrado.Datapres = model.Datapres;
                //picEncontrado.PassouPcs = model.PassouPcs;
                //picEncontrado.Prprov = model.Prprov;
                //picEncontrado.Codprprov = model.Codprprov;
                //picEncontrado.Prdist = model.Prdist;
                //picEncontrado.Codprdist = model.Codprdist;
                //picEncontrado.Prpadm = model.Prpadm;
                //picEncontrado.Codprpadm = model.Codprpadm;
                //picEncontrado.Prlocalid = model.Prlocalid;
                //picEncontrado.Codprlocalid = model.Codprlocalid;
                picEncontrado.Especialdad = model.Especialdad;
                #endregion

                using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        bool resposta = await _picRepository.Editar(picEncontrado);
                        if (!resposta)
                        {
                            throw new TaskCanceledException("Não foi possivel actualizar provas de classificação e selecção");
                        }
                        else
                        {
                            #region Mancebo

                            if (model.MancchaveNavigation != null)
                            {
                                var manceboModelo = _mapper.Map<Mancebo>(model.MancchaveNavigation);
                                var manceboEncontrado = await _manceboRepository.Obter(u => u.Mancchave == manceboModelo.Mancchave);
                                if (manceboEncontrado == null)
                                {
                                    throw new TaskCanceledException("Mancebo não existe");
                                }

                                #region Passagem de Parametros

                                manceboEncontrado.Mancchave = model.MancchaveNavigation.Mancchave;
                                manceboEncontrado.Morada = model.MancchaveNavigation.Morada ?? "";
                                manceboEncontrado.Nim = await GetManc(model.MancchaveNavigation.Mancchave);
                                manceboEncontrado.Mprov = (await _provService.GetProvByChave(modelo.Mprovchave))?.Descricao ?? "";
                                manceboEncontrado.Codmprov = (await _provService.GetProvByChave(modelo.Mprovchave))?.Codprov ?? 0;
                                manceboEncontrado.Mdist = _distritoService.GetDistByChave(modelo.Mdistchave).Descricao ?? "";
                                manceboEncontrado.Codmdist = _distritoService.GetDistByChave(modelo.Mdistchave).Coddist;
                                var pad =await _padService.GetPadByChave(modelo.Mpadchave);
                                manceboEncontrado.Mpadm = pad.Pad ?? "";
                                manceboEncontrado.Codmpadm = pad.Codpad;
                                manceboEncontrado.Morquart = model.MancchaveNavigation.Morquart ?? "";
                                manceboEncontrado.Morncasa = model.MancchaveNavigation.Morncasa ?? "";
                                manceboEncontrado.Nacional = model.MancchaveNavigation.Nacional ?? "";
                                manceboEncontrado.Altura = model.MancchaveNavigation.Altura;
                                manceboEncontrado.Estcivil = model.MancchaveNavigation.Estcivil ?? "";
                                manceboEncontrado.Filhos = model.MancchaveNavigation.Filhos;
                                manceboEncontrado.Calcado = model.MancchaveNavigation.Calcado ?? "";
                                manceboEncontrado.Telef = model.MancchaveNavigation.Telef;
                                manceboEncontrado.Telef2 = model.MancchaveNavigation.Telef2;
                                manceboEncontrado.Email = model.MancchaveNavigation.Email ?? "";
                                manceboEncontrado.Nuit = model.MancchaveNavigation.Nuit;
                                manceboEncontrado.Cprm = model.MancchaveNavigation.Cprm ?? "";
                                manceboEncontrado.Peso = model.MancchaveNavigation.Peso;
                                manceboEncontrado.Qalterou = model.MancchaveNavigation.Qalterou;
                                manceboEncontrado.Qadatahora = model.MancchaveNavigation.Qadatahora;
                                manceboEncontrado.Situacao = model.MancchaveNavigation.Situacao;
                                
                                bool respostaMancebo = await _manceboRepository.Editar(manceboEncontrado);
                                if (respostaMancebo)
                                {
                                }
                                #endregion

                            }

                            #endregion
                            
                            #region Psicotecnico

                            if (model.Psicots != null && model.Psicots.Count > 0)
                            {
                                var psicotModeloList = _mapper.Map<List<Psicot>>(model.Psicots);
                                foreach (var psicot in psicotModeloList)
                                {
                                    var psicotEncontrado = await _psicotRepository.Obter(u => u.Psicotchave == psicot.Psicotchave);
                                    if (!string.IsNullOrEmpty(psicot.Psicotchave) && psicotEncontrado != null)
                                    {
                                        psicotEncontrado.Picschave = psicot.Picschave;
                                        psicotEncontrado.Codpsic = psicot.Codpsic;
                                        psicotEncontrado.Cprm = psicot.Cprm;
                                        psicotEncontrado.NomeControlador = psicot.NomeControlador;
                                        psicotEncontrado.Sinc = psicot.Sinc;
                                        psicotEncontrado.Prenpsic = psicot.Prenpsic;
                                        psicotEncontrado.Aritm = psicot.Aritm;
                                        psicotEncontrado.Dit = psicot.Dit;
                                        psicotEncontrado.Calig = psicot.Calig;
                                        psicotEncontrado.DataReal = psicot.DataReal;
                                        psicotEncontrado.ProvRealizacao = psicot.ProvRealizacao;
                                        psicotEncontrado.DistRealizacao = psicot.DistRealizacao;
                                        bool respostaPsicot = await _psicotRepository.Editar(psicotEncontrado);
                                        if (respostaPsicot)
                                        {

                                        }
                                    }
                                    else if (psicotEncontrado == null)
                                    {
                                        psicot.Picschave = psicot.Picschave;
                                        var psicotCriado = await _psicotRepository.Criar(psicot);
                                        if (psicotCriado != null)
                                        {

                                        }
                                    }
                                }
                            }
                            #endregion

                            #region Exmes Medicos Auxiliares
                            if (model.ExmeMedicAuxes != null && model.ExmeMedicAuxes.Count > 0)
                            {
                                var exmeMedicAuxList = _mapper.Map<List<ExmeMedicAux>>(model.ExmeMedicAuxes);
                                foreach (var exmeMedicAux in exmeMedicAuxList)
                                {
                                    var exmeMedicAuxEncontrado = await _exmeMedicAuxRepository.Obter(u => u.ExmeMedicAuxchave == exmeMedicAux.ExmeMedicAuxchave);
                                    if (!string.IsNullOrEmpty(exmeMedicAux.ExmeMedicAuxchave) && exmeMedicAuxEncontrado != null)
                                    {
                                        exmeMedicAuxEncontrado.Picschave = exmeMedicAux.Picschave;
                                        exmeMedicAuxEncontrado.Cprm = exmeMedicAux.Cprm;
                                        exmeMedicAuxEncontrado.NomeMedico = exmeMedicAux.NomeMedico;
                                        exmeMedicAuxEncontrado.AcuidOdsemOcu = exmeMedicAux.AcuidOdsemOcu;
                                        exmeMedicAuxEncontrado.AcuidOesemOcu = exmeMedicAux.AcuidOesemOcu;
                                        exmeMedicAuxEncontrado.AcuidAmbSemOcu = exmeMedicAux.AcuidAmbSemOcu;
                                        if (!string.IsNullOrEmpty(exmeMedicAux.SensCromet))
                                        {
                                            exmeMedicAuxEncontrado.SensCromet = exmeMedicAux.SensCromet.Equals("1") ? exmeMedicAux.SensCromet : exmeMedicAux.SensCromet;
                                        }

                                        exmeMedicAuxEncontrado.AcuidOdcomOcu = exmeMedicAux.AcuidOdcomOcu;
                                        exmeMedicAuxEncontrado.AcuidOecomOcu = exmeMedicAux.AcuidOecomOcu;
                                        exmeMedicAuxEncontrado.AcuidAmbComOcu = exmeMedicAux.AcuidAmbComOcu;
                                        if (!string.IsNullOrEmpty(exmeMedicAux.Fonacao))
                                        {
                                            exmeMedicAuxEncontrado.Fonacao = exmeMedicAux.Fonacao.Equals("1") ? exmeMedicAux.Fonacao : exmeMedicAux.Fonacao;
                                        }

                                        exmeMedicAuxEncontrado.Obesidade = exmeMedicAux.Obesidade;
                                        exmeMedicAuxEncontrado.ExamDent = exmeMedicAux.ExamDent;
                                        exmeMedicAuxEncontrado.Desnutricao = exmeMedicAux.Desnutricao;
                                        if (!string.IsNullOrEmpty(exmeMedicAux.AcuiAudt))
                                        {
                                            exmeMedicAuxEncontrado.AcuiAudt = exmeMedicAux.AcuiAudt.Equals("1") ? exmeMedicAux.AcuiAudt : exmeMedicAux.AcuiAudt;
                                        }

                                        exmeMedicAuxEncontrado.PulsoRepouso = exmeMedicAux.PulsoRepouso;
                                        exmeMedicAuxEncontrado.PressRepoMax = exmeMedicAux.PressRepoMax;
                                        exmeMedicAuxEncontrado.PressRepoMin = exmeMedicAux.PressRepoMin;
                                        exmeMedicAuxEncontrado.PressApoEfMax = exmeMedicAux.PressApoEfMax;
                                        exmeMedicAuxEncontrado.PressApoEfMin = exmeMedicAux.PressApoEfMin;
                                        exmeMedicAuxEncontrado.PulsoAposEsfor = exmeMedicAux.PulsoAposEsfor;
                                        exmeMedicAuxEncontrado.Pulso1AposEsforc = exmeMedicAux.Pulso1AposEsforc;
                                        exmeMedicAuxEncontrado.LesoesActuais = exmeMedicAux.LesoesActuais;
                                        exmeMedicAuxEncontrado.CotasMedicasS = exmeMedicAux.CotasMedicasS;
                                        exmeMedicAuxEncontrado.CotasMedicasI = exmeMedicAux.CotasMedicasI;
                                        exmeMedicAuxEncontrado.CotasMedicasV = exmeMedicAux.CotasMedicasV;
                                        exmeMedicAuxEncontrado.CotasMedicasA = exmeMedicAux.CotasMedicasA;
                                        exmeMedicAuxEncontrado.CotasMedicasG = exmeMedicAux.CotasMedicasG;
                                        exmeMedicAuxEncontrado.CotasMedicasE = exmeMedicAux.CotasMedicasE;
                                        exmeMedicAuxEncontrado.ConsultHospital = exmeMedicAux.ConsultHospital;
                                        exmeMedicAuxEncontrado.PormenorizExame = exmeMedicAux.PormenorizExame;
                                        exmeMedicAuxEncontrado.PropostResulMed = exmeMedicAux.PropostResulMed;
                                        exmeMedicAuxEncontrado.PropostAutiliz = exmeMedicAux.PropostAutiliz;
                                        bool respostaExmeMedicAux = await _exmeMedicAuxRepository.Editar(exmeMedicAuxEncontrado);
                                        if (respostaExmeMedicAux)
                                        {

                                        }
                                    }

                                    else if (exmeMedicAuxEncontrado == null)
                                    {
                                        exmeMedicAux.Picschave = exmeMedicAux.Picschave;
                                        var exmeMedicAuxCriado = await _exmeMedicAuxRepository.Criar(exmeMedicAux);
                                        if (exmeMedicAuxCriado != null)
                                        {

                                        }
                                    }
                                }
                            }
                            #endregion

                            #region Orientacao

                            if (model.Orients != null && model.Orients.Count > 0)
                            {
                                var orientModeloList = _mapper.Map<List<Orient>>(model.Orients);
                                foreach (var orient in orientModeloList)
                                {
                                    var orientEncontrado = await _orientRepository.Obter(u => u.Orientchave == orient.Orientchave);
                                    if (!string.IsNullOrEmpty(orient.Orientchave) && orientEncontrado != null)
                                    {
                                        orientEncontrado.Picschave = orient.Picschave;
                                        orientEncontrado.Picschave = orient.Picschave;
                                        orientEncontrado.Cprm = orient.Cprm;
                                        orientEncontrado.CodOfOrient = orient.CodOfOrient;
                                        orientEncontrado.NomeOfOrient = orient.NomeOfOrient;
                                        orientEncontrado.Orientacao = orient.Orientacao;
                                        orientEncontrado.AreaUtiliz = orient.AreaUtiliz;
                                        orientEncontrado.ResultadClassific = orient.ResultadClassific;
                                        orientEncontrado.DataprovComp = orient.DataprovComp;
                                        orientEncontrado.EspcialdadOrient = orient.EspcialdadOrient;
                                        orientEncontrado.UnidadPref = orient.UnidadPref;
                                        orientEncontrado.EspecialdadPrefer = orient.EspecialdadPrefer;
                                        orientEncontrado.TurnoIncorp = orient.TurnoIncorp;
                                        orientEncontrado.RamsForcArmad = orient.RamsForcArmad;
                                        orientEncontrado.ForcEspec = orient.ForcEspec;
                                        orientEncontrado.EspPossEspecialdad = orient.EspPossEspecialdad;
                                        orientEncontrado.EspPossEspecialdadUm = orient.EspPossEspecialdadUm;
                                        orientEncontrado.EspPossEspecialdadDois = orient.EspPossEspecialdadDois;
                                        orientEncontrado.EspPossEscalao = orient.EspPossEscalao;
                                        orientEncontrado.EspPossEscalaoUm = orient.EspPossEscalaoUm;
                                        orientEncontrado.EspPossEscalaoDois = orient.EspPossEscalaoDois;
                                        orientEncontrado.ReEntrevJustContIndc = orient.ReEntrevJustContIndc;
                                        bool respostaOrient = await _orientRepository.Editar(orientEncontrado);
                                        if (respostaOrient)
                                        {

                                        }
                                    }
                                    else if (orientEncontrado == null)
                                    {
                                        orient.Picschave = orient.Picschave;
                                        var psicotCriado = await _orientRepository.Criar(orient);
                                        if (psicotCriado != null)
                                        {

                                        }
                                    }
                                }
                            }
                            #endregion 

                            #region Junta

                            if (model.Junta != null && model.Junta.Count > 0)
                            {
                                var juntaModeloList = _mapper.Map<List<Junta>>(model.Junta);
                                foreach (var junta in juntaModeloList)
                                {
                                    var juntaEncontrado = await _juntaRepository.Obter(u => u.Juntachave == junta.Juntachave);
                                    if (!string.IsNullOrEmpty(junta.Juntachave) && juntaEncontrado != null)
                                    {
                                        juntaEncontrado.Nome = junta.Nome;
                                        juntaEncontrado.Funcao = junta.Funcao;
                                        juntaEncontrado.Picschave = junta.Picschave;
                                        bool respostaJunta = await _juntaRepository.Editar(juntaEncontrado);
                                        if (respostaJunta)
                                        {

                                        }
                                    }
                                    else if (juntaEncontrado == null)
                                    {
                                        junta.Picschave = junta.Picschave;
                                        var juntaCriado = await _juntaRepository.Criar(junta);
                                        if (juntaCriado != null)
                                        {

                                        }
                                    }
                                }
                            }
                            #endregion

                            #region Manclinguas
                            
                            if (model.MancchaveNavigation.Manclinguas != null && model.MancchaveNavigation.Manclinguas.Count > 0)
                            {
                                var manclinguaModeloList = _mapper.Map<List<Manclingua>>(model.MancchaveNavigation.Manclinguas);
                                foreach (var manclingua in manclinguaModeloList)
                                {
                                    var manclinguaEncontrado = await _manclinguaRepository.Obter(u => u.Manclinguastamp == manclingua.Manclinguastamp);
                                    if (!string.IsNullOrEmpty(manclingua.Manclinguastamp) && manclinguaEncontrado != null)
                                    {
                                        manclinguaEncontrado.Lingua = manclingua.Lingua;
                                        manclinguaEncontrado.Fala = manclingua.Fala;
                                        manclinguaEncontrado.Leitura = manclingua.Leitura;
                                        manclinguaEncontrado.Escrita = manclingua.Escrita;
                                        manclinguaEncontrado.Comp = manclingua.Comp;
                                        manclinguaEncontrado.Materna = manclingua.Materna;
                                        manclinguaEncontrado.Mancchave = manclingua.Mancchave;
                                        bool respostaManclingua = await _manclinguaRepository.Editar(manclinguaEncontrado);
                                        if (respostaManclingua)
                                        {

                                        }
                                    }
                                    else if (manclinguaEncontrado == null)
                                    {
                                        manclingua.Mancchave = manclingua.Mancchave;
                                        var manclinguaCriado = await _manclinguaRepository.Criar(manclingua);
                                        if (manclinguaCriado != null)
                                        {

                                        }
                                    }
                                }
                            }

                            #endregion

                            #region Conhecimentos Tecnicos
                            if (model.MancchaveNavigation.ConheTecnicos != null && model.MancchaveNavigation.ConheTecnicos.Count > 0)
                            {
                                var conheTecnicoModeloList = _mapper.Map<List<ConheTecnico>>(model.MancchaveNavigation.ConheTecnicos);
                                foreach (var conheTecnico in conheTecnicoModeloList)
                                {
                                    var conheTecnicoEncontrado = await _conheTecnicoRepository.Obter(u => u.ConheTecnicochave == conheTecnico.ConheTecnicochave);
                                    if (!string.IsNullOrEmpty(conheTecnico.ConheTecnicochave) && conheTecnicoEncontrado != null)
                                    {
                                        conheTecnicoEncontrado.Nome = conheTecnico.Nome;
                                        conheTecnicoEncontrado.Instituicao = conheTecnico.Instituicao;
                                        conheTecnicoEncontrado.Datainicio = conheTecnico.Datainicio;
                                        conheTecnicoEncontrado.Datafim = conheTecnico.Datafim;
                                        conheTecnicoEncontrado.Mancchave = conheTecnico.Mancchave;
                                        bool respostaConheTecnico = await _conheTecnicoRepository.Editar(conheTecnicoEncontrado);
                                        if (respostaConheTecnico)
                                        {

                                        }
                                    }
                                    else if (conheTecnicoEncontrado == null)
                                    {
                                        conheTecnico.Mancchave = conheTecnico.Mancchave;
                                        var manclinguaCriado = await _conheTecnicoRepository.Criar(conheTecnico);
                                        if (manclinguaCriado != null)
                                        {

                                        }
                                    }

                                }
                            }
                            #endregion

                            #region Conhecimento Desportivo
                            if (model.MancchaveNavigation.ConheDesportivos != null && model.MancchaveNavigation.ConheDesportivos.Count > 0)
                            {
                                var conheDesportivoModeloList = _mapper.Map<List<ConheDesportivo>>(model.MancchaveNavigation.ConheDesportivos);
                                foreach (var conheDesportivo in conheDesportivoModeloList)
                                {
                                    var conheDesportivoEncontrado = await _conheDesportivoRepository.Obter(u => u.ConheDesportivochave == conheDesportivo.ConheDesportivochave);
                                    if (!string.IsNullOrEmpty(conheDesportivo.ConheDesportivochave) && conheDesportivoEncontrado != null)
                                    {
                                        conheDesportivoEncontrado.NomeDesporto = conheDesportivo.NomeDesporto;
                                        conheDesportivoEncontrado.Instituicao = conheDesportivo.Instituicao;
                                        conheDesportivoEncontrado.Datainicio = conheDesportivo.Datainicio;
                                        conheDesportivoEncontrado.Datafim = conheDesportivo.Datafim;
                                        conheDesportivoEncontrado.Mancchave = conheDesportivo.Mancchave;
                                        bool respostaConheDesportivo = await _conheDesportivoRepository.Editar(conheDesportivoEncontrado);
                                        if (respostaConheDesportivo)
                                        {

                                        }
                                    }
                                    else if (conheDesportivoEncontrado == null)
                                    {
                                        conheDesportivo.Mancchave = conheDesportivo.Mancchave;
                                        var conheDesportivoCriado = await _conheDesportivoRepository.Criar(conheDesportivo);
                                        if (conheDesportivoCriado != null)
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
                    return true;
            }
            catch (Exception e)
            {
                throw new TaskCanceledException("Erro: " + e.Message);
            }
        }

        private async Task<Pic> GetModelPicMancebo(PicDto modelo)
        {
            var pic = new Pic();
            pic.Codpics = 0.ToString();
            pic.Picschave = await GetPicschave(modelo.Nim);
            pic.Qalterou = modelo.Qalterou;
            pic.Qadatahora = modelo.Qadatahora;
            pic.PassouPcs = true;
            //pic.Cprm = modelo.Cprm;
            //pic.Mancchave = modelo.Mancchave;
            //pic.Nim = modelo.Nim;
            //pic.Nome = modelo.Nome;
            //pic.Centro = true;
            //pic.TipoConvocacao = modelo.TipoConvocacao;
            //pic.Datapres = modelo.Datapres;
            //pic.Prprov = modelo.Prprov;
            //pic.Codprprov = modelo.Codprprov;
            //pic.Prdist = modelo.Prdist;
            //pic.Codprdist = modelo.Codprdist;
            //pic.Prpadm = modelo.Prpadm;
            //pic.Codprpadm = modelo.Codprpadm;
            //pic.Prlocalid = modelo.Prlocalid;
            //pic.Codprlocalid = modelo.Codprlocalid;
            pic.Especialdad = modelo.Especialdad;
            pic.MancchaveNavigation =await GetManceboOne(modelo);
            pic.Psicots = await GetPsicotecnico(modelo, pic.Picschave);
            pic.ExmeMedicAuxes =await GetExmeMedicAuxilizr(modelo, pic.Picschave);
            pic.Orients = await GetOrientacao(modelo, pic.Picschave);
            pic.Junta = GetChefeJunta(modelo,pic.Picschave);
            pic.MancchaveNavigation.Manclinguas = GetManclingua(modelo);
            pic.MancchaveNavigation.ConheTecnicos = GetConheTecnico(modelo);
            pic.MancchaveNavigation.ConheDesportivos = GetConheDesportivos(modelo);
            return pic;
        }



        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var manceboEncontrado = await _picRepository.Obter(u =>
                    u.Picschave == id);
                if (manceboEncontrado == null)
                {
                    throw new TaskCanceledException("Pcs nao existe");
                }

                bool resposta = await _picRepository.Eliminar(manceboEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar pcs");

                return resposta;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<Mancebo> GetManceboOne(PicDto pic)
        {
            var mancebo = new Mancebo();
            mancebo.Mancchave = pic.Mancchave;
            mancebo.Morada = pic.Morada;
            mancebo.Nim = await GetManc(pic.Mancchave);
            mancebo.Mprov = (await _provService.GetProvByChave(pic.Mprovchave))?.Descricao?? "";
            mancebo.Codmprov = (await _provService.GetProvByChave(pic.Mprovchave))?.Codprov ?? 0;
            mancebo.Mdist = _distritoService.GetDistByChave(pic.Mdistchave).Descricao;
            mancebo.Codmdist = _distritoService.GetDistByChave(pic.Mdistchave).Coddist;
            var pad =await _padService.GetPadByChave(pic.Mpadchave);
            mancebo.Mpadm = pad.Pad;
            mancebo.Codmpadm = pad.Codpad;
            mancebo.Morquart = pic.Morquart;
            mancebo.Morncasa = pic.Morncasa;
            mancebo.Nacional = pic.Nacional;
            mancebo.Altura = pic.Altura;
            mancebo.Estcivil = pic.Estcivil;
            mancebo.Filhos = pic.Filhos; 
            mancebo.Calcado = pic.Calcado;
            mancebo.Telef = pic.Telef;
            mancebo.Telef2 = pic.Telef2;
            mancebo.Email = pic.Email;
            mancebo.Nuit = pic.Nuit;
            mancebo.Cprm = pic.Cprm;
            mancebo.Peso = pic.Peso;
            mancebo.Qalterou = pic.Qalterou;
            mancebo.Qadatahora = pic.Qadatahora;
            
            if (pic.Orient!.Count>0)
            {
                if (!string.IsNullOrEmpty(pic.Orient[0].ResultadClassific))
                {
                    if (pic.Orient[0].ResultadClassific.Equals("T"))
                    {
                        mancebo.Situacao = "Pronto a Incorporar".Trim();
                    }
                    if (pic.Orient[0].ResultadClassific.Equals("I"))
                    {
                        mancebo.Situacao = "Inapto".Trim();
                    }
                    if (pic.Orient[0].ResultadClassific.Equals("AC"))
                    {
                        mancebo.Situacao = "Aguarda Classificação".Trim();
                    }
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].ResultClassificachave))
                {
                    pic.Orient[0].ResultadClassific= _auxiliarService.GetAuxiliarDescByChave(pic.Orient[0].ResultClassificachave).Result;

                    if (pic.Orient[0].ResultadClassific.Equals("T"))
                    {
                        mancebo.Situacao = "Pronto a Incorporar".Trim();
                    }
                    if (pic.Orient[0].ResultadClassific.Equals("I"))
                    {
                        mancebo.Situacao = "Inapto".Trim();
                    }
                    if (pic.Orient[0].ResultadClassific.Equals("AC"))
                    {
                        mancebo.Situacao = "Aguarda Classificação".Trim();
                    }
                }

                
            }

            return mancebo;
        }

        

        private async Task<List<Psicot>> GetPsicotecnico(PicDto pic,string picschave)
        {
            var psicot = new Psicot();
            var psicotList = new List<Psicot>();
            if (pic.Psicot!.Count>0)
            {
                psicot.Psicotchave = string.IsNullOrEmpty(pic.Psicot[0].Psicotchave) ? Pbl.Stamp() : pic.Psicot[0].Psicotchave;
                psicot.Picschave = picschave;
                psicot.Codpsic = 0.ToString();
                if (!string.IsNullOrEmpty(pic.Psicot[0].Cprm))
                {
                    psicot.Cprm = pic.Psicot[0].Cprm;
                }
                else if (!string.IsNullOrEmpty(pic.Psicot[0].ProvPsicotecnicochave))
                {
                    psicot.Cprm = (await _provService.GetProvByChave(pic.Psicot[0].ProvPsicotecnicochave))?.Descricao ?? "";
                }

                if (!string.IsNullOrEmpty(pic.Psicot[0].NomeControlador))
                {
                    psicot.NomeControlador = pic.Psicot[0].NomeControlador;
                }
                else if (!string.IsNullOrEmpty(pic.Psicot[0].Psicotecnicochave))
                {
                    psicot.NomeControlador = _recenService.GetRecenByChave(pic.Psicot[0].Psicotecnicochave).Result;
                }

                
                psicot.Sinc = pic.Psicot[0].Sinc;
                psicot.Prenpsic = pic.Psicot[0].Prenpsic;
                psicot.Aritm = pic.Psicot[0].Aritm;
                psicot.Dit = pic.Psicot[0].Dit;
                psicot.Calig = pic.Psicot[0].Calig;
                psicot.DataReal = Convert.ToDateTime(pic.Psicot[0].DataReal);
                
                if (!string.IsNullOrEmpty(pic.Psicot[0].ProvRealizacao))
                {
                    psicot.ProvRealizacao = pic.Psicot[0].ProvRealizacao;
                }
                else if (!string.IsNullOrEmpty(pic.Psicot[0].ProvRealizachave))
                {
                    psicot.ProvRealizacao = (await _provService.GetProvByChave(pic.Psicot[0].ProvRealizachave))?.Descricao ?? "";
                }

                if (!string.IsNullOrEmpty(pic.Psicot[0].DistRealizacao))
                {
                    psicot.DistRealizacao = pic.Psicot[0].DistRealizacao;
                }
                else if (!string.IsNullOrEmpty(pic.Psicot[0].DistRealizachave))
                {
                    psicot.DistRealizacao = _distritoService.GetDistByChave(pic.Psicot[0].DistRealizachave).Descricao;
                }
                
                psicotList.Add(psicot);
                return psicotList;
            }
            else
            {
                return psicotList;
            }

        }

        private async Task<List<ExmeMedicAux>> GetExmeMedicAuxilizr(PicDto pic,string picschave)
        {
            var exmeMedicAuxList=new List<ExmeMedicAux>();
            var exmeMedicAux = new ExmeMedicAux();
            if (pic.ExmeMedicAux!.Count > 0)
            {
                exmeMedicAux.ExmeMedicAuxchave = string.IsNullOrEmpty(pic.ExmeMedicAux[0].ExmeMedicAuxchave) ? Pbl.Stamp() : pic.ExmeMedicAux[0].ExmeMedicAuxchave;
                exmeMedicAux.Picschave = picschave;
                
                if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].Cprm))
                {
                    exmeMedicAux.Cprm = pic.ExmeMedicAux[0].Cprm;
                }
                else if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].ProvExmeMedicAuxchave))
                {
                    exmeMedicAux.Cprm = (await _provService.GetProvByChave(pic.ExmeMedicAux[0].ProvExmeMedicAuxchave))?.Descricao ?? "";
                }

                if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].NomeMedico))
                {
                    exmeMedicAux.NomeMedico = pic.ExmeMedicAux[0].NomeMedico;
                }
                else if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].Medicochave))
                {
                    exmeMedicAux.NomeMedico = _recenService.GetRecenByChave(pic.ExmeMedicAux[0].Medicochave).Result;
                }
                
                exmeMedicAux.AcuidOdsemOcu = pic.ExmeMedicAux[0].AcuidOdsemOcu;
                exmeMedicAux.AcuidOesemOcu = pic.ExmeMedicAux[0].AcuidOesemOcu;
                exmeMedicAux.AcuidAmbSemOcu = pic.ExmeMedicAux[0].AcuidAmbSemOcu;
                if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].SensCromet))
                {
                    exmeMedicAux.SensCromet = pic.ExmeMedicAux[0].SensCromet.Equals("1") ? "S" : pic.ExmeMedicAux[0].SensCromet;
                }

                exmeMedicAux.AcuidOdcomOcu = pic.ExmeMedicAux[0].AcuidOdcomOcu;
                exmeMedicAux.AcuidOecomOcu = pic.ExmeMedicAux[0].AcuidOecomOcu;
                exmeMedicAux.AcuidAmbComOcu = pic.ExmeMedicAux[0].AcuidAmbComOcu;

                if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].Fonacao))
                {
                    exmeMedicAux.Fonacao = pic.ExmeMedicAux[0].Fonacao.Equals("1") ? "S" : pic.ExmeMedicAux[0].Fonacao;
                }
                
                
                exmeMedicAux.Obesidade = pic.ExmeMedicAux[0].Obesidade;
                exmeMedicAux.ExamDent = pic.ExmeMedicAux[0].ExamDent;
                exmeMedicAux.Desnutricao = pic.ExmeMedicAux[0].Desnutricao;
                if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].AcuiAudt))
                {
                    exmeMedicAux.AcuiAudt = pic.ExmeMedicAux[0].AcuiAudt.Equals("1") ? "S" : pic.ExmeMedicAux[0].AcuiAudt;
                }
                
                exmeMedicAux.PulsoRepouso = pic.ExmeMedicAux[0].PulsoRepouso;
                exmeMedicAux.PressRepoMax = pic.ExmeMedicAux[0].PressRepoMax;
                exmeMedicAux.PressRepoMin = pic.ExmeMedicAux[0].PressRepoMin;
                exmeMedicAux.PressApoEfMax = pic.ExmeMedicAux[0].PressApoEfMax;
                exmeMedicAux.PressApoEfMin = pic.ExmeMedicAux[0].PressApoEfMin;
                exmeMedicAux.PulsoAposEsfor = pic.ExmeMedicAux[0].PulsoAposEsfor;
                exmeMedicAux.Pulso1AposEsforc = pic.ExmeMedicAux[0].Pulso1AposEsforc;
                exmeMedicAux.LesoesActuais = pic.ExmeMedicAux[0].LesoesActuais;
                exmeMedicAux.CotasMedicasS = pic.ExmeMedicAux[0].CotasMedicasS;
                exmeMedicAux.CotasMedicasI = pic.ExmeMedicAux[0].CotasMedicasI;
                exmeMedicAux.CotasMedicasV = pic.ExmeMedicAux[0].CotasMedicasV;
                exmeMedicAux.CotasMedicasA = pic.ExmeMedicAux[0].CotasMedicasA;
                exmeMedicAux.CotasMedicasG = pic.ExmeMedicAux[0].CotasMedicasG;
                exmeMedicAux.CotasMedicasE = pic.ExmeMedicAux[0].CotasMedicasE;
                exmeMedicAux.ConsultHospital = pic.ExmeMedicAux[0].ConsultHospital;
                exmeMedicAux.PormenorizExame = pic.ExmeMedicAux[0].PormenorizExame;
                exmeMedicAux.PropostResulMed = pic.ExmeMedicAux[0].PropostResulMed;
                exmeMedicAux.PropostAutiliz = pic.ExmeMedicAux[0].PropostAutiliz;
                exmeMedicAuxList.Add(exmeMedicAux);
                return exmeMedicAuxList;
            }
            else
            {
                return exmeMedicAuxList;
            }
        }

        private async Task<List<Orient>> GetOrientacao(PicDto pic,string picschave)
        {
            var orientList = new List<Orient>();
            var orient = new Orient();
            if (pic.Orient!.Count > 0)
            {
                orient.Orientchave = string.IsNullOrEmpty(pic.Orient[0].Orientchave) ? Pbl.Stamp() : pic.Orient[0].Orientchave;
                orient.Picschave = picschave;
                if (!string.IsNullOrEmpty(pic.Orient[0].Cprm))
                {
                    orient.Cprm = pic.Orient[0].Cprm;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].ProvOrientchave))
                {
                    orient.Cprm = (await _provService.GetProvByChave(pic.Orient[0].ProvOrientchave))?.Descricao ?? "";
                }
                
                orient.CodOfOrient = pic.Orient[0].CodOfOrient;
                if (!string.IsNullOrEmpty(pic.Orient[0].NomeOfOrient))
                {
                    orient.NomeOfOrient = pic.Orient[0].NomeOfOrient;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].Orientadorchave))
                {
                    orient.NomeOfOrient = _recenService.GetRecenByChave(pic.Orient[0].Orientadorchave).Result;
                }
                else
                {
                    orient.NomeOfOrient = "";
                }

                orient.Orientacao = pic.Orient[0].Orientacao;
                if (!string.IsNullOrEmpty(pic.Orient[0].AreaUtiliz))
                {
                    orient.AreaUtiliz = pic.Orient[0].AreaUtiliz;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].AreaUtilizacaochave))
                {
                    orient.AreaUtiliz = _auxiliarService.GetAuxiliarDescByChave(pic.Orient[0].AreaUtilizacaochave).Result;
                }

                if (!string.IsNullOrEmpty(pic.Orient[0].ResultadClassific))
                {
                    orient.ResultadClassific = pic.Orient[0].ResultadClassific;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].ResultClassificachave))
                {
                    pic.Orient[0].ResultadClassific = _auxiliarService.GetAuxiliarDescByChave(pic.Orient[0].ResultClassificachave).Result;
                }

                
                orient.DataprovComp = Convert.ToDateTime(pic.Orient[0].DataprovComp);
                orient.EspcialdadOrient = pic.Orient[0].EspcialdadOrient;
                if (!string.IsNullOrEmpty(pic.Orient[0].UnidadPref))
                {
                    orient.UnidadPref = pic.Orient[0].UnidadPref;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].UnidadePreferchave))
                {
                    orient.UnidadPref = _unidadeService.GetUnidadeByChave(pic.Orient[0].UnidadePreferchave).Descricao;
                }
                
                if (!string.IsNullOrEmpty(pic.Orient[0].EspecialdadPrefer))
                {
                    orient.EspecialdadPrefer = pic.Orient[0].EspecialdadPrefer;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].EspecialidadePreferchave))
                {
                    orient.EspecialdadPrefer = _sitService.GetSitByChave(pic.Orient[0].EspecialidadePreferchave).Descricao;
                }

                if (!string.IsNullOrEmpty(pic.Orient[0].TurnoIncorp))
                {
                    orient.TurnoIncorp = pic.Orient[0].TurnoIncorp;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].TurnoIncorporachave))
                {
                    orient.TurnoIncorp = _auxiliarService.GetAuxiliarDescByChave(pic.Orient[0].TurnoIncorporachave).Result;
                }
                
                if (!string.IsNullOrEmpty(pic.Orient[0].RamsForcArmad))
                {
                    orient.RamsForcArmad = pic.Orient[0].RamsForcArmad;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].RamoForcaArmadachave))
                {
                    orient.RamsForcArmad = _unidadeService.GetUnidadeByChave(pic.Orient[0].RamoForcaArmadachave).Descricao;
                }

                if (!string.IsNullOrEmpty(pic.Orient[0].ForcEspec))
                {
                    orient.ForcEspec = pic.Orient[0].ForcEspec;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].ForcaEspeciaischave))
                {
                    orient.ForcEspec = _sitService.GetSitByChave(pic.Orient[0].ForcaEspeciaischave).Descricao;
                }
                orient.EspPossEspecialdad = pic.Orient[0].EspPossEspecialdad;
                orient.EspPossEspecialdadUm = pic.Orient[0].EspPossEspecialdadUm;
                orient.EspPossEspecialdadDois = pic.Orient[0].EspPossEspecialdadDois;
                orient.EspPossEscalao = pic.Orient[0].EspPossEscalao;
                orient.EspPossEscalaoUm = pic.Orient[0].EspPossEscalaoUm;
                orient.EspPossEscalaoDois = pic.Orient[0].EspPossEscalaoDois;
                orient.ReEntrevJustContIndc = pic.Orient[0].ReEntrevJustContIndc;
                orientList.Add(orient);
                return orientList;
            }
            else
            {
                return orientList;
            }
        }

        private List<Junta> GetChefeJunta(PicDto pic,string picschave)
        {
            var juntalist = new List<Junta>();
            var junta = new Junta();
            if (pic.Junta!.Count > 0)
            {
                junta.Juntachave = string.IsNullOrEmpty(pic.Junta[0].Juntachave) ? Pbl.Stamp() : pic.Junta[0].Juntachave;
                
                if (!string.IsNullOrEmpty(pic.Junta[0].Nome))
                {
                    junta.Nome = pic.Junta[0].Nome;
                }
                else if (!string.IsNullOrEmpty(pic.Junta[0].PresidJuntahave))
                {
                    junta.Nome = _recenService.GetRecenByChave(pic.Junta[0].PresidJuntahave).Result;
                }

                if (!string.IsNullOrEmpty(pic.Junta[0].Funcao))
                {
                    junta.Funcao = pic.Junta[0].Funcao;
                }
                else if (!string.IsNullOrEmpty(pic.Junta[0].Funcaochave))
                {
                    junta.Funcao = _sitService.GetSitByChave(pic.Junta[0].Funcaochave).Descricao;
                }
                
                junta.Picschave = picschave;
                juntalist.Add(junta);
                return juntalist;
            }
            else
            {
                return juntalist;
            }
           
        }

        private List<Manclingua> GetManclingua(PicDto pic)
        {
            var manclingualist = new List<Manclingua>();


            if (pic.Manclingua != null)
            {
                foreach (var mancling in pic.Manclingua)
                {
                    var manclingua = new Manclingua();
                    if (!string.IsNullOrEmpty(mancling.Lingua) && !string.IsNullOrEmpty(mancling.Fala))
                    {
                        manclingua.Manclinguastamp = string.IsNullOrEmpty(mancling.Manclinguastamp)
                            ? Pbl.Stamp()
                            : mancling.Manclinguastamp;
                        manclingua.Lingua = _sitService.GetSitByChave(mancling.Linguachave).Descricao;
                        manclingua.Fala = _sitService.GetSitByChave(mancling.Falachave).Descricao;
                        manclingua.Leitura = _sitService.GetSitByChave(mancling.Leiturachave).Descricao;
                        manclingua.Escrita = _sitService.GetSitByChave(mancling.Escritachave).Descricao;
                        manclingua.Comp = _sitService.GetSitByChave(mancling.Compchave).Descricao;
                        manclingua.Materna = mancling.Materna;
                        manclingua.Mancchave = pic.Mancchave;
                        manclingualist.Add(manclingua);
                    }
                    else if (string.IsNullOrEmpty(mancling.Lingua)  && !string.IsNullOrEmpty(mancling.Linguachave))
                    {
                        manclingua.Manclinguastamp = Pbl.Stamp();
                        manclingua.Lingua = _sitService.GetSitByChave(mancling.Linguachave).Descricao;
                        manclingua.Fala = _sitService.GetSitByChave(mancling.Falachave).Descricao;
                        manclingua.Leitura = _sitService.GetSitByChave(mancling.Leiturachave).Descricao;
                        manclingua.Escrita = _sitService.GetSitByChave(mancling.Escritachave).Descricao;
                        manclingua.Comp = _sitService.GetSitByChave(mancling.Compchave).Descricao;
                        manclingua.Materna = mancling.Materna;
                        manclingua.Mancchave = pic.Mancchave;
                        manclingualist.Add(manclingua);
                    }
                }
                
            }

            return manclingualist;

        }

        private List<ConheTecnico> GetConheTecnico(PicDto pic)
        {
            var conheTecnicoList = new List<ConheTecnico>();


            if (pic.ConheTecnico != null)
            {
                foreach (var tecnico in pic.ConheTecnico)
                {
                    if (!string.IsNullOrEmpty(tecnico.Nome) && !string.IsNullOrEmpty(tecnico.Instituicao))
                    {
                        var conheTecnico = new ConheTecnico();
                        conheTecnico.ConheTecnicochave = string.IsNullOrEmpty(tecnico.ConheTecnicochave) ? Pbl.Stamp() : tecnico.ConheTecnicochave;
                        if (!string.IsNullOrEmpty(tecnico.Nome))
                        {
                            conheTecnico.Nome = tecnico.Nome;
                        }
                        else if (!string.IsNullOrEmpty(tecnico.ConheTecchave))
                        {
                            conheTecnico.Nome = _sitService.GetSitByChave(tecnico.ConheTecchave).Descricao;
                        }

                        conheTecnico.Instituicao = tecnico.Instituicao;
                        conheTecnico.Datainicio = Convert.ToDateTime(tecnico.Datainicio);
                        conheTecnico.Datafim = tecnico.Datafim;
                        conheTecnico.Mancchave = pic.Mancchave;
                        conheTecnicoList.Add(conheTecnico);
                    }
                        
                }
            }

            return conheTecnicoList;
           

        }

        private List<ConheDesportivo> GetConheDesportivos(PicDto pic)
        {
            var conheDesportivoList = new List<ConheDesportivo>();

            if (pic.ConheDesportivo != null)
            {
                foreach (var desportivo in pic.ConheDesportivo)
                {
                    var conheDesportivo = new ConheDesportivo();
                    if (!string.IsNullOrEmpty(desportivo.NomeDesporto) && !string.IsNullOrEmpty(desportivo.Instituicao))
                    {
                        conheDesportivo.ConheDesportivochave = string.IsNullOrEmpty(desportivo.ConheDesportivochave) ? Pbl.Stamp() : desportivo.ConheDesportivochave;

                        if (!string.IsNullOrEmpty(desportivo.NomeDesporto))
                        {
                            conheDesportivo.NomeDesporto = desportivo.NomeDesporto;
                        }
                        else if (!string.IsNullOrEmpty(desportivo.ConheDesportchave))
                        {
                            conheDesportivo.NomeDesporto = _sitService.GetSitByChave(desportivo.ConheDesportchave).Descricao;
                        }

                        conheDesportivo.Instituicao = desportivo.Instituicao;
                        conheDesportivo.Datainicio = Convert.ToDateTime(desportivo.Datainicio);
                        conheDesportivo.Datafim = desportivo.Datafim;
                        conheDesportivo.Mancchave = pic.Mancchave;
                        conheDesportivoList.Add(conheDesportivo);
                        return conheDesportivoList;
                    }
                }
            }

            return conheDesportivoList;
        }

        private async Task<long> GetManc(string mancchave)
        {
            //var qry = $"select * from mancebo where mancchave='{mancchave.Trim()}'";
            //var manceboDt = _picRepository.GetDataTable(qry).Result;
            var manceboQuery = (await _manceboRepository.Consultar()).AsNoTracking();
            var mancebo =await manceboQuery.Where(x => x.Mancchave.Equals(mancchave)).FirstOrDefaultAsync();
            return mancebo.Nim;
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


    }
}
