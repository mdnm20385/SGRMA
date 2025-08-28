using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class PostoAdministrativoService: IPostoAdministrativoService
    {
        private readonly IGenericRepository<Pad> _padRepository;
        private readonly IMapper _mapper;
        private readonly IDistritoService _distritoService;

        public PostoAdministrativoService(IGenericRepository<Pad> padRepository, IMapper mapper, IDistritoService distritoService)
        {
            _padRepository = padRepository;
            _mapper = mapper;
            _distritoService = distritoService;
        }
        public async Task<List<PadDto>> Lista()
        {
            try
            {
                var listaPad = await _padRepository.Consultar();
                return _mapper.Map<List<PadDto>>(listaPad.ToList());
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<PadDto>> Lista(string distchave)
        {

            //var qry = $"select * from pad where lTrim(rTrim(distchave)) ='{distchave.Trim()}'";
            //var controlo = await _padRepository.GetDataTable(qry);
            //var padDto = new PadDto();
            //var padList = GetObjectInstance.ConvertDataTable(controlo, padDto);
            //return padList;
            var listaPad = (await _padRepository.Consultar()).Where(x => x.Distchave.Trim() == distchave.Trim());
            return _mapper.Map<List<PadDto>>(listaPad.ToList());
        }

        public async Task<List<PadDto>> GetPadByDist(string distchave)
        {
            try
            {
                //var qry = $"select * from pad where lTrim(rTrim(distchave))='{distchave.Trim()}'";
                //var padDt = await _padRepository.GetDataTable(qry);
                //var padList = new List<PadDto>();

                //foreach (DataRow padDto in padDt.Rows)
                //{
                //    var pad = new PadDto();
                //    pad.Codpad = Convert.ToDecimal(padDto["codpad"]);
                //    pad.Coddist = Convert.ToDecimal(padDto["coddist"]);
                //    pad.Pad = padDto["pad"].ToString()!.Trim();
                //    pad.Distchave = padDto["distchave"].ToString()!.Trim();
                //    pad.Padchave = padDto["padchave"].ToString()!.Trim();
                //    padList.Add(pad);
                //}

                //return padList;
                var listaPad = (await _padRepository.Consultar()).Where(x => x.Distchave.Trim() == distchave.Trim());
                return _mapper.Map<List<PadDto>>(listaPad.ToList());
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<PadDto> Criar(PadDto modelo)
        {
            try
            {
                modelo.Padchave = Pbl.Stamp().Trim();
                var padModelo = PadDtoToPad(modelo);
                //var padCriado = await _padRepository.Criar(_mapper.Map<Pad>(modelo));
                var padCriado = await _padRepository.Criar(padModelo);
                if (string.IsNullOrEmpty(padCriado.Padchave))
                {
                    throw new TaskCanceledException("Nao foi possivel criar posto administrativo");
                }

                var query = await _padRepository.Consultar(u => u.Padchave == padCriado.Padchave);
                padCriado = query.First();

                //return _mapper.Map<PadDto>(padCriado);
                return PadToPadDto(padCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(PadDto modelo)
        {
            try
            {
                //var padModelo = _mapper.Map<Pad>(modelo);

                var padModelo = PadDtoToPad(modelo);

                var padEncontrado = await _padRepository.Obter(u => u.Padchave == modelo.Padchave);
                if (padEncontrado == null)
                {
                    throw new TaskCanceledException("Posto Administrativo não existe");
                }

                padEncontrado.Codpad = padModelo.Codpad;
                padEncontrado.Coddist = padModelo.Coddist;
                padEncontrado.Pad1 = padModelo.Pad1;
                padEncontrado.Distchave = padModelo.Distchave.Trim();


                bool resposta = await _padRepository.Editar(padEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel actualizar posto administrativo");
                return resposta;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        private Pad PadDtoToPad(PadDto modelo)
        {
            var pad = new Pad();
            pad.Codpad = modelo.Codpad;
            pad.Codpad = modelo.Codpad;
            pad.Coddist = modelo.Coddist;
            pad.Pad1 = modelo.Pad;
            pad.Distchave = modelo.Distchave;
            pad.Padchave = modelo.Padchave;
            return pad;
        }

        private PadDto PadToPadDto(Pad modelo)
        {
            var pad = new PadDto();
            pad.Codpad = modelo.Codpad;
            pad.Codpad = modelo.Codpad;
            pad.Coddist = modelo.Coddist;
            pad.Pad = modelo.Pad1;
            pad.Distchave = modelo.Distchave;
            pad.Padchave = modelo.Padchave;
            return pad;
        }

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var postoEncontrado = await _padRepository.Obter(u =>
                    u.Padchave == id);
                if (postoEncontrado == null)
                {
                    throw new TaskCanceledException("Posto administrativo não existe");
                }

                bool resposta = await _padRepository.Eliminar(postoEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel eliminar posto administrativo");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo(string distchave)
        {
            var condicao = string.Empty;
            if (!string.IsNullOrEmpty(distchave))
            {
                condicao = $" lTrim(rTrim(distchave))='{distchave.Trim()}'";
            }

            int coddist = await _padRepository.Maxiomo("pad", "codpad", condicao);
            return coddist;
        }

        public async Task<PadDto> GetPadDesc(string descricao)
        {
            //PadDto padDto = new PadDto();
            //if (!string.IsNullOrEmpty(descricao))
            //{
            //    var qry = $"select * from pad where lTrim(rTrim(pad))='{descricao.Trim()}'";
            //    var padDt = _padRepository.GetDataTable(qry).Result;

            //    padDto.Codpad = Convert.ToDecimal(padDt.Rows[0]["codpad"]);
            //    padDto.Padchave = padDt.Rows[0]["padchave"].ToString()?.Trim();
            //    padDto.Pad = padDt.Rows[0]["pad"].ToString()?.Trim();
            //    return padDto;
            //}
            //else
            //{
            //    return padDto;
            //}
            var padList = await _padRepository.Consultar();
            var pad = padList.FirstOrDefault(x => x.Pad1.Trim() == descricao.Trim()); 
            var result = _mapper.Map<PadDto>(pad);
            return result;
        }

        public async Task<List<PadDto>> GetPadByDistDesc(string dist)
        {
            try
            {
                List<PadDto> padList = new List<PadDto>();

                if (!string.IsNullOrEmpty(dist))
                {
                    var distr = await _distritoService.GetDistchave(dist);

                    //var qry = $"select * from pad where lTrim(rTrim(distchave)) ='{distr.Trim()}'";
                    //var dt = await _padRepository.GetDataTable(qry);

                    //foreach (DataRow dr in dt.Rows)
                    //{
                    //    var distrito = new PadDto
                    //    {
                    //        Codpad = Convert.ToDecimal(dr["codpad"]),
                    //        Coddist = Convert.ToDecimal(dr["coddist"]),
                    //        Pad = dr["pad"].ToString(),
                    //        Distchave = dr["distchave"].ToString(),
                    //        Padchave = dr["padchave"].ToString()
                    //    };
                    //    padList.Add(distrito);
                    //}
                    //return padList;
                    var padResult = (await _padRepository.Consultar()).Where(x => x.Distchave.Trim() == distr.Trim());
                    var result = _mapper.Map<List<PadDto>>(padResult);
                    return result;
                }
                else
                {
                    return padList;
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<string> GetPadchaveByPad(string pad)
        {
            try
            {
                if (!string.IsNullOrEmpty(pad))
                {
                    //var qry = $"select * from pad where lTrim(rTrim(pad)) ='{pad.Trim()}'";
                    //var dt = await _padRepository.GetDataTable(qry);
                    //if (dt.Rows.Count>0)
                    //{
                    //    var result = dt.Rows[0]["padchave"].ToString()!.Trim();
                    //    return result;
                    //}
                    //else
                    //{
                    //    return "";
                    //}

                    var padList = await _padRepository.Consultar();
                    var pads = padList.FirstOrDefault(x => x.Pad1.Trim() == pad.Trim());
                    var result = _mapper.Map<PadDto>(pads);
                    return result == null ? "" : result.Padchave;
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
        
        public async Task<PadDto> GetPadByChave(string recpadchave)
        {
            var padDto = new PadDto();
            if (!string.IsNullOrEmpty(recpadchave))
            {
                //var qry = $"select * from pad where lTrim(rTrim(padchave))='{recpadchave.Trim()}'";
                //var distDt = _padRepository.GetDataTable(qry).Result;
                //padDto.Codpad = Convert.ToDecimal(distDt.Rows[0]["codpad"]);
                //padDto.Coddist = Convert.ToDecimal(distDt.Rows[0]["coddist"]);
                //padDto.Pad = distDt.Rows[0]["pad"].ToString();
                //padDto.Distchave = distDt.Rows[0]["distchave"].ToString();
                //padDto.Padchave = distDt.Rows[0]["padchave"].ToString();

                //return padDto;

                var padList = await _padRepository.Consultar();
                var pad = padList.FirstOrDefault(x => x.Padchave.Trim() == recpadchave.Trim()); 
                return _mapper.Map<PadDto>(pad);
            }
            else
            {
                return padDto;
            }
        }

        public async Task<string> GetPadByStamps(string padchave)
        {
            //var qry = $"select * from pad where lTrim(rTrim(padchave))='{padchave}'";
            //var contratoDt = await _padRepository.GetDataTable(qry);
            //return contratoDt.Rows.Count == 0 ? "" : contratoDt.Rows[0]["pad"].ToString();
            var padList = await _padRepository.Consultar();
            var pad = padList.FirstOrDefault(x => x.Padchave.Trim() == padchave.Trim());
            var padResult= _mapper.Map<PadDto>(pad);
            return padResult == null ? "" : padResult.Pad;
        }
    }
}
