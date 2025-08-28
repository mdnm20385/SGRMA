using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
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
    public class ManceboService : IManceboService
    {
        private readonly IGenericRepository<Mancebo> _manceboRepository;
        private readonly IGenericRepository<Mancdoc> _mancdocRepository;
        private readonly IGenericRepository<Formac> _formacRepository;
        private readonly IGenericRepository<Manclingua> _manclinguaRepository;
        private readonly IGenericRepository<Mancfam> _mancfamRepository;
        private readonly IGenericRepository<Pic> _picRepository;
        private readonly IGenericRepository<Prov> _provRepository;
        private readonly IGenericRepository<Dist> _distRepository;
        private readonly IGenericRepository<Pad> _padRepository;
        private readonly IGenericRepository<Unidade> _unidadeRepository;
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


        public ManceboService(IGenericRepository<Mancebo> manceboRepository, IMapper mapper, IProvService provService, IDistritoService distritoService, IPostoAdministrativoService padService, ILocalidService localidService, IDocService docService, ISitService sitService, ICursoService cursoService, IUnidadeService unidadeService, IPaisService paisService, INivelService nivelService, IGenericRepository<Mancdoc> mancdocRepository, IGenericRepository<Formac> formacRepository, IGenericRepository<Manclingua> manclinguaRepository, IGenericRepository<Mancfam> mancfamRepository, IGenericRepository<Pic> picRepository, IGenericRepository<Prov> provRepository, IGenericRepository<Dist> distRepository, IGenericRepository<Pad> padRepository, IGenericRepository<Unidade> unidadeRepository)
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
            _provRepository = provRepository;
            _distRepository = distRepository;
            _padRepository = padRepository;
            _unidadeRepository = unidadeRepository;
        }

        public async Task<List<ManceboDto>> Lista()
        {
            try
            {
                var qry = "select top 15 * from mancebo";
                var manceboDt = await _manceboRepository.GetObjectList(qry);
                var manceboList = _mapper.Map<List<Mancebo>, List<ManceboDto>>(manceboDt);
                return manceboList;

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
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
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<ManceboDto>> GetMancebo(string nimNome)
        {
            try
            {
                if (!string.IsNullOrEmpty(nimNome))
                {
                    string cond;
                    var query = (await _manceboRepository.Consultar()).AsNoTracking();
                    query = CheckInt(nimNome) ? query.Where(n => n.Nim.Equals(Convert.ToInt64(nimNome))) : query.Where(n => n.Nome.Contains(nimNome.Trim()));
                    var mancebo = await query.ToListAsync();
                    return _mapper.Map<List<Mancebo>, List<ManceboDto>>(mancebo);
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

        public async Task<List<ManceboDto>> GetMancebos(string nimNome, string login, string rol)
        {
            try
            {
                var dia = DateTime.Now;
                var mancList = new List<Mancebo>();

                if (!string.IsNullOrEmpty(nimNome))
                {
                    if (CheckIntOrString(nimNome))
                    {
                        var mancebo = await (await _manceboRepository.Consultar(n => n.Nim.Equals(Convert.ToInt64(nimNome)))).AsNoTracking()
                            .ToListAsync();
                        mancList = mancebo;


                    }
                    else if (IsBi(nimNome))
                    {
                        var mancebo = await (await _manceboRepository.Consultar(b => b.Bi.Trim().Equals(nimNome.Trim()))).AsNoTracking()
                            .ToListAsync();
                        mancList = mancebo;
                    }
                    else
                    {
                        var mancebo = await (await _manceboRepository.Consultar(n => n.Nome.Contains(nimNome))).AsNoTracking()
                            .ToListAsync();
                        mancList = mancebo;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(rol) && rol.Trim() == "Utilizador Normal".Trim() || rol.Trim() == "Chefe da Repartição".Trim())
                    {
                        var mancebo = await (await _manceboRepository.Consultar(qc => qc.Qcriou.Equals(login) && qc.Qcdatahora.Date.Equals(dia.Date))).OrderBy(qc => qc.Nim).ToListAsync();
                        mancList = mancebo;
                    }
                }

                var manceboList = await ManceboList(mancList);
                var manceboListFinal=await ManceboSituacao(manceboList);
                return manceboListFinal;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        //private async Task<List<ManceboDto>> ManceboSituacao(List<ManceboDto> manceboList)
        //{
        //    foreach (var manc in manceboList)
        //    {
        //        manc.DataProntoClassificar = manc.Qcdatahora.ToString("dd-MM-yyyy");
        //        manc.DataConvocacaoPcs = await DataConvocacaoPcs(manc.Nim);
        //        if (string.Equals(manc.Situacao?.Trim(), "Recruta Incorporado", StringComparison.OrdinalIgnoreCase))
        //        {
        //            manc.DataRecrutaIncorporado = Convert.ToDateTime(manc.Anoincorp).ToString("dd-MM-yyyy");
        //        }


        //    }
        //    return manceboList;
        //}

        private async Task<List<ManceboDto>> ManceboSituacao(List<ManceboDto> manceboList)
        {
            // Obter todos os NIMs que vamos precisar
            var nimList = manceboList.Select(m => m.Nim).ToList();

            // Carregar todas as convocações de uma vez
            var convocacoesDict = await CarregarConvocacaoPcsAsync(nimList);

            foreach (var manc in manceboList)
            {
                manc.DataProntoClassificar = manc.Qcdatahora.ToString("dd-MM-yyyy");

                // Usar o dicionário em vez de query
                if (convocacoesDict.TryGetValue(manc.Nim, out var dataConvocacao))
                {
                    manc.DataConvocacaoPcs = dataConvocacao.ToString("dd-MM-yyyy");
                }

                if (string.Equals(manc.Situacao?.Trim(), "Recruta Incorporado", StringComparison.OrdinalIgnoreCase))
                {
                    manc.DataRecrutaIncorporado = Convert.ToDateTime(manc.Anoincorp)
                        .ToString("dd-MM-yyyy");
                }
            }

            return manceboList;
        }


        private async Task<string> DataConvocacaoPcs(long nim)
        {
            var dataConvocacaoPcs=string.Empty;
            var pcs = await(await _picRepository.Consultar(n => n.Nim.Equals(Convert.ToInt64(nim)))).FirstOrDefaultAsync();
            if (pcs != null)
            {
                dataConvocacaoPcs = pcs.Qcdatahora.ToString("dd-MM-yyyy");
                
            }
            return dataConvocacaoPcs;
        }

        //private async Task<Dictionary<long, DateTime>> CarregarConvocacaoPcsAsync(IEnumerable<long> nims)
        //{
        //    var nimList = nims.Distinct().ToList();

        //    var pcsList = await (await _picRepository.Consultar(p => nimList.Contains(p.Nim)))
        //        .AsNoTracking()
        //        .ToListAsync();

        //    return pcsList.ToDictionary(p => p.Nim, p => p.Qcdatahora);
        //}

        private async Task<Dictionary<long, DateTime>> CarregarConvocacaoPcsAsync(IEnumerable<long> nims)
        {
            try
            {
                var nimList = nims.Distinct().ToList();
                const int batchSize = 2000; // por exemplo, 2000 NIMs por batch
                var pcsList = new List<Pic>();

                for (int i = 0; i < nimList.Count; i += batchSize)
                {
                    var batch = nimList.Skip(i).Take(batchSize).ToList();

                    var partial = await (await _picRepository
                            .Consultar(p => batch.Contains(p.Nim)))
                        .AsNoTracking()
                        .ToListAsync();

                    pcsList.AddRange(partial);
                }
                //Listar nim duplicadas na tabela pics
                //var duplicates = pcsList
                //    .GroupBy(p => p.Nim)
                //    .Where(g => g.Count() > 1)
                //    .Select(g => new { Nim = g.Key, Count = g.Count(), Dates = g.Select(x => x.Qcdatahora).ToList() })
                //    .ToList();
                
                var resultadoDictionary = pcsList
                    .GroupBy(p => p.Nim)  // agrupa por NIM
                    .Select(g => g.OrderByDescending(x => x.Qcdatahora).First()) // pega o primeiro de cada grupo por data
                    .ToDictionary(p => p.Nim, p => p.Qcdatahora); // cria o dicionário


                return resultadoDictionary;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }


        //private async Task<List<ManceboDto>> ManceboList(List<Mancebo> mancebo)
        //{
        //    try
        //    {
        //        var mancchavesList = mancebo.Select(m => m.Mancchave).Distinct().ToList();

        //        var mancdocs =
        //            await (await _mancdocRepository.Consultar(d => mancchavesList.Contains(d.Mancchave))).AsNoTracking()
        //                .ToListAsync();
        //        var formacs =
        //            await (await _formacRepository.Consultar(d => mancchavesList.Contains(d.Mancchave))).AsNoTracking()
        //                .ToListAsync();
        //        var manclinguas =
        //            await (await _manclinguaRepository.Consultar(d => mancchavesList.Contains(d.Mancchave))).AsNoTracking()
        //                .ToListAsync();
        //        var mancfams =
        //            await (await _mancfamRepository.Consultar(d => mancchavesList.Contains(d.Mancchave))).AsNoTracking()
        //                .ToListAsync();

        //        var mancdocDict = mancdocs.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
        //        var formacDict = formacs.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
        //        var manclinguaDict = manclinguas.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
        //        var mancfamDict = mancfams.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());

        //        var manceboList = _mapper.Map<List<Mancebo>, List<ManceboDto>>(mancebo);

        //        foreach (var manceboDto in manceboList)
        //        {
        //            if (manceboDto != null)
        //            {
        //                manceboDto.Mancdoc =
        //                    _mapper.Map<List<Mancdoc>, List<MancdocDto>>(
        //                        mancdocDict.GetValueOrDefault(manceboDto.Mancchave) ?? new List<Mancdoc>());
        //                manceboDto.Formac =
        //                    _mapper.Map<List<Formac>, List<FormacDto>>(
        //                        formacDict.GetValueOrDefault(manceboDto.Mancchave) ?? new List<Formac>());
        //                manceboDto.Manclingua = _mapper.Map<List<Manclingua>, List<ManclinguaDto>>(
        //                    manclinguaDict.GetValueOrDefault(manceboDto.Mancchave) ?? new List<Manclingua>());
        //                manceboDto.Mancfam =
        //                    _mapper.Map<List<Mancfam>, List<MancfamDto>>(
        //                        mancfamDict.GetValueOrDefault(manceboDto.Mancchave) ?? new List<Mancfam>());
        //            }
        //        }

        //        return manceboList;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new TaskCanceledException(ex.Message);
        //    }
        //}


        private async Task<List<ManceboDto>> ManceboList(List<Mancebo> mancebo)
        {
            try
            {
                var mancchavesList = mancebo.Select(m => m.Mancchave).Distinct().ToList();
                const int batchSize = 500;

                var mancdocs = new List<Mancdoc>();
                var formacs = new List<Formac>();
                var manclinguas = new List<Manclingua>();
                var mancfams = new List<Mancfam>();

                // Divide em batches
                for (int i = 0; i < mancchavesList.Count; i += batchSize)
                {
                    var batch = mancchavesList.Skip(i).Take(batchSize).ToList();

                    mancdocs.AddRange(await (await _mancdocRepository
                        .Consultar(d => batch.Contains(d.Mancchave)))
                        .AsNoTracking()
                        .ToListAsync());

                    formacs.AddRange(await (await _formacRepository
                        .Consultar(d => batch.Contains(d.Mancchave)))
                        .AsNoTracking()
                        .ToListAsync());

                    manclinguas.AddRange(await (await _manclinguaRepository
                        .Consultar(d => batch.Contains(d.Mancchave)))
                        .AsNoTracking()
                        .ToListAsync());

                    mancfams.AddRange(await (await _mancfamRepository
                        .Consultar(d => batch.Contains(d.Mancchave)))
                        .AsNoTracking()
                        .ToListAsync());
                }

                // Agrupamentos em dicionários
                var mancdocDict = mancdocs.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
                var formacDict = formacs.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
                var manclinguaDict = manclinguas.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());
                var mancfamDict = mancfams.GroupBy(d => d.Mancchave).ToDictionary(g => g.Key, g => g.ToList());

                // Mapear Mancebo -> ManceboDto
                var manceboList = _mapper.Map<List<Mancebo>, List<ManceboDto>>(mancebo);

                foreach (var manceboDto in manceboList)
                {
                    if (manceboDto != null)
                    {
                        manceboDto.Mancdoc = _mapper.Map<List<Mancdoc>, List<MancdocDto>>(
                            mancdocDict.GetValueOrDefault(manceboDto.Mancchave) ?? new List<Mancdoc>());
                        manceboDto.Formac = _mapper.Map<List<Formac>, List<FormacDto>>(
                            formacDict.GetValueOrDefault(manceboDto.Mancchave) ?? new List<Formac>());
                        manceboDto.Manclingua = _mapper.Map<List<Manclingua>, List<ManclinguaDto>>(
                            manclinguaDict.GetValueOrDefault(manceboDto.Mancchave) ?? new List<Manclingua>());
                        manceboDto.Mancfam = _mapper.Map<List<Mancfam>, List<MancfamDto>>(
                            mancfamDict.GetValueOrDefault(manceboDto.Mancchave) ?? new List<Mancfam>());
                    }
                }

                return manceboList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }


        public async Task<List<ManceboDto>> GetRecrutaIncoporados(string nimNome, string cprm)
        {
            try
            {
                var mancList = new List<Mancebo>();

                if (!string.IsNullOrEmpty(nimNome))
                {
                    if (CheckIntOrString(nimNome))
                    {
                        var mancebo = await (await _manceboRepository.Consultar(n => n.Nim.Equals(Convert.ToInt64(nimNome)) && n.Situacao.ToLower().Trim().Equals("Recruta Incorporado".ToLower().Trim())))
                            .ToListAsync();
                        mancList = mancebo;
                    }
                    else if (IsBi(nimNome))
                    {
                        var mancebo = await (await _manceboRepository.Consultar(b => b.Bi.Trim().Equals(nimNome.Trim()) && b.Situacao.ToLower().Trim().Equals("Recruta Incorporado".ToLower().Trim()))).OrderBy(n => n.Nim).ToListAsync();
                        mancList = mancebo;
                    }
                    else
                    {
                        var mancebo = await (await _manceboRepository.Consultar(n => n.Nome.Trim().Contains(nimNome.Trim()) && n.Situacao.Trim().Equals("Recruta Incorporado".Trim()))).OrderBy(x => x.Nim).ToListAsync();
                        mancList = mancebo;
                    }
                }
                else
                {
                    var mancebo = await (await _manceboRepository.Consultar(n => n.Cprm.Trim().Equals(cprm.Trim()) && n.Situacao.Trim().Equals("Recruta Incorporado".Trim()))).OrderBy(n => n.Nim).ToListAsync();
                    mancList = mancebo;
                }

                var manceboList = await ManceboList(mancList);
                return manceboList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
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

        public bool IsBi(string value)
        {
            return Regex.IsMatch(value.Trim(), @"^\d{12}[A-Za-z]$");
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
            if (bi.Length == 13)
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




        public async Task<List<ManceboDto>> ControlarFirmPcsIntroduzida(string prov, string dist, string pad, string localid, string situacao,
            DateTime? dataInicio, DateTime? dataFim)
        {

            try
            {
                #region Query

                var query = (await _manceboRepository.Consultar()).AsNoTracking();
                if (!string.IsNullOrEmpty(prov))
                {
                    query = query.Where(m => m.Cprm.Equals(prov.Trim()));
                }

                if (!string.IsNullOrEmpty(dist))
                {
                    query = query.Where(m => m.Prdist.Equals(dist.Trim()));
                }

                if (!string.IsNullOrEmpty(pad))
                {
                    query = query.Where(m => m.Prpadm.Equals(pad.Trim()));
                }

                if (!string.IsNullOrEmpty(localid))
                {
                    query = query.Where(m => m.Prlocalid.Equals(localid.Trim()));
                }

                if (!string.IsNullOrEmpty(situacao))
                {
                    query = query.Where(m => m.Situacao.Equals(situacao.Trim()));
                }

                if (dataInicio.HasValue && dataFim.HasValue)
                {
                    query = query.Where(m => m.Qcdatahora >= dataInicio.Value && m.Qcdatahora <= dataFim.Value);
                }
                query = query.OrderBy(m => m.Nome);

                var result = await query.ToListAsync();
                var manceboDto = _mapper.Map<List<Mancebo>, List<ManceboDto>>(result);

                return manceboDto;

                #endregion
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

        }


        public async Task<List<ManceboDto>> GetMarcarCompilidoRefratario(string prov, string tipoSituacao, DateTime? dataInicio, DateTime? dataFim)
        {
            try
            {
                #region Query

                var mancQry = (await _manceboRepository.Consultar()).AsNoTracking();
                var picQry = (await _picRepository.Consultar()).AsNoTracking();
                if (!string.IsNullOrEmpty(prov))
                {
                    mancQry = mancQry.Where(m => m.Cprm.Equals(prov.Trim()));
                }

                if (!string.IsNullOrEmpty(tipoSituacao))
                {
                    mancQry = mancQry.Where(m => m.Situacao.Equals(tipoSituacao.Trim()));
                }

                if (!string.IsNullOrEmpty(tipoSituacao))
                {
                    if (tipoSituacao.Equals("Conscrito"))
                    {
                        picQry = picQry.Where(m => !m.Centro);
                    }
                    else if (tipoSituacao.Equals("Alistado"))
                    {
                        picQry = picQry.Where(m => m.Centro);
                    }
                }


                if (dataInicio.HasValue && dataFim.HasValue && tipoSituacao == "Alistado".Trim())
                {
                    var inicio = dataInicio.Value.Date;
                    var fim = dataFim.Value.Date;
                    mancQry = mancQry.Where(p => p.Anoincorp.Date >= inicio && p.Anoincorp.Date <= fim);
                }
                else if (dataInicio.HasValue && dataFim.HasValue && tipoSituacao == "Conscrito".Trim())
                {
                    var inicio = dataInicio.Value.Date;
                    var fim = dataFim.Value.Date;
                    picQry = picQry.Where(p => p.Qcdatahora.Date >= inicio && p.Qcdatahora.Date <= fim);
                }

                var queryFinal = mancQry.Join(picQry, m => m.Mancchave,
                p => p.Mancchave,
                (m, p) => new { Mancebo = m, Pics = p }
            );
                var orderedResult = queryFinal.OrderBy(x => x.Mancebo.Nome).ToList();
                var manceboDto = _mapper.Map<List<Mancebo>, List<ManceboDto>>(orderedResult.Select(x => x.Mancebo).ToList());

                return manceboDto;


                #endregion
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<ManceboDto>> MarcarCompilidoRefratarios(string prov, string tipoSituacao, DateTime? dataInicio, DateTime? dataFim)
        {
            try
            {
                #region Qry

                var mancQry = (await _manceboRepository.Consultar()).AsNoTracking();
                var picQry = (await _picRepository.Consultar()).AsNoTracking();
                if (!string.IsNullOrEmpty(prov))
                {
                    mancQry = mancQry.Where(m => m.Cprm.Equals(prov.Trim()));
                }

                if (!string.IsNullOrEmpty(tipoSituacao))
                {
                    mancQry = mancQry.Where(m => m.Situacao.Equals(tipoSituacao.Trim()));
                }

                if (!string.IsNullOrEmpty(tipoSituacao))
                {
                    if (tipoSituacao.Equals("Conscrito"))
                    {
                        picQry = picQry.Where(m => !m.Centro);
                    }
                    else if (tipoSituacao.Equals("Alistado"))
                    {
                        picQry = picQry.Where(m => m.Centro);
                    }
                }


                if (dataInicio.HasValue && dataFim.HasValue && tipoSituacao == "Alistado".Trim())
                {
                    DateTime inicio = dataInicio.Value.Date;
                    DateTime fim = dataFim.Value.Date;
                    mancQry = mancQry.Where(p => p.Anoincorp.Date >= inicio && p.Anoincorp.Date <= fim);
                }
                else if (dataInicio.HasValue && dataFim.HasValue && tipoSituacao == "Conscrito".Trim())
                {
                    DateTime inicio = dataInicio.Value.Date;
                    DateTime fim = dataFim.Value.Date;
                    picQry = picQry.Where(p => p.Qcdatahora.Date >= inicio && p.Qcdatahora.Date <= fim);
                }
                var queryFinal = mancQry.Join(picQry, m => m.Mancchave,
                    p => p.Mancchave,
                    (m, p) => new { Mancebo = m, Pics = p }
                );

                var orderedResult = queryFinal.OrderBy(x => x.Mancebo.Nome).ToList();
                var manceboList = _mapper.Map<List<Mancebo>, List<ManceboDto>>(orderedResult.Select(x => x.Mancebo).ToList());
                var listaMancebo = await MarcarCompilidoRefratario(manceboList, tipoSituacao);
                return listaMancebo;

                #endregion

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }



        private async Task<List<ManceboDto>> MarcarCompilidoRefratario(List<ManceboDto> manceboList, string situacao)
        {
            #region Marcar

            var tiposituacao = string.Empty;
            if (situacao.Trim() == "Conscrito".Trim())
            {
                tiposituacao = "Compelido".Trim();
                foreach (var mancebo in manceboList)
                {
                    mancebo.Situacao = tiposituacao.Trim();
                    var result = await Editar(mancebo);
                }
            }
            else if (situacao.Trim() == "Alistado".Trim())
            {
                tiposituacao = "Refratario".Trim();
                foreach (var mancebo in manceboList)
                {
                    mancebo.Situacao = tiposituacao.Trim();
                    var result = await Editar(mancebo);
                }
            }


            return manceboList;

            #endregion
        }



        public async Task<ManceboDto> Criar(ManceboDto modelo)
        {
            try
            {
                if (modelo.Mancdoc != null && modelo.Mancdoc.Count > 0)
                {
                    var manceboModelo = new Mancebo();
                    var model = await GetModelMancebo(modelo);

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
                    var codCprm = await GetCodcprmAsync(modelo);
                    var nim = await GetNim(codCprm, modelo.Datanasc);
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
                throw new TaskCanceledException(ex.Message);
            }
        }

        private async Task<bool> CheckBiExiste(string bino)
        {
            var query = await _manceboRepository.Consultar(x => x.Bi.Equals(bino.Trim()));
            var mancQry = await query.AnyAsync();
            return mancQry;
        }

        private async Task<bool> CheckTalao(string talao)
        {
            var query = await _manceboRepository.Consultar(x => x.Talao.Equals(talao.Trim()));
            var mancQry = await query.AnyAsync();
            return mancQry;
        }

        private async Task<bool> CheckCedulaPessoal(string cedulapessoal)
        {
            var query = await _manceboRepository.Consultar(x => x.CeduloPessoal.Equals(cedulapessoal.Trim()));
            var mancQry = await query.AnyAsync();
            return mancQry;
        }

        private async Task<string> GetCodcprmAsync(ManceboDto model)
        {
            var codcprm = string.Empty;
            if (!string.IsNullOrEmpty(model.Cprm))
            {
                var qry = await _unidadeRepository.Consultar(x => x.Descricao.Equals(model.Cprm!.Trim()) && x.Tipo.Equals(0));
                var unidade = await qry.FirstOrDefaultAsync();
                return unidade.Codunid.ToString(CultureInfo.InvariantCulture);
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
                var model = await GetModelMancebo(modelo);

                model.Nim = await ActualizarNim(modelo);
                model.Qalterou = modelo.Qalterou;
                model.Qadatahora = DateTime.Now;
                var manceboModelo = _mapper.Map<Mancebo>(model);
                var manceboEncontrado = await _manceboRepository.Obter(u => u.Mancchave == modelo.Mancchave);
                //if (ValidarDataNasc(manceboEncontrado.Datanasc, modelo.Nome))
                //{
                //    model.Datanasc = manceboEncontrado.Datanasc;
                //}
                if (ValidarDataNasc(modelo.Datanasc, modelo.Nome))
                {
                    model.Datanasc = modelo.Datanasc;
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
                                    if (!string.IsNullOrEmpty(mancdoc.Mancdocchave) && mancdocEncontrado != null)
                                    {
                                        mancdocEncontrado.Coddoc = mancdoc.Coddoc;
                                        mancdocEncontrado.Mancchave = manceboEncontrado.Mancchave;
                                        mancdocEncontrado.Tipodoc = mancdoc.Tipodoc;
                                        mancdocEncontrado.Descricao = mancdoc.Descricao;
                                        mancdocEncontrado.Numdoc = mancdoc.Numdoc;
                                        mancdocEncontrado.Dataemis = mancdoc.Dataemis < new DateTime(1753, 1, 1) ? new DateTime(1753, 1, 1) : mancdoc.Dataemis;
                                        mancdocEncontrado.Datavalid = mancdoc.Datavalid < new DateTime(1753, 1, 1) ? new DateTime(1753, 1, 1) : mancdoc.Datavalid;
                                        mancdocEncontrado.Localemis = !string.IsNullOrEmpty(mancdoc.Localemis) ? mancdoc.Localemis : "";

                                        mancdocEncontrado.Classe = mancdoc.Classe;
                                        //mancdocEncontrado.Mancdocchave = mancdoc.Mancdocchave;
                                        mancdocEncontrado.TipoCartaConducao = mancdoc.TipoCartaConducao;
                                        bool respostaMancdoc = await _mancdocRepository.Editar(mancdocEncontrado);
                                        if (respostaMancdoc)
                                        {

                                        }

                                    }
                                    else if (mancdocEncontrado == null)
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
                                    if (!string.IsNullOrEmpty(formac.Formacchave) && formacEncontrado != null)
                                    {
                                        formacEncontrado.Codformac = formac.Codformac;
                                        //formacEncontrado.Formacchave = formac.Formacchave;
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
                                    else if (formacEncontrado == null)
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
                                    if (!string.IsNullOrEmpty(manclingua.Manclinguastamp) && manclinguaEncontrado != null)
                                    {
                                        manclinguaEncontrado.Lingua = manclingua.Lingua;
                                        manclinguaEncontrado.Fala = manclingua.Fala;
                                        manclinguaEncontrado.Leitura = manclingua.Leitura;
                                        manclinguaEncontrado.Escrita = manclingua.Escrita;
                                        manclinguaEncontrado.Comp = manclingua.Comp;
                                        manclinguaEncontrado.Materna = manclingua.Materna;
                                        //manclinguaEncontrado.Manclinguastamp = manclingua.Manclinguastamp;
                                        manclinguaEncontrado.Mancchave = manceboEncontrado.Mancchave;
                                        bool respostaManclingua = await _manclinguaRepository.Editar(manclinguaEncontrado);
                                        if (respostaManclingua)
                                        {

                                        }
                                    }
                                    else if (manclinguaEncontrado == null)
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
                                    if (!string.IsNullOrEmpty(mancfam.Mancfamchave) && mancfamEncontrado != null)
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
                                        //mancfamEncontrado.Mancfamchave = mancfam.Mancfamchave;
                                        mancfamEncontrado.Contact = mancfam.Contact;
                                        bool respostaMancfam = await _mancfamRepository.Editar(mancfamEncontrado);
                                        if (respostaMancfam)
                                        {

                                        }
                                    }
                                    else if (mancfamEncontrado == null)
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
                throw new TaskCanceledException(ex.Message);
            }
        }

        private async Task<long> ActualizarNim(ManceboDto modelo)
        {
            var manceboEncontrado = await _manceboRepository.Consultar(u => u.Mancchave == modelo.Mancchave);
            var mancebo =await manceboEncontrado.FirstOrDefaultAsync();
            
            if (mancebo.Datanasc.Date == modelo.Datanasc.Date)
            {
                return modelo.Nim;
            }
            else
            {
                var codCprm = await GetCodcprmAsync(modelo);
                return await GetNim(codCprm, modelo.Datanasc);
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
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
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
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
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
                var codprov = (await _provService.GetProvByChave(manceboConvocacao.Recprovchave.Trim()))?.Codprov ?? 0;
                condicao = $"codprprov = {codprov} ";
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

            if (manceboConvocacao.IntervaloAnos && manceboConvocacao.DataNascInicio != "undefined" && manceboConvocacao.DataNascFim != "undefined")
            {
                condicao = condicao + $" and year(datanasc) >={manceboConvocacao.DataNascInicio} and year(datanasc) <={manceboConvocacao.DataNascFim}";
            }
            else if (manceboConvocacao.DataNascInicio != "undefined")
            {
                condicao = condicao + $" and year(datanasc) ={manceboConvocacao.DataNascInicio}";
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




        public async Task<string> ConvocarManceboPcs(string prprov, string prdist, string prpadm, string prlocalid, string tipoconvocacao, DateTime dataApresentacao, string especialidade, string sessao, List<ManceboDto> mancebolist)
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
                            pic.Nim = manceboDto.Nim;
                            pic.Nome = manceboDto.Nome;
                            pic.Centro = false;
                            pic.TipoConvocacao = tipoconvocacao;
                            pic.Datapres = dataApresentacao;
                            pic.PassouPcs = false;
                            pic.Especialdad = especialidade;


                            var manc = await GetManceboConvoc(manceboDto);
                            pic.Mancchave = manc.Mancchave;

                            pic.Prprov = prprov;
                            pic.Codprprov = (await _provService.GetProvDesc(prprov))?.Codprov ?? 0;

                            if (!string.IsNullOrEmpty(prdist))
                            {
                                pic.Prdist = prdist;
                                pic.Codprdist = _distritoService.GetDistDesc(prdist).Coddist;
                            }
                            else if (!string.IsNullOrEmpty(manc.Prdist))
                            {
                                pic.Prdist = manc.Prdist;
                                pic.Codprdist = _distritoService.GetDistDesc(manc.Prdist).Coddist;
                            }

                            if (!string.IsNullOrEmpty(prpadm))
                            {
                                var pad = await _padService.GetPadDesc(prpadm);
                                pic.Prpadm = prpadm;
                                pic.Codprpadm = pad.Codpad;
                            }
                            else if (!string.IsNullOrEmpty(manc.Prpadm))
                            {
                                pic.Prpadm = manc.Prpadm;
                                var pad = await _padService.GetPadDesc(prpadm);
                                pic.Codprpadm = pad.Codpad;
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
                            else if (!string.IsNullOrEmpty(manc.Prlocalid))
                            {
                                pic.Prlocalid = manc.Prlocalid;
                                pic.Codprlocalid = _localidService.GetLocalidDesc(manc.Prlocalid).Codlocalid;
                            }
                            else
                            {
                                pic.Prlocalid = string.Empty;
                            }

                            var result = await _picRepository.Criar(pic);
                            if (result != null)
                            {
                                var manceboEncontrado = await _manceboRepository.Obter(u => u.Mancchave == manc.Mancchave);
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

        private async Task<ManceboDto> GetManceboConvoc(ManceboDto manceboDto)
        {
            var mancDto = new ManceboDto();
            var query = (await _manceboRepository.Consultar(x => x.Nim.Equals(manceboDto.Nim))).AsNoTracking();
            var manc = query.FirstOrDefault();
            if (manc != null)
            {
                mancDto = _mapper.Map<Mancebo, ManceboDto>(manc);
            }
            return mancDto;

        }

        public async Task<ManceboDto> GetConvocacaoDirectaPcs(string nimNome)
        {
            ManceboDto manceboDto;
            try
            {
                var query = (await _manceboRepository.Consultar()).AsNoTracking();
                if (!string.IsNullOrEmpty(nimNome))
                {
                    query = CheckInt(nimNome) ? query.Where(m => m.Nim.Equals(Convert.ToInt64(nimNome))) : query.Where(m => m.Nome.Contains(nimNome.Trim()));


                    var situacao = new List<string> { "Pronto a Classificar", "Conscrito" };
                    query = query.Where(m => situacao.Contains(m.Situacao.Trim()));
                    var manc = await query.FirstOrDefaultAsync();
                    manceboDto = _mapper.Map<Mancebo, ManceboDto>(manc);
                    return manceboDto;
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

        public async Task<string> ConvocacaoDirectaManceboPcs(string tipoconvocacao, DateTime dataApresentacao, string especialidade, string sessao, ManceboDto mancebo)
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
                                            var codprov = (await _provService.GetProvDesc(mancebo.Prprov))?.Codprov ?? 0;
                                            pic.Codprprov = codprov;

                                            pic.Cprm = mancebo.Cprm;
                                            pic.Prdist = mancebo.Prdist;
                                            var distrito = _distritoService.GetDistDesc(mancebo.Prdist);
                                            pic.Codprdist = distrito != null ? distrito.Coddist : 0;
                                            pic.Prpadm = mancebo.Prpadm;
                                            var pad = await _padService.GetPadDesc(mancebo.Prpadm);
                                            pic.Codprpadm = pad != null ? pad.Codpad : 0;
                                            pic.Prlocalid = mancebo.Prlocalid;
                                            var localid = _localidService.GetLocalidDesc(mancebo.Prlocalid);
                                            pic.Codprlocalid = localid != null ? localid.Codlocalid : 0;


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

        public async Task<List<ConvocacaoIncorpDto>> GetConvocacaoManceboIncorporacao(string prprov, string prdist, string prpadm, string prlocalid, string dataNascInicio,
            string dataNascFim, bool intervaloAnos, string nivelAcademico, string especialidade, string dataRealizPcsInicio,
            string dataRealizPcsFim, bool intervaloData)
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
                cond = cond + $" and year(datanasc) >={dataNascInicio} and year(datanasc) <={dataNascFim}";
            }
            else
            {
                cond = cond + $" and year(datanasc) ={dataNascInicio}";
            }

            if (intervaloData)
            {
                if (!string.IsNullOrEmpty(dataRealizPcsInicio) && !string.IsNullOrEmpty(dataRealizPcsFim))
                {
                    var dataRealizPcsIn = Convert.ToDateTime(dataRealizPcsInicio);
                    var dataRealizPcsFi = Convert.ToDateTime(dataRealizPcsFim);

                    cond = cond + $" and convert(datetime, convert(varchar(10), dataReal, 102)) >= convert(datetime,'{dataRealizPcsIn:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), dataReal, 102)) <= convert(datetime,'{dataRealizPcsFi:yyyy/MM/dd}')";
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(dataRealizPcsInicio))
                {
                    var dataRealizPcsIn = Convert.ToDateTime(dataRealizPcsInicio);
                    cond = cond + $" and convert(datetime, convert(varchar(10), dataReal, 102)) = convert(datetime,'{dataRealizPcsIn:yyyy/MM/dd}')";
                }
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
            if (resultDt.Rows.Count > 0)
            {
                var picDtoList = GetConvocacaoIncorpMancebo(resultDt);
                return picDtoList;
            }
            else
            {
                return null;
            }
        }

        public async Task<string> ConvocacaoIncorporacaoMancebo(string especialidade, string destino, string cib, string turno, string sessao, List<PicDto> picList)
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
                            if (!string.IsNullOrEmpty(especialidade))
                            {
                                picEncontrado.Especialdad = especialidade;
                            }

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
                var query = (await _manceboRepository.Consultar()).AsNoTracking();
                if (!string.IsNullOrEmpty(nimNome))
                {
                    query = CheckInt(nimNome) ? query.Where(m => m.Nim.Equals(Convert.ToInt64(nimNome))) : query.Where(m => m.Nome.Contains(nimNome.Trim()));
                    var situacao = new List<string> { "Pronto a Incorporar", "Alistado" };
                    query = query.Where(m => situacao.Contains(m.Situacao.Trim()));
                    var manc = await query.FirstOrDefaultAsync();
                    manceboDto = _mapper.Map<Mancebo, ManceboDto>(manc);
                    return manceboDto;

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
                            if (!string.IsNullOrEmpty(especialidade))
                            {
                                picEncontrado.Especialdad = especialidade;
                            }

                            picEncontrado.Qalterou = sessao;
                            picEncontrado.Qadatahora = DateTime.Now;
                            var resultPic = await _picRepository.Editar(picEncontrado);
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

        public async Task<string> CancelarMancConvocadoPcs(long nim, string sessao)
        {
            try
            {
                using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        var picEncontrado = await _picRepository.Obter(u => u.Nim == nim);
                        if (!string.IsNullOrEmpty(picEncontrado.Nome))
                        {
                            var resultPic = await _picRepository.Eliminar(picEncontrado);
                            if (resultPic)
                            {
                                var manceboEncontrado = await _manceboRepository.Obter(u => u.Nim == nim);
                                manceboEncontrado.Situacao = "Pronto a Classificar";
                                var manceboModelo = _mapper.Map<Mancebo>(manceboEncontrado);
                                await _manceboRepository.Editar(manceboModelo);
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

                return "Mancebo cancelado com sucesso";
            }
            catch (Exception ex)
            {
                var error = ex.Message;
                return "Não foi possivel cancelar mancebos.";
            }
        }

        public async Task<string> CancelarMancConvocadoIncorp(long nim, string sessao)
        {
            try
            {
                using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        var picEncontrado = await _picRepository.Obter(u => u.Nim == nim);
                        if (picEncontrado.Centro)
                        {
                            picEncontrado.Centro = false;
                            picEncontrado.Especialdad = "";
                            picEncontrado.Qalterou = sessao;
                            picEncontrado.Qadatahora = DateTime.Now;
                            var resultPic = await _picRepository.Editar(picEncontrado);
                            if (resultPic)
                            {
                                var manceboEncontrado = await _manceboRepository.Obter(u => u.Nim == nim);
                                manceboEncontrado.Situacao = "Pronto a Incorporar";
                                manceboEncontrado.Anoincorp = new DateTime(1990, 1, 1);
                                manceboEncontrado.Turno = "";
                                manceboEncontrado.Cibm = "";
                                manceboEncontrado.Destino = "";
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
                return "Mancebo cancelado com sucesso";
            }

            catch (Exception ex)
            {
                var error = ex.Message;
                return "Não foi possivel cancelar mancebos.";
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
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<string> IncorporarMancebo(string situacao, DateTime anoincorp, string centronstrucaobasica, string sessao, ManceboDto mancebo)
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

        public async Task<List<ManceboDto>> GetManceboOcorrencia(string tipoocorrencia, string dataOcorrencia)
        {
            //var ano = DateTime.Now.ToString("yyyy-MM-dd");
            var qry = $"select mancebo.nim,mancebo.nome,ocorrencias.mancchave from mancebo join ocorrencias on mancebo.mancchave=ocorrencias.mancchave where ocorrencias.datainicio<='{dataOcorrencia}' and ocorrencias.descricao='{tipoocorrencia.Trim()}'";
            var ocorrenciaDt = await _manceboRepository.GetDataTable(qry);
            var manceboDto = GetOcorrencia(ocorrenciaDt);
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
                var codprov = (await _provService.GetProvByChave(manceboConvocacao.Recprovchave.Trim()))?.Codprov ?? 0;
                condicao = $"codprprov = {codprov} ";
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

            if (manceboConvocacao.IntervaloAnos && manceboConvocacao.DataNascInicio != "undefined" && manceboConvocacao.DataNascFim != "undefined")
            {
                condicao = condicao + $" and year(datanasc) >={manceboConvocacao.DataNascInicio} and year(datanasc) <={manceboConvocacao.DataNascFim}";
            }
            else if (manceboConvocacao.DataNascInicio != "undefined")
            {
                condicao = condicao + $" and year(datanasc) ={manceboConvocacao.DataNascInicio}";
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

        public async Task<List<ManceboDto>> GetControlIncorporacao(string prov, string turno, string sexo, string nivelAcademico, string dataIncorpInicio,
            string dataIncorpFim, bool intervaloAnos, string situacao)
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

            if (intervaloAnos && dataIncorpInicio != "undefined" && !string.IsNullOrEmpty(dataIncorpInicio) && dataIncorpFim != "undefined" && !string.IsNullOrEmpty(dataIncorpFim))
            {
                cond = cond + $" and year(anoincorp) >={dataIncorpInicio} and year(anoincorp) <={dataIncorpFim}";
            }
            else if (!string.IsNullOrEmpty(dataIncorpInicio) && dataIncorpInicio != "undefined")
            {
                cond = cond + $" and year(anoincorp) ={dataIncorpInicio}";
            }

            var qry = $"select nim,nome,cprm,mancchave from mancebo where  {cond}";
            var manceboDt = await _manceboRepository.GetDataTable(qry);
            var result = GetManceboConvocadoPcs(manceboDt);
            return result;

        }

        public async Task<List<ManceboDto>> GetManceboDeclaracao(string nimNome)
        {
            try
            {

                var mancList = new List<Mancebo>();
                if (!string.IsNullOrEmpty(nimNome))
                {
                    if (CheckIntOrString(nimNome))
                    {
                        var mancebo = await (await _manceboRepository.Consultar(n => n.Nim.Equals(Convert.ToInt64(nimNome))))
                            .ToListAsync();
                        mancList = mancebo;

                    }
                    else if (IsBi(nimNome))
                    {
                        var mancebo = await (await _manceboRepository.Consultar(b => b.Bi.Trim().Equals(nimNome.Trim())))
                            .ToListAsync();
                        mancList = mancebo;
                    }
                    else
                    {
                        var mancebo = await (await _manceboRepository.Consultar(n => n.Nome.Trim().Contains(nimNome.Trim())))
                            .ToListAsync();
                        mancList = mancebo;
                    }

                }
                return _mapper.Map<List<Mancebo>, List<ManceboDto>>(mancList);

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
    }
}

        private async Task<List<ManceboDto>> GetMancDeclaracao(DataTable manceboDt)
        {
            var manclist = new List<ManceboDto>();
            foreach (var dr in manceboDt.AsEnumerable())
            {
                var manc = GetManceboDt(dr);
                manclist.Add(manc);
            }
            return manclist;
        }

        public async Task<bool> CheckNumeroDocumentos(string numdoc)
        {
            var manc = await (await _manceboRepository.Consultar(x => x.Bi.Trim().Equals(numdoc))).AnyAsync();
            var mancDoc = await (await _mancdocRepository.Consultar(m => m.Numdoc.Trim().Equals(numdoc))).AnyAsync();
            return manc || mancDoc;
        }

        public async Task<ManceboDto> GetManceb(long nim)
        {
            try
            {
                var mancebo = await (await _manceboRepository.Consultar(m => m.Nim.Equals(nim))).FirstOrDefaultAsync();
                var manceboDto = _mapper.Map<Mancebo, ManceboDto>(mancebo);
                if (mancebo != null)
                {
                    var mancdoc = await (await _mancdocRepository.Consultar(d => d.Mancchave.Trim().Equals(mancebo.Mancchave)))
                            .ToListAsync();
                    var formac = await (await _formacRepository.Consultar(d => d.Mancchave.Trim().Equals(mancebo.Mancchave)))
                        .ToListAsync();
                    var manclingua = await (await _manclinguaRepository.Consultar(d => d.Mancchave.Trim().Equals(mancebo.Mancchave)))
                        .ToListAsync();
                    var mancfam = await (await _mancfamRepository.Consultar(d => d.Mancchave.Trim().Equals(mancebo.Mancchave)))
                        .ToListAsync();
                    manceboDto.Mancdoc = _mapper.Map<List<Mancdoc>, List<MancdocDto>>(mancdoc);
                    manceboDto.Formac = _mapper.Map<List<Formac>, List<FormacDto>>(formac);
                    manceboDto.Manclingua = _mapper.Map<List<Manclingua>, List<ManclinguaDto>>(manclingua);
                    manceboDto.Mancfam = _mapper.Map<List<Mancfam>, List<MancfamDto>>(mancfam);
                }
                

                return manceboDto.Nome != null ? manceboDto : null;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<List<ManceboPcs>>> RelatorioListaMancebosProntoClassificars(string cprm, string sexo, string dataRecencInicio,
            string dataRecenFim, bool intervaloAnos)
        {
            try
            {
                #region Relatorio de Lista de Mancebos ProntoClassificar

                var manceboPcsList = new List<List<ManceboPcs>>();

                var cond = string.Empty;

                if (!string.IsNullOrEmpty(sexo))
                {
                    if (sexo == @"Masculino")
                    {
                        cond += $" and sexo='M'";
                    }
                    else if (sexo == @"Feminino")
                    {
                        cond += $" and sexo='F'";
                    }
                }

                if (intervaloAnos)
                {
                    cond += $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataRecencInicio:yyyy/MM/dd}') and convert(datetime,'{dataRecenFim:yyyy/MM/dd}')";
                }
                else
                {
                    cond += $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) = '{dataRecencInicio:yyyy/MM/dd}'";
                }

                cond += $" and cprm='{cprm.Trim()}' ORDER BY nome,prpadm";
                var qry = $"select nim,UPPER(nome) as nome,convert(varchar(10),datanasc,120) as datanasc,sexo,cprm,prprov, prdist,prpadm,prlocalid,situacao from mancebo where situacao='Pronto a Classificar' and prpadm <> ''" + cond;
                var mancDt = _manceboRepository.GetDataTable(qry).Result;

                if (mancDt.Rows.Count > 0)
                {
                    var retorno = await GetManceboProntoClassificar(mancDt);
                    manceboPcsList.Add(retorno);
                }

                return manceboPcsList;
                #endregion
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<List<ManceboPcs>>> EditalPcsPorDistrito(string prov, string dist, string postoadmin, string localid, string sexo,
            string dataApresInicio, string dataApresFim, bool intervaloAnos)
        {
            #region Edital PCS Por Distrito
            var manceboPcsList = new List<List<ManceboPcs>>();

            try
            {
                var cond = string.Empty;

                if (!string.IsNullOrEmpty(prov))
                {
                    cond += $" and pics.cprm='{prov.Trim()}'";
                }

                if (!string.IsNullOrEmpty(dist))
                {
                    cond += $" and pics.prdist='{dist.Trim()}'";
                }

                if (!string.IsNullOrEmpty(postoadmin))
                {
                    cond += $" and pics.prpadm='{postoadmin.Trim()}'";
                }

                if (!string.IsNullOrEmpty(localid))
                {
                    cond += $" and pics.prlocalid='{localid.Trim()}'";
                }

                if (!string.IsNullOrEmpty(sexo))
                {
                    if (sexo == @"Masculino")
                    {
                        cond += $" and sexo='M'";
                    }
                    else if (sexo == @"Feminino")
                    {
                        cond += $" and sexo='F'";
                    }
                }

                var periodo = string.Empty;

                if (intervaloAnos)
                {
                    periodo = $"convert(datetime, convert(varchar(10), datapres, 102)) between convert(datetime,'{dataApresInicio:yyyy/MM/dd}') and convert(datetime,'{dataApresFim:yyyy/MM/dd}')";
                }
                else if (!string.IsNullOrEmpty(dataApresInicio))
                {
                    periodo = $"convert(datetime, convert(varchar(10), datapres, 102)) = convert(datetime,'{dataApresInicio:yyyy/MM/dd}')";
                }

                var condicao = cond + $" and {periodo} ORDER BY (pics.nome)";
                var qry = $"select  centro,situacao,pics.cprm, UPPER(pics.nome) as nome,pics.nim,datanasc,datapres,pics.prpadm,mancebo.sexo,mancebo.prprov,mancebo.prdist,mancebo.prlocalid,datapres from pics join mancebo on mancebo.mancchave=pics.mancchave where centro=0 and situacao='Conscrito'" + condicao;

                var mancDt = _manceboRepository.GetDataTable(qry).Result;
                if (mancDt.Rows.Count > 0)
                {
                    var retorno = await GetManceboPcs(mancDt);
                    manceboPcsList.Add(retorno);
                }

                return manceboPcsList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

            #endregion

        }

        public async Task<List<List<ManceboPcs>>> EditalPcsProvincias(string prov, string sexo, string dataApresInicio, string dataApresFim,
            bool intervaloAnos)
        {
            #region Edital de PCS Por Provincias

            try
            {
                var cond = string.Empty;
                string qry;
                var manceboPcsList = new List<List<ManceboPcs>>();

                if (!string.IsNullOrEmpty(prov))
                {
                    if (prov.Contains("Zamb"))
                    {
                        cond += $" and pics.cprm='Zambezia'";
                    }
                    else
                    {
                        cond += $" and pics.cprm='{prov.Trim()}'";
                    }

                }

                if (!string.IsNullOrEmpty(sexo))
                {
                    if (sexo == @"Masculino")
                    {
                        cond += $" and sexo='M'";
                    }
                    else if (sexo == @"Feminino")
                    {
                        cond += $" and sexo='F'";
                    }
                }

                var periodo = string.Empty;

                if (intervaloAnos)
                {
                    periodo = $"convert(datetime, convert(varchar(10), datapres, 102)) between convert(datetime,'{dataApresInicio:yyyy/MM/dd}') and convert(datetime,'{dataApresFim:yyyy/MM/dd}')";
                }
                else if (!string.IsNullOrEmpty(dataApresInicio))
                {
                    periodo = $"convert(datetime, convert(varchar(10), datapres, 102)) = convert(datetime,'{dataApresInicio:yyyy/MM/dd}')";
                }

                if (!string.IsNullOrEmpty(prov))
                {
                    var qry1 = $"select provchave from prov where descricao='{prov.Trim()}'";
                    var provchaveDt = _provRepository.GetDataTable(qry1).Result;
                    if (provchaveDt.Rows.Count > 0)
                    {
                        for (int i = 0; i < provchaveDt.Rows.Count; i++)
                        {
                            var qry2 = $"select distchave,descricao from dist where provchave='{provchaveDt.Rows[i]["provchave"].ToString()!.Trim()}'";
                            var distritoDt = _distRepository.GetDataTable(qry2).Result;
                            if (distritoDt.Rows.Count > 0)
                            {
                                for (int k = 0; k < distritoDt.Rows.Count; k++)
                                {
                                    var dist = distritoDt.Rows[k]["distchave"].ToString()!.Trim();
                                    var qry3 = $"select padchave,pad from pad where distchave='{dist}'";
                                    var postoAdminDt = _padRepository.GetDataTable(qry3).Result;
                                    if (postoAdminDt.Rows.Count > 0)
                                    {
                                        for (int j = 0; j < postoAdminDt.Rows.Count; j++)
                                        {
                                            var condicao = cond + $" and pics.prdist='{distritoDt.Rows[k]["descricao"].ToString()!.Trim()}' and pics.prpadm='{postoAdminDt.Rows[j]["pad"].ToString()!.Trim()}' and {periodo}  ORDER BY (pics.nome)";
                                            qry = $"select  centro,situacao,pics.cprm, UPPER(pics.nome) as nome,pics.nim,datanasc,mancebo.sexo,datapres,mancebo.prprov,mancebo.prdist,mancebo.prlocalid,pics.cprm,pics.prdist,pics.prpadm from pics join mancebo on mancebo.mancchave=pics.mancchave where centro=0 and situacao='Conscrito'" + condicao;
                                            var mancDt = _manceboRepository.GetDataTable(qry).Result;
                                            if (mancDt.Rows.Count > 0)
                                            {
                                                var retorno = await GetManceboPcs(mancDt);
                                                manceboPcsList.Add(retorno);
                                            }

                                        }
                                    }
                                }
                            }
                        }
                    }
                }


                return manceboPcsList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

            #endregion
        }

        public async Task<List<List<ManceboPcs>>> RelatorioListaMancebosProntoIncorporars(string cprm, string sexo, string dataRecencInicio, string dataRecenFim,
            bool intervaloAnos)
        {
            try
            {
                #region Relatorio de Lista de Mancebos Pronto a Incorporar

                var manceboPcsList = new List<List<ManceboPcs>>();
                var cond = string.Empty;

                if (!string.IsNullOrEmpty(cprm))
                {
                    cond += $" and m.cprm='{cprm.Trim()}'";
                }

                if (!string.IsNullOrEmpty(sexo))
                {
                    if (sexo == @"Masculino")
                    {
                        cond += $" and sexo='M'";
                    }
                    else if (sexo == @"Feminino")
                    {
                        cond += $" and sexo='F'";
                    }
                }

                if (intervaloAnos)
                {
                    cond += $" and convert(datetime, convert(varchar(10), p.qcdatahora, 102)) between convert(datetime,'{dataRecencInicio:yyyy/MM/dd}') and convert(datetime,'{dataRecenFim:yyyy/MM/dd}')";
                }
                else if (!string.IsNullOrEmpty(dataRecencInicio))
                {
                    cond += $" and convert(datetime, convert(varchar(10), p.qcdatahora, 102)) = convert(datetime,'{dataRecencInicio:yyyy/MM/dd}')";
                }



                var qry = "select m.nim,UPPER(m.nome) as nome,convert(varchar(10),datanasc,120) as datanasc,niveltec,sexo,m.cprm,m.prprov, m.prdist,m.prpadm,m.prlocalid,situacao from mancebo m inner join pics p on m.mancchave=p.mancchave where situacao='Pronto a Incorporar'" + cond;

                var mancDt = _manceboRepository.GetDataTable(qry).Result;
                if (mancDt.Rows.Count > 0)
                {
                    var retorno = await GetManceboProntoIncorporar(mancDt);
                    manceboPcsList.Add(retorno);
                }
                return manceboPcsList;
                #endregion
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

        }

        public async Task<List<List<ManceboPcs>>> EditalIncorporacaoPorDistritos(string cprm, string dist, string postoadmin, string localid, string sexo,
            string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos, string turno, string nivelAcademico,
            string destino)
        {
            try
            {
                #region Edital de Incorporacao Por Distrito

                var manceboPcsList = new List<List<ManceboPcs>>();
                var cond = string.Empty;

                if (!string.IsNullOrEmpty(cprm))
                {
                    cond += $" and pics.cprm='{cprm.Trim()}'";
                }

                if (!string.IsNullOrEmpty(dist))
                {
                    cond += $" and pics.prdist='{dist.Trim()}'";
                }

                if (!string.IsNullOrEmpty(postoadmin))
                {
                    cond += $" and pics.prpadm='{postoadmin.Trim()}'";
                }

                if (!string.IsNullOrEmpty(localid))
                {
                    cond += $" and pics.prlocalid='{localid.Trim()}'";
                }

                if (!string.IsNullOrEmpty(turno))
                {
                    cond += $" and turno='{turno.Trim()}'";
                }

                if (!string.IsNullOrEmpty(sexo))
                {
                    if (sexo == @"Masculino")
                    {
                        cond += $" and sexo='M'";
                    }
                    else if (sexo == @"Feminino")
                    {
                        cond += $" and sexo='F'";
                    }
                }

                if (!string.IsNullOrEmpty(nivelAcademico))
                {
                    if (nivelAcademico.Trim() == "NIVEL BASICO".Trim())
                    {
                        cond += " and niveltec in ('5ª Classe','6ª Classe','7ª Classe','8ª Classe','9ª Classe','10ª Classe','11ª Classe')";
                    }
                    else
                    {
                        cond += $" and niveltec='{nivelAcademico.Trim()}'";
                    }
                }


                if (intervaloAnos)
                {
                    cond += $" and convert(datetime, convert(varchar(10), anoincorp, 102)) >= convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), anoincorp, 102)) <= convert(datetime,'{dataIncorpFim:yyyy/MM/dd}')";
                }
                else if (!string.IsNullOrEmpty(dataIncorpInicio))
                {
                    cond += $" and convert(datetime, convert(varchar(10), anoincorp, 102)) = convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}')";
                }

                if (!string.IsNullOrEmpty(destino))
                {
                    cond += $" and destino='{destino.Trim()}'";
                }

                var qry = $"select situacao, pics.nim,UPPER(pics.nome) as nome,pics.cprm,pics.prdist,pics.prpadm,cibm,UPPER(destino) as destino,turno,mpadm,mlocalid,morquart,morncasa,pics.especialdad from mancebo inner join pics on mancebo.mancchave=pics.mancchave where centro=1 and situacao='Alistado'" + cond;

                var mancDt = _manceboRepository.GetDataTable(qry).Result;

                if (mancDt.Rows.Count > 0)
                {
                    var retorno = await GetManceboIncorporacao(mancDt);
                    manceboPcsList.Add(retorno);
                }
                return manceboPcsList;
                #endregion
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<List<ManceboPcs>>> EditalIncorporacaoPorProvincias(string cprm, string sexo, string dataIncorpInicio, string dataIncorpFim,
            bool intervaloAnos, string turno, string nivelAcademico, string destino)
        {
            try
            {
                #region Edital de Incorporacao Por Provincia

                var manceboPcsList = new List<List<ManceboPcs>>();
                var cond = string.Empty;

                if (!string.IsNullOrEmpty(cprm))
                {
                    if (cprm.Contains("Zamb"))
                    {
                        cond += $" and pics.cprm='Zambezia'";
                    }
                    else
                    {
                        cond += $" and pics.cprm='{cprm.Trim()}'";
                    }

                }

                if (!string.IsNullOrEmpty(sexo))
                {
                    if (sexo == @"Masculino")
                    {
                        cond += $" and sexo='M'";
                    }
                    else if (sexo == @"Feminino")
                    {
                        cond += $" and sexo='F'";
                    }
                }

                if (!string.IsNullOrEmpty(nivelAcademico))
                {
                    if (nivelAcademico.Trim() == "NIVEL BASICO".Trim())
                    {
                        cond += " and niveltec in ('5ª Classe','6ª Classe','7ª Classe','8ª Classe','9ª Classe','10ª Classe','11ª Classe')";
                    }
                    else
                    {
                        cond += $" and niveltec='{nivelAcademico.Trim()}'";
                    }
                }

                if (!string.IsNullOrEmpty(turno))
                {
                    cond += $" and turno='{turno.Trim()}'";
                }

                if (!string.IsNullOrEmpty(destino))
                {
                    cond += $" and destino='{destino.Trim()}'";
                }



                var periodo = string.Empty;

                if (Convert.ToBoolean(intervaloAnos))
                {
                    periodo = $"convert(datetime, convert(varchar(10), anoincorp, 102)) >= convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), anoincorp, 102)) <= convert(datetime,'{dataIncorpFim:yyyy/MM/dd}')";
                }
                else if (!string.IsNullOrEmpty(dataIncorpInicio))
                {
                    periodo = $"convert(datetime, convert(varchar(10), anoincorp, 102)) = convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}')";
                }

                if (!string.IsNullOrEmpty(cprm))
                {
                    var qry1 = $"select provchave from prov where descricao='{cprm.Trim()}'";
                    var provchaveDt = _provRepository.GetDataTable(qry1).Result;
                    if (provchaveDt.Rows.Count > 0)
                    {
                        for (int i = 0; i < provchaveDt.Rows.Count; i++)
                        {
                            var qry2 = $"select distchave,descricao from dist where provchave='{provchaveDt.Rows[i]["provchave"].ToString()!.Trim()}'";
                            var distritoDt = _distRepository.GetDataTable(qry2).Result;
                            if (distritoDt.Rows.Count > 0)
                            {
                                for (int k = 0; k < distritoDt.Rows.Count; k++)
                                {
                                    var qry3 = $"select padchave,pad from pad where distchave='{distritoDt.Rows[k]["distchave"].ToString()!.Trim()}'";
                                    var postoAdminDt = _padRepository.GetDataTable(qry3).Result;
                                    if (postoAdminDt.Rows.Count > 0)
                                    {
                                        for (int j = 0; j < postoAdminDt.Rows.Count; j++)
                                        {
                                            string edital = "Edital de Convocacao Para Incorporação Por Província";

                                            var condicao = cond + $" and pics.prdist='{distritoDt.Rows[k]["descricao"].ToString()!.Trim()}' and pics.prpadm='{postoAdminDt.Rows[j]["pad"].ToString()!.Trim()}' and {periodo} ORDER BY (pics.nome)";
                                            var qry = $"select situacao, pics.nim,UPPER(pics.nome) as nome,pics.cprm,pics.prdist,pics.prpadm,cibm,UPPER(destino) as destino,turno,mpadm,mlocalid,morquart,morncasa,pics.especialdad from mancebo inner join pics on mancebo.mancchave=pics.mancchave where centro=1 and situacao='Alistado' {condicao}";
                                            var mancDt = _manceboRepository.GetDataTable(qry).Result;

                                            if (mancDt.Rows.Count > 0)
                                            {
                                                var retorno = await GetManceboIncorporacao(mancDt);
                                                manceboPcsList.Add(retorno);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return manceboPcsList;
                #endregion
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<List<ManceboPcs>>> EstatisticaIncorporacaoPorEspecialidade(string cprm, string dataIncorpInicio, string dataIncorpFim,
            bool intervaloAnos)
        {
            try
            {
                #region Estatistica de Incorporacao Por Especialidade

                var manceboPcsList = new List<List<ManceboPcs>>();
                var cond = string.Empty;

                if (!string.IsNullOrEmpty(cprm))
                {
                    if (cprm.Contains("Zamb"))
                    {
                        cond += $" and pics.cprm='Zambezia'";
                    }
                    else
                    {
                        cond += $" and pics.cprm='{cprm.Trim()}'";
                    }

                }

                if (Convert.ToBoolean(intervaloAnos))
                {
                    cond += $" and convert(datetime, convert(varchar(10), pics.qcdatahora, 102)) >= convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), pics.qcdatahora, 102)) <= convert(datetime,'{dataIncorpFim:yyyy/MM/dd}')";
                }
                else if (!string.IsNullOrEmpty(dataIncorpInicio))
                {
                    cond += $" and convert(datetime, convert(varchar(10), pics.qcdatahora, 102)) = convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}')";
                }

                var con = $"select pics.prprov,pics.prdist,pics.prpadm,pics.prlocalid, especialdad,iif(sexo='M',count(sexo),0) as Masculino, iif(sexo='F',count(sexo),0) as Feminino from mancebo join pics on mancebo.mancchave=pics.mancchave where centro=1 and situacao='Alistado' {cond} group by pics.prprov,pics.prdist,pics.prlocalid,pics.prpadm,especialdad,sexo";
                var qry = $"select  prprov,prdist,prpadm,prlocalid,especialdad,sum(Masculino) as Masculinos,sum(Feminino) as Femininos from({con}) as tmp group by  prprov,prdist,prlocalid,prpadm,especialdad";

                var mancDt = _manceboRepository.GetDataTable(qry).Result;
                if (mancDt.Rows.Count > 0)
                {
                    var retorno = await GetManceboEstatisticaIncorporacaoPorEspecialidade(mancDt);
                    manceboPcsList.Add(retorno);
                }

                return manceboPcsList;
                #endregion
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<List<ManceboPcs>>> RelatorioListaMancebosInaptos(string cprm, string sexo, string dataIncorpInicio, string dataIncorpFim,
            bool intervaloAnos)
        {
            try
            {
                #region Relatorio de Lista de Mancebos Inaptos

                var manceboPcsList = new List<List<ManceboPcs>>();
                var cond = string.Empty;

                if (!string.IsNullOrEmpty(cprm))
                {
                    if (cprm.Contains("Zamb"))
                    {
                        cond += $" and cprm='Zambezia'";
                    }
                    else
                    {
                        cond += $" and cprm='{cprm.Trim()}'";
                    }

                }

                if (!string.IsNullOrEmpty(sexo))
                {
                    if (cprm == @"Masculino")
                    {
                        cond += $" and sexo='M'";
                    }
                    else if (cprm == @"Feminino")
                    {
                        cond += $" and sexo='F'";
                    }
                }

                if (Convert.ToBoolean(intervaloAnos))
                {
                    cond += $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) >= convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), qcdatahora, 102)) <= convert(datetime,'{dataIncorpFim:yyyy/MM/dd}')";
                }
                else if (!string.IsNullOrEmpty(dataIncorpInicio))
                {
                    cond += $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) = convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}')";
                }

                var qry = $"select nim,UPPER(nome) as nome,convert(varchar(10),datanasc,120) as datanasc,sexo,cprm,prprov, prdist,prpadm,prlocalid,situacao,cprm from mancebo where situacao='Inapto'" + cond;

                var mancDt = _manceboRepository.GetDataTable(qry).Result;
                if (mancDt.Rows.Count > 0)
                {
                    var retorno = await GetManceboInaptos(mancDt);
                    manceboPcsList.Add(retorno);
                }

                return manceboPcsList;
                #endregion
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<ProvinciaDto>> GetMapaGraficos(string situacao, string tipoGraf, string dataInicio, string dataFim)
        {
            try
            {
                var periodo = $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')";
                List<ProvinciaDto> provList = new List<ProvinciaDto>();
                #region Mapas Estatísticos
                if (tipoGraf.Trim() == "Mapa Estatístico".Trim())
                {
                    var qry = $"select * from (select CaboDelgado=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Cabo Delgado'),CidadeMaputo=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Cidade de Maputo'),Gaza=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Gaza'),Inhambane=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Inhambane'),Manica=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Manica'),Nampula=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Nampula'),Niassa=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Niassa'),ProvinciaMaputo=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Provincia de Maputo'),Sofala=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Sofala'),Tete=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Tete'),Zambezia=(select count(*) from mancebo where situacao='{situacao.Trim()}' and {periodo} and cprm='Zambezia')) temp";
                    var responseDt = await _manceboRepository.GetDataTable(qry);
                    provList = GetProvinciaList(responseDt, "");
                }
                #endregion

                #region Mapa Estatístico de CPRM's
                if (tipoGraf.Trim() == "Mapa Estatístico Geral dos CPRM")
                {
                    var qry = $"select 'Pronto a Classificar' as descricao, * from (select 	CaboDelgado=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Cabo Delgado'), Niassa=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Niassa'),Nampula=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Nampula'),Zambezia=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Zambezia'),Tete=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Tete'),Manica=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Manica'),Sofala=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Sofala'),Inhambane=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Inhambane'),Gaza=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Gaza'),ProvinciaMaputo=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Provincia de Maputo'),CidadeMaputo=(select count(*) from mancebo where situacao='Pronto a Classificar' and {periodo} and cprm='Cidade de Maputo')) 	temp union select 'Conscritos' as descricao, * from (select CaboDelgado=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Cabo Delgado'),Niassa=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Niassa'),Nampula=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Nampula'),Zambezia=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Zambezia'),Tete=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Tete'),Manica=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Manica'),Sofala=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Sofala'),Inhambane=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Inhambane'),Gaza=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Gaza'),ProvinciaMaputo=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Provincia de Maputo'),CidadeMaputo=(select count(*) from mancebo where situacao='Conscrito' and {periodo} and cprm='Cidade de Maputo')) temp union select 'Pronto a Incorporar' as descricao, * from (select CaboDelgado=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Cabo Delgado'),Niassa=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Niassa'),Nampula=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Nampula'),Zambezia=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Zambezia'),Tete=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Tete'),Manica=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Manica'),Sofala=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Sofala'),Inhambane=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Inhambane'),Gaza=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Gaza'),ProvinciaMaputo=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Provincia de Maputo'),CidadeMaputo=(select count(*) from mancebo where situacao='Pronto a Incorporar' and {periodo} and cprm='Cidade de Maputo')) temp union select 'Alistados' as descricao, * from (select 	CaboDelgado=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Cabo Delgado'), Niassa=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Niassa'),Nampula=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Nampula'),Zambezia=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Zambezia'),Tete=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Tete'),Manica=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Manica'),Sofala=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Sofala'),Inhambane=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Inhambane'),Gaza=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Gaza'),ProvinciaMaputo=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Provincia de Maputo'),CidadeMaputo=(select count(*) from mancebo where situacao='Alistado' and {periodo} and cprm='Cidade de Maputo')) 	temp union select 'Recruta Incorporado' as descricao, * from (select 	CaboDelgado=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Cabo Delgado'), Niassa=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Niassa'),Nampula=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Nampula'),Zambezia=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Zambezia'),Tete=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Tete'),Manica=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Manica'),Sofala=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Sofala'),Inhambane=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Inhambane'),Gaza=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Gaza'),ProvinciaMaputo=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Provincia de Maputo'),CidadeMaputo=(select count(*) from mancebo where situacao='Recruta Incorporado' and {periodo} and cprm='Cidade de Maputo')) temp union select 'Aguarda Classificação' as descricao, * from (select 	CaboDelgado=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Cabo Delgado'), Niassa=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Niassa'),Nampula=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Nampula'),Zambezia=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Zambezia'),Tete=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Tete'),Manica=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Manica'),Sofala=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Sofala'),Inhambane=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Inhambane'),Gaza=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Gaza'),ProvinciaMaputo=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Provincia de Maputo'),CidadeMaputo=(select count(*) from mancebo where situacao='Aguarda Classificação' and {periodo} and cprm='Cidade de Maputo')) 	temp union select 'Inaptos' as descricao, * from (select CaboDelgado=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Cabo Delgado'),Niassa=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Niassa'),Nampula=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Nampula'),Zambezia=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Zambezia'),Tete=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Tete'),Manica=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Manica'),Sofala=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Sofala'),Inhambane=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Inhambane'),Gaza=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Gaza'),ProvinciaMaputo=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Provincia de Maputo'),CidadeMaputo=(select count(*) from mancebo where situacao='Inapto' and {periodo} and cprm='Cidade de Maputo')) temp union select 'Compelido' as descricao, * from (select CaboDelgado=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Cabo Delgado'), Niassa=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Niassa'),Nampula=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Nampula'),Zambezia=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Zambezia'),Tete=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Tete'),Manica=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Manica'),Sofala=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Sofala'),Inhambane=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Inhambane'),Gaza=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Gaza'),ProvinciaMaputo=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Provincia de Maputo'),CidadeMaputo=(select count(*) from mancebo where situacao='Compelido' and {periodo} and cprm='Cidade de Maputo')) temp union select 'Refratário' as descricao, * from (select 	CaboDelgado=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Cabo Delgado'), Niassa=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Niassa'),Nampula=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Nampula'),Zambezia=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Zambezia'),Tete=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Tete'),Manica=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Manica'),Sofala=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Sofala'),Inhambane=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Inhambane'),Gaza=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Gaza'),ProvinciaMaputo=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Provincia de Maputo'),CidadeMaputo=(select count(*) from mancebo where situacao='Refratário' and {periodo} and cprm='Cidade de Maputo')) temp union select 'Reserva de Disponibilidade' as descricao, * from (select CaboDelgado=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Cabo Delgado'),Niassa=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Niassa'),Nampula=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Nampula'),Zambezia=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Zambezia'),Tete=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Tete'),Manica=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Manica'),Sofala=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Sofala'),Inhambane=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Inhambane'),Gaza=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Gaza'),ProvinciaMaputo=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Provincia de Maputo'),CidadeMaputo=(select count(*) from mancebo where situacao='Desmobilizado' and {periodo} and cprm='Cidade de Maputo')) temp";
                    var responseDt = await _manceboRepository.GetDataTable(qry);
                    provList = GetProvinciaList(responseDt, tipoGraf);
                }
                #endregion


                #region Gráfico de Barras
                if (tipoGraf.Trim() == "Gráfico de Barras".Trim())
                {
                    var qry = $"select cprm,count(*) as contador from mancebo  where situacao='{situacao.Trim()}' and {periodo} and cprm<>'' group by cprm";
                    var responseDt = await _manceboRepository.GetDataTable(qry);
                    provList = GetCprmList(responseDt);
                }
                #endregion


                #region Gráfico de Circulo
                if (tipoGraf.Trim() == @"Gráfico de Circulo".Trim())
                {
                    var qry = $"select cprm,count(*) as contador from mancebo  where situacao='{situacao.Trim()}' and {periodo} and cprm<>'' group by cprm";
                    var responseDt = await _manceboRepository.GetDataTable(qry);
                    provList = GetCprmList(responseDt);
                }
                #endregion

                return provList;
            }
            catch (Exception ex)
            {

                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<ManceboDto>> GetDesmobilizados(string prov, string dist, string postoadmin, string localid, string orgao, string unidadeOrgao,
            string dataDesmInicio, string dataDesmFim, bool intervaloAnos)
        {
            var cond = string.Empty;
            var periodo = string.Empty;

            if (!string.IsNullOrEmpty(prov))
            {
                cond = $" and cprm='{prov.Trim()}'";
            }

            if (!string.IsNullOrEmpty(dist))
            {
                cond += $" and prdist='{dist.Trim()}'";
            }

            if (!string.IsNullOrEmpty(postoadmin))
            {
                cond += $" and prpadm='{postoadmin.Trim()}'";
            }

            if (!string.IsNullOrEmpty(localid))
            {
                cond += $" and prlocalid='{localid.Trim()}'";
            }
            if (!string.IsNullOrEmpty(orgao))
            {
                cond += $" and orgaoDescricao='{orgao.Trim()}'";
            }
            if (!string.IsNullOrEmpty(unidadeOrgao))
            {
                cond += $" and unidadeDescricao='{unidadeOrgao.Trim()}'";
            }

            periodo = intervaloAnos ? $" and convert(datetime, convert(varchar(10), anodesmobilizacao, 102)) between convert(datetime,'{dataDesmInicio:yyyy/MM/dd}') and convert(datetime,'{dataDesmFim:yyyy/MM/dd}')" : $" and convert(datetime, convert(varchar(10), anodesmobilizacao, 102)) = convert(datetime,'{dataDesmInicio:yyyy/MM/dd}')";
            cond += periodo;
            var dtpInicio = Convert.ToDateTime(dataDesmInicio);
            var dtpFim = Convert.ToDateTime(dataDesmFim);
            var dataIni = dtpInicio.Year + "/" + dtpInicio.Month + "/" + dtpInicio.Day;
            var dataFi = dtpFim.Year + "/" + dtpFim.Month + "/" + dtpFim.Day;
            var qry = $"select nim,UPPER(nome) as nome,sexo,cprm,prprov, prdist,prpadm,prlocalid,situacao,orgaoDescricao,unidadeDescricao,ordemServico,convert(datetime,'{dataIni}') as anodesmobilizacaoInicio,convert(datetime,'{dataFi}') as anodesmobilizacaoFim from mancebo where situacao='Desmobilizado'" + cond + " order by nome";

            var mancs = await _manceboRepository.GetObjectList(qry);
            var mancList = _mapper.Map<List<Mancebo>, List<ManceboDto>>(mancs);
            return mancList;
        }

        private List<ProvinciaDto> GetCprmList(DataTable responseDt)
        {
            var provList = new List<ProvinciaDto>();
            foreach (var dr in responseDt.AsEnumerable())
            {
                var cprm = GetCprm(dr);
                provList.Add(cprm);
            }
            return provList;
        }

        private ProvinciaDto GetCprm(DataRow dr)
        {
            var cprm = new ProvinciaDto();
            cprm.Nome = dr[0].ToString();
            if (!string.IsNullOrEmpty(dr[1].ToString()))
            {
                cprm.Contador = Convert.ToInt32(dr[1]);
            }
            else
            {
                cprm.Contador = 0;
            }
            return cprm;
        }

        private List<ProvinciaDto> GetProvinciaList(DataTable responseDt, string descricao)
        {
            List<ProvinciaDto> provList = new List<ProvinciaDto>();
            foreach (var dr in responseDt.AsEnumerable())
            {
                var prov = GetProvincia(dr, descricao);
                provList.Add(prov);
            }
            return provList;
        }

        private ProvinciaDto GetProvincia(DataRow dr, string descricao)
        {
            var prov = new ProvinciaDto();
            prov.CaboDelgado = dr["CaboDelgado"].ToString();
            prov.Niassa = dr["Niassa"].ToString();
            prov.Nampula = dr["Nampula"].ToString();
            prov.Zambezia = dr["Zambezia"].ToString();
            prov.Tete = dr["Tete"].ToString();
            prov.Manica = dr["Manica"].ToString();
            prov.Sofala = dr["Sofala"].ToString();
            prov.Inhambane = dr["Inhambane"].ToString();
            prov.Gaza = dr["Gaza"].ToString();
            prov.ProvinciaMaputo = dr["ProvinciaMaputo"].ToString();
            prov.CidadeMaputo = dr["CidadeMaputo"].ToString();
            prov.Descricao = descricao.Trim() == "Mapa Estatístico Geral dos CPRM".Trim() ? dr["Descricao"].ToString() : "";
            return prov;
        }

        private async Task<List<ManceboPcs>> GetManceboInaptos(DataTable mancDt)
        {
            var listaMancebo = new List<ManceboPcs>();
            foreach (var dr in mancDt.AsEnumerable())
            {
                var mancPcs = GetMancInaptos(dr);
                listaMancebo.Add(mancPcs);
            }
            return listaMancebo;
        }

        private async Task<List<ManceboPcs>> GetManceboEstatisticaIncorporacaoPorEspecialidade(DataTable mancDt)
        {
            var listaMancebo = new List<ManceboPcs>();
            foreach (var dr in mancDt.AsEnumerable())
            {
                var mancPcs = GetMancEstatisticaIncorporacaoPorEspecialidade(dr);
                listaMancebo.Add(mancPcs);
            }
            return listaMancebo;
        }

        private async Task<List<ManceboPcs>> GetManceboIncorporacao(DataTable mancDt)
        {
            var listaMancebo = new List<ManceboPcs>();
            foreach (var dr in mancDt.AsEnumerable())
            {
                var mancPcs = GetMancIncorporacao(dr);
                listaMancebo.Add(mancPcs);
            }
            return listaMancebo;
        }


        private async Task<List<ManceboPcs>> GetManceboProntoIncorporar(DataTable dt)
        {
            var listaMancebo = new List<ManceboPcs>();
            foreach (var dr in dt.AsEnumerable())
            {
                var mancPcs = GetMancProntoIncorporar(dr);
                listaMancebo.Add(mancPcs);
            }
            return listaMancebo;
        }
        private async Task<List<ManceboPcs>> GetManceboProntoClassificar(DataTable dt)
        {
            var listaMancebo = new List<ManceboPcs>();
            foreach (var dr in dt.AsEnumerable())
            {
                var mancPcs = GetMancProntoClassificar(dr);
                listaMancebo.Add(mancPcs);
            }
            return listaMancebo;
        }

        private async Task<List<ManceboPcs>> GetManceboPcs(DataTable dt)
        {
            var listaMancebo = new List<ManceboPcs>();
            foreach (var dr in dt.AsEnumerable())
            {
                var mancPcs = GetMancPcs(dr);
                listaMancebo.Add(mancPcs);
            }
            return listaMancebo;
        }

        private ManceboPcs GetMancProntoClassificar(DataRow item)
        {
            var manc = new ManceboPcs();
            manc.Nim = Convert.ToInt64(item["nim"]);
            manc.Nome = item["nome"].ToString();
            manc.Datanasc = Convert.ToDateTime(item["datanasc"]);
            manc.Sexo = item["sexo"].ToString();
            manc.Cprm = item["cprm"].ToString();
            manc.Situacao = item["situacao"].ToString();
            manc.Prprov = item["prprov"].ToString();
            manc.Prdist = item["prdist"].ToString();
            manc.Prpadm = item["prpadm"].ToString();
            manc.Prlocalid = item["prlocalid"].ToString();
            return manc;
        }

        private ManceboPcs GetMancProntoIncorporar(DataRow item)
        {
            var manc = new ManceboPcs();
            manc.Nim = Convert.ToInt64(item["nim"]);
            manc.Nome = item["nome"].ToString();
            manc.Datanasc = Convert.ToDateTime(item["datanasc"]);
            manc.Niveltec = item["niveltec"].ToString();
            manc.Sexo = item["sexo"].ToString();
            manc.Cprm = item["cprm"].ToString();
            manc.Prprov = item["prprov"].ToString();
            manc.Prdist = item["prdist"].ToString();
            manc.Prpadm = item["prpadm"].ToString();
            manc.Prlocalid = item["prlocalid"].ToString();
            manc.Situacao = item["situacao"].ToString();
            return manc;
        }
        private ManceboPcs GetMancPcs(DataRow item)
        {
            var manc = new ManceboPcs();
            manc.Nim = Convert.ToInt64(item["nim"]);
            manc.Nome = item["nome"].ToString();
            manc.Datanasc = Convert.ToDateTime(item["datanasc"]);
            manc.Sexo = item["sexo"].ToString();
            manc.Datapres = Convert.ToDateTime(item["datapres"]);
            manc.Cprm = item["cprm"].ToString();
            manc.Centro = item["centro"].ToString();
            manc.Situacao = item["situacao"].ToString();
            manc.Prprov = item["prprov"].ToString();
            manc.Prdist = item["prdist"].ToString();
            manc.Prpadm = item["prpadm"].ToString();
            manc.Prlocalid = item["prlocalid"].ToString();
            return manc;
        }
        private ManceboPcs GetMancIncorporacao(DataRow item)
        {
            var manc = new ManceboPcs();
            manc.Nim = Convert.ToInt64(item["nim"]);
            manc.Nome = item["nome"].ToString();
            manc.Cprm = item["cprm"].ToString();
            manc.Prdist = item["prdist"].ToString();
            manc.Prpadm = item["prpadm"].ToString();
            manc.Cibm = item["cibm"].ToString();
            manc.Destino = item["destino"].ToString();
            manc.Turno = item["turno"].ToString();
            manc.Mpadm = item["mpadm"].ToString();
            manc.Mlocalid = item["Mlocalid"].ToString();
            manc.Morquart = item["morquart"].ToString();
            manc.Morncasa = item["morncasa"].ToString();
            manc.Especialdad = item["especialdad"].ToString();
            manc.Situacao = item["situacao"].ToString();


            return manc;
        }


        private ManceboPcs GetMancEstatisticaIncorporacaoPorEspecialidade(DataRow item)
        {
            var manc = new ManceboPcs();
            manc.Prprov = item["prprov"].ToString();
            manc.Prdist = item["prdist"].ToString();
            manc.Prpadm = item["prpadm"].ToString();
            manc.Prlocalid = item["prlocalid"].ToString();
            manc.Especialdad = item["especialdad"].ToString();
            manc.Masculinos = Convert.ToInt32(item["Masculinos"]);
            manc.Femininos = Convert.ToInt32(item["Femininos"]);
            return manc;
        }

        private ManceboPcs GetMancInaptos(DataRow item)
        {
            var manc = new ManceboPcs();
            manc.Nim = Convert.ToInt64(item["nim"]);
            manc.Nome = item["nome"].ToString();
            manc.Datanasc = Convert.ToDateTime(item["datanasc"]);
            manc.Sexo = item["sexo"].ToString();
            manc.Cprm = item["cprm"].ToString();
            manc.Prprov = item["prprov"].ToString();
            manc.Prdist = item["prdist"].ToString();
            manc.Prpadm = item["prpadm"].ToString();
            manc.Prlocalid = item["prlocalid"].ToString();
            manc.Situacao = item["situacao"].ToString();
            return manc;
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
            var manceboDtoList = new List<ManceboDto>();
            var manceboDto = new ManceboDto();
            foreach (DataRow item in table.Rows)
            {
                var manc = GetManceboDt(item);
                manceboDtoList.Add(manc);
            }

            if (manceboDtoList.Count > 0)
            {
                manceboDto = manceboDtoList[0];
                return manceboDto;
            }
            else
            {
                return manceboDto;
            }

        }

        private ManceboDto GetManceboDt(DataRow dr)
        {

            var manc = new ManceboDto();
            manc.Codmanc = !string.IsNullOrEmpty(dr["codmanc"].ToString()) ? Convert.ToDecimal(dr["codmanc"]) : 0;
            manc.Mancchave = dr["mancchave"].ToString();
            manc.Cprm = dr["cprm"].ToString();
            manc.Nome = dr["nome"].ToString();
            manc.Sexo = dr["sexo"].ToString();
            manc.Altura = dr["altura"].ToString();
            manc.Estcivil = dr["estcivil"].ToString();
            manc.Peso = !string.IsNullOrEmpty(dr["peso"].ToString()) ? Convert.ToDecimal(dr["peso"]) : 0;
            manc.Pai = dr["pai"].ToString();
            manc.Mae = dr["mae"].ToString();
            manc.Filhos = !string.IsNullOrEmpty(dr["filhos"].ToString()) ? Convert.ToDecimal(dr["filhos"]) : 0;
            manc.Calcado = dr["calcado"].ToString();
            manc.Nim = Convert.ToInt64(dr["nim"]);
            manc.Idadincorp = !string.IsNullOrEmpty(dr["idadincorp"].ToString()) ? Convert.ToDecimal(dr["idadincorp"]) : 0;
            manc.Volunt = dr["volunt"].ToString() != null && Convert.ToBoolean(dr["volunt"]);
            manc.Anoincorp = dr["anoincorp"].ToString();
            manc.Encfamil = !string.IsNullOrEmpty(dr["encfamil"].ToString()) ? Convert.ToDecimal(dr["encfamil"]) : 0;
            manc.Tipconvoc = dr["tipconvoc"].ToString();
            manc.Obsidade = !string.IsNullOrEmpty(dr["obsidade"].ToString()) ? Convert.ToDecimal(dr["obsidade"]) : 0;
            manc.Datanasc = Convert.ToDateTime(dr["datanasc"]);
            manc.Qcriou = dr["qcriou"].ToString();
            manc.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
            manc.Qalterou = dr["qalterou"].ToString();
            manc.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
            manc.Recens = dr["recens"].ToString();
            manc.Mpais = dr["mpais"].ToString();
            manc.Codmpais = !string.IsNullOrEmpty(dr["codmpais"].ToString()) ? Convert.ToDecimal(dr["codmpais"]) : 0;
            manc.Mprov = dr["mprov"].ToString();
            manc.Codmprov = !string.IsNullOrEmpty(dr["codmprov"].ToString()) ? Convert.ToDecimal(dr["codmprov"]) : 0;
            manc.Mdist = dr["mdist"].ToString();
            manc.Codmdist = !string.IsNullOrEmpty(dr["codmdist"].ToString()) ? Convert.ToDecimal(dr["codmdist"]) : 0;
            manc.Mpadm = dr["mpadm"].ToString();
            manc.Codmpadm = !string.IsNullOrEmpty(dr["codmpadm"].ToString()) ? Convert.ToDecimal(dr["codmpadm"]) : 0;
            manc.Mlocalid = dr["mlocalid"].ToString();
            manc.Codmlocalid = !string.IsNullOrEmpty(dr["codmlocalid"].ToString()) ? Convert.ToDecimal(dr["codmlocalid"]) : 0;
            manc.Npais = dr["npais"].ToString();
            manc.Codnpais = !string.IsNullOrEmpty(dr["codnpais"].ToString()) ? Convert.ToDecimal(dr["codnpais"]) : 0;
            manc.Nprov = dr["nprov"].ToString();
            manc.Codnprov = !string.IsNullOrEmpty(dr["codnprov"].ToString()) ? Convert.ToDecimal(dr["codnprov"]) : 0;
            manc.Ndist = dr["ndist"].ToString();
            manc.Codndist = !string.IsNullOrEmpty(dr["codndist"].ToString()) ? Convert.ToDecimal(dr["codndist"]) : 0;
            manc.Npadm = dr["npadm"].ToString();
            manc.Codnpadm = !string.IsNullOrEmpty(dr["codnpadm"].ToString()) ? Convert.ToDecimal(dr["codnpadm"]) : 0;
            manc.Nlocalid = dr["nlocalid"].ToString();
            manc.Codnlocalid = !string.IsNullOrEmpty(dr["codnlocalid"].ToString()) ? Convert.ToDecimal(dr["codnlocalid"]) : 0;
            manc.Prpais = dr["prpais"].ToString();
            manc.Codprpais = !string.IsNullOrEmpty(dr["codprpais"].ToString()) ? Convert.ToDecimal(dr["codprpais"]) : 0;
            manc.Prprov = dr["prprov"].ToString();
            manc.Codprprov = !string.IsNullOrEmpty(dr["codprprov"].ToString()) ? Convert.ToDecimal(dr["codprprov"]) : 0;
            manc.Prdist = dr["prdist"].ToString();
            manc.Codprdist = !string.IsNullOrEmpty(dr["codprdist"].ToString()) ? Convert.ToDecimal(dr["codprdist"]) : 0;
            manc.Prpadm = dr["prpadm"].ToString();
            manc.Codprpadm = !string.IsNullOrEmpty(dr["codprpadm"].ToString()) ? Convert.ToDecimal(dr["codprpadm"]) : 0;
            manc.Prlocalid = dr["prlocalid"].ToString();
            manc.Codprlocalid = !string.IsNullOrEmpty(dr["codprlocalid"].ToString()) ? Convert.ToDecimal(dr["codprlocalid"]) : 0;
            manc.Gruposang = dr["gruposang"].ToString();
            manc.Morada = dr["morada"].ToString();
            manc.Morquart = dr["morquart"].ToString();
            manc.Morncasa = dr["morncasa"].ToString();
            manc.Pais = dr["pais"].ToString();
            manc.Nacional = dr["nacional"].ToString();
            manc.Nascpd = dr["nascpd"].ToString();
            manc.Codnpad = !string.IsNullOrEmpty(dr["codnpad"].ToString()) ? Convert.ToDecimal(dr["codnpad"]) : 0;
            manc.Nasclocalid = dr["nasclocalid"].ToString();
            manc.Nascquart = dr["nascquart"].ToString();
            manc.Telef = !string.IsNullOrEmpty(dr["telef"].ToString()) ? Convert.ToDecimal(dr["telef"]) : 0;
            manc.Email = dr["email"].ToString();
            manc.Telef2 = !string.IsNullOrEmpty(dr["telef2"].ToString()) ? Convert.ToDecimal(dr["telef2"]) : 0;
            manc.Nuit = !string.IsNullOrEmpty(dr["nuit"].ToString()) ? Convert.ToDecimal(dr["nuit"]) : 0;
            manc.Situacao = dr["situacao"].ToString();
            manc.Codsit = !string.IsNullOrEmpty(dr["codsit"].ToString()) ? Convert.ToDecimal(dr["codsit"]) : 0;
            manc.Niveltec = dr["niveltec"].ToString();
            manc.Codnivel = !string.IsNullOrEmpty(dr["codnivel"].ToString()) ? Convert.ToDecimal(dr["codnivel"]) : 0;
            manc.Conjugue = dr["conjugue"].ToString();
            manc.Bi = dr["bi"].ToString();
            manc.Talao = dr["talao"].ToString();
            manc.CeduloPessoal = dr["ceduloPessoal"].ToString();
            manc.Gsangue = dr["gsangue"].ToString();
            manc.Turno = dr["turno"].ToString();
            manc.Cibm = dr["cibm"].ToString();
            manc.Curso = dr["curso"].ToString();
            manc.Codcprm = dr["codcprm"].ToString();
            manc.Destino = dr["destino"].ToString();
            manc.Opcaoanoincorporacao = dr["opcaoanoincorporacao"].ToString();
            manc.OrgaoStamp = dr["orgaoStamp"].ToString();
            manc.OrgaoDescricao = dr["orgaoDescricao"].ToString();
            manc.UnidadeOrgaoStamp = dr["unidadeOrgaoStamp"].ToString();
            manc.UnidadeDescricao = dr["unidadeDescricao"].ToString();
            manc.Anodesmobilizacao = dr["anodesmobilizacao"].ToString();
            manc.OrdemServico = dr["ordemServico"].ToString();
            manc.UnidadeSen = dr["unidadeSen"].ToString();
            manc.Patente = dr["patente"].ToString();
            manc.EspecialidadeMilitar = dr["especialidadeMilitar"].ToString();
            manc.Celula = dr["celula"].ToString();
            //manc.Mancdoc = GetMancdoc(dr["mancchave"].ToString());
            //manc.Formac = GetFormac(dr["mancchave"].ToString());
            //manc.Manclingua = GetMancLingua(dr["mancchave"].ToString());
            //manc.Mancfam = GetMancfam(dr["mancchave"].ToString());
            return manc;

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


        private async Task<Mancebo> GetModelMancebo(ManceboDto modelo)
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
            manc.Codmprov = await GetCodprov(modelo.Mprovchave);
            manc.Mdist = modelo.Mdist;
            manc.Codmdist = GetCoddist(modelo.Mdistchave);
            manc.Mpadm = modelo.Mpadm;
            var codPad = await GetCodpad(modelo.Mpadchave);
            manc.Codmpadm = codPad;
            manc.Mlocalid = modelo.Mlocalid;
            manc.Codmlocalid = GetCodlocalid(modelo.Mlocalidchave);
            manc.Npais = modelo.Npais;
            manc.Codnpais = modelo.Codnpais;
            manc.Nprov = modelo.Nprov;
            manc.Codnprov = await GetCodprov(modelo.Nascprovchave);
            manc.Ndist = modelo.Ndist;
            manc.Codndist = GetCoddist(modelo.Nascdistchave);
            manc.Npadm = modelo.Npadm;
            var pad = await GetCodpad(modelo.Nascpadchave);
            manc.Codnpadm = pad;
            manc.Nlocalid = modelo.Nlocalid;
            manc.Codnlocalid = GetCodlocalid(modelo.Nasclocalidchave);
            manc.Prpais = modelo.Prpais;
            manc.Codprpais = modelo.Codprpais;
            manc.Prprov = modelo.Prprov;
            manc.Codprprov = await GetCodprov(modelo.Recprovchave);
            manc.Prdist = modelo.Prdist;
            manc.Codprdist = GetCoddist(modelo.Recdistchave);
            manc.Prpadm = modelo.Prpadm;
            manc.Codprpadm = await GetCodpad(modelo.Recpadchave);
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

            if (modelo.Mancdoc != null && modelo.Mancdoc.Count > 0)
            {
                var doc = modelo.Mancdoc[0];
                var docResult = ValidarBiTalaoCedula(doc);

                manc.Bi = docResult.bi;
                manc.Talao = docResult.talao;
                manc.CeduloPessoal = docResult.ceduloPessoal;
            }



            manc.Gsangue = modelo.Gsangue;
            manc.FotoMacebo = modelo.FotoMacebo;
            manc.Turno = modelo.Turno;
            manc.Cibm = modelo.Cibm;
            manc.Curso = modelo.Curso;
            manc.Codcprm = (await GetCodprov(modelo.Cprmchave)).ToString(CultureInfo.InvariantCulture);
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
            manc.Mancdocs = await GetMancdocumento(modelo.Mancdoc);
            manc.Formacs = GetFormacs(modelo.Formac);
            manc.Manclinguas = GetManclingua(modelo.Manclingua);
            manc.Mancfams = await GetMancfams(modelo.Mancfam);


            return manc;

        }




        private async Task<long> GetNim(string codCprm, DateTime datanasc)
        {
            try
            {
                var qry = $"select isnull(MAX(CONVERT(int,SUBSTRING(Convert(varchar,nim),5,10))),0)+1 as nim  from mancebo where lTrim(rTrim(codcprm))={codCprm.Trim()}";
                var nimDt = await _manceboRepository.GetDataTable(qry);
                var num = nimDt.Rows[0]["nim"].ToString();
                var ano = new DateTime(datanasc.Year + 18, 1, 1);

                var nim = Pbl.GetNimMask(num, $"{codCprm.Trim()}", ano.Year.ToString().Substring(2, 2));
                return Convert.ToInt64(nim);
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }



        private bool ValidarDataNasc(DateTime datanasc, string nome)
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
            mancdocDto.Descricao = _docService.GetDocByDocchave(mancdocDto.Docchave).Descricao;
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
                    if (reg.IsMatch(mancdocDto.Numdoc) || reg1.IsMatch(mancdocDto.Numdoc) || reg2.IsMatch(mancdocDto.Numdoc) || reg3.IsMatch(mancdocDto.Numdoc) || reg4.IsMatch(mancdocDto.Numdoc) || reg5.IsMatch(mancdocDto.Numdoc) || reg6.IsMatch(mancdocDto.Numdoc) || reg7.IsMatch(mancdocDto.Numdoc) || reg8.IsMatch(mancdocDto.Numdoc))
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

        private async Task<decimal> GetCodpad(string recpadchave)
        {
            var padDto = await _padService.GetPadByChave(recpadchave);
            if (padDto != null)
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
            if (distDto != null)
            {
                return distDto.Coddist;
            }
            else
            {
                return 0;
            }
        }

        private async Task<decimal> GetCodprov(string recprovchave)
        {
            var codprov = (await _provService.GetProvByChave(recprovchave))?.Codprov ?? 0;
            return codprov;
        }

        private async Task<List<Mancdoc>> GetMancdocumento(List<MancdocDto> mancdocList)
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
                    mancdoc.Descricao = _docService.GetDocByDocchave(mancdocDto.Docchave).Descricao?.Trim();
                    mancdoc.Numdoc = mancdocDto.Numdoc;
                    mancdoc.Dataemis = Convert.ToDateTime(!string.IsNullOrEmpty(mancdocDto.Dataemis) ? mancdocDto.Dataemis : "01-01-1753");
                    mancdoc.Datavalid = Convert.ToDateTime(!string.IsNullOrEmpty(mancdocDto.Datavalid) ? mancdocDto.Datavalid : "01-01-1753");
                    mancdoc.Localemis = (await _provService.GetProvByChave(mancdocDto.Localemis))?.Descricao ?? "";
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
                    var curso = _cursoService.GetCursoByChave(formDto.Cursochave).Result;
                    if (curso != null)
                    {
                        formac.Curso = curso.Descricao?.Trim();
                    }

                    formac.Datainic = Convert.ToDateTime(!string.IsNullOrEmpty(formDto.Datainic) ? formDto.Datainic : "01-01-1753");
                    formac.Datafim = Convert.ToDateTime(!string.IsNullOrEmpty(formDto.Datafim) ? formDto.Datafim : "01-01-1753");
                    formac.Nivel = _nivelService.GetNiveByChave(formDto.Nivelchave).Descricao;
                    formac.Instit = _unidadeService.GetUnidadeByChave(formDto.Unidchave).Descricao?.Trim();
                    formac.Paisformac = _paisService.GetPaisByChave(formDto.Paiseschave).Descricao?.Trim();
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
                    manclingua.Lingua = _sitService.GetSitByChave(manclinguaDto.Linguachave).Descricao?.Trim();
                    manclingua.Fala = _sitService.GetSitByChave(manclinguaDto.Falachave).Descricao?.Trim();
                    manclingua.Leitura = _sitService.GetSitByChave(manclinguaDto.Leiturachave).Descricao?.Trim();
                    manclingua.Escrita = _sitService.GetSitByChave(manclinguaDto.Escritachave).Descricao?.Trim();
                    manclingua.Comp = _sitService.GetSitByChave(manclinguaDto.Compchave).Descricao?.Trim();
                    manclingua.Materna = manclinguaDto.Materna;
                    manclingua.Manclinguastamp = string.IsNullOrEmpty(manclinguaDto.Manclinguastamp) ? Pbl.Stamp() : manclinguaDto.Manclinguastamp?.Trim();

                    manclingua.Mancchave = manclinguaDto.Mancchave?.Trim();
                    mancLinguaList.Add(manclingua);
                }

                return mancLinguaList;
            }
            else
            {
                return mancLinguaList;
            }
        }
        private async Task<List<Mancfam>> GetMancfams(List<MancfamDto> modeloMancfam)
        {
            var mancfamList = new List<Mancfam>();
            if (modeloMancfam != null)
            {
                foreach (var mancfamDto in modeloMancfam)
                {
                    var mancfam = new Mancfam();
                    mancfam.Nome = mancfamDto.Nome;
                    mancfam.Grau = _unidadeService.GetUnidadeByChave(mancfamDto.Grauchave).Descricao?.Trim();
                    mancfam.Morada = mancfamDto.Morada;
                    mancfam.Prov = (await _provService.GetProvByChave(mancfamDto.Provfamchave))?.Descricao ?? "";
                    mancfam.Codprov = (await _provService.GetProvByChave(mancfamDto.Provfamchave))?.Codprov ?? 0;
                    mancfam.Dist = _distritoService.GetDistByChave(mancfamDto.Distfamchave).Descricao?.Trim();
                    mancfam.Coddist = _distritoService.GetDistByChave(mancfamDto.Distfamchave).Coddist;
                    var pad = await _padService.GetPadByChave(mancfamDto.Padfamchave);
                    mancfam.Pad = pad.Pad?.Trim();
                    mancfam.Codpad = pad.Codpad;
                    mancfam.Ncasa = mancfamDto.Ncasa?.Trim();
                    mancfam.Contacto = mancfamDto.Contacto?.Trim();
                    mancfam.Mancchave = mancfamDto.Mancchave?.Trim();
                    mancfam.Mancfamchave = string.IsNullOrEmpty(mancfamDto.Mancfamchave) ? Pbl.Stamp() : mancfamDto.Mancfamchave?.Trim();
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
