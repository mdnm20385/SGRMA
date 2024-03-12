using System;
using System.Collections.Generic;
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
    public class DistritoService : IDistritoService
    {
        private readonly IGenericRepository<Dist> _distRepository;
        private readonly IProvService _provService;
        private readonly IMapper _mapper;

        public DistritoService(IGenericRepository<Dist> distRepository, IMapper mapper, IProvService provService)
        {
            _distRepository = distRepository;
            _mapper = mapper;
            _provService = provService;
        }
        public async Task<List<DistritoDto>> Lista()
        {
            try
            {
                var listaDist = await _distRepository.Consultar();
                return _mapper.Map<List<DistritoDto>>(listaDist.ToList());
            }
            catch
            {
                throw;
            }
        }
        public async Task<List<DistritoDto>> Lista(string provchave)
        {
            var qry = $"select * from dist where lTrim(rTrim(provchave))='{provchave.Trim()}'";
            var controlo = await _distRepository.GetDataTable(qry);
            var distritoDto = new DistritoDto();
            var distritoList = GetObjectInstance.ConvertDataTable(controlo, distritoDto);
            return distritoList;
        }

        public async Task<List<DistritoDto>> GetDistByProv(string provchave)
        {
            try
            {
                var qry = $"select * from dist where lTrim(rTrim(provchave)) ='{provchave.Trim()}'";
                var dt = await _distRepository.GetDataTable(qry);
                var distrito = new DistritoDto();
                var distritoList = GetObjectInstance.ConvertDataTable(dt, distrito);

                return distritoList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }



        public async Task<DistritoDto> Criar(DistritoDto modelo)
        {
            try
            {
                modelo.Distchave = Pbl.Stamp().Trim();
                var distCriado = await _distRepository.Criar(_mapper.Map<Dist>(modelo));
                if (string.IsNullOrEmpty(distCriado.Distchave))
                {
                    throw new TaskCanceledException("Nao foi possivel criar distrito");
                }

                var query = await _distRepository.Consultar(u => u.Distchave == distCriado.Distchave);
                distCriado = query.First();

                return _mapper.Map<DistritoDto>(distCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(DistritoDto modelo)
        {
            try
            {
                var distModelo = _mapper.Map<Dist>(modelo);
                var distEncontrado = await _distRepository.Obter(u => u.Distchave == modelo.Distchave);
                if (distEncontrado == null)
                {
                    throw new TaskCanceledException("Distrito nao existe");
                }
                distEncontrado.Coddist = distModelo.Coddist;
                distEncontrado.Distchave = distModelo.Distchave;
                distEncontrado.Descricao = distModelo.Descricao;
                distEncontrado.Provchave = distModelo.Provchave;
                distEncontrado.Codprov = distModelo.Codprov;


                bool resposta = await _distRepository.Editar(distEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar distrito");
                return resposta;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var distEncontrado = await _distRepository.Obter(u =>
                    u.Distchave == id);
                if (distEncontrado == null)
                {
                    throw new TaskCanceledException("Distrito nao existe");
                }

                bool resposta = await _distRepository.Eliminar(distEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar distrito");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo(string provchave)
        {
            var condicao = string.Empty;
            if (!string.IsNullOrEmpty(provchave))
            {
                condicao = $" lTrim(rTrim(provchave)) ='{provchave.Trim()}'";
            }

            int coddist=await _distRepository.Maxiomo("dist", "coddist", condicao);
            return coddist;
        }

        public DistritoDto GetDistDesc(string descricao)
        {
            DistritoDto distritoDto = new DistritoDto();
            if (!string.IsNullOrEmpty(descricao))
            {
                var qry = $"select * from dist where lTrim(rTrim(descricao)) ='{descricao.Trim()}'";
                var distDt =  _distRepository.GetDataTable(qry).Result;
                var distchave=distDt.Rows[0]["distchave"].ToString()!.Trim();
                distritoDto.Coddist = Convert.ToDecimal(distDt.Rows[0]["coddist"]);
                distritoDto.Distchave = distDt.Rows[0]["distchave"].ToString()!.Trim();
                distritoDto.Descricao = distDt.Rows[0]["descricao"].ToString()!.Trim();
                return distritoDto;
            }
            else
            {
                return distritoDto;
            }
        }

        public async Task<List<DistritoDto>> GetDistByProvDesc(string prov)
        {
            try
            {
                var provchave = await _provService.GetProvchaves(prov);

                var qry = $"select * from dist where lTrim(rTrim(provchave)) ='{provchave.Trim()}'";
                var dt = await _distRepository.GetDataTable(qry);
                var distrito = new DistritoDto();
                var distritoList = GetObjectInstance.ConvertDataTable(dt, distrito);

                return distritoList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<string> GetDistchave(string dist)
        {
            try
            {
                if (!string.IsNullOrEmpty(dist))
                {
                    var qry = $"select * from dist where lTrim(rTrim(descricao)) ='{dist}'";
                    var dt = await _distRepository.GetDataTable(qry);
                    if (dt.Rows.Count>0)
                    {
                        var result = dt.Rows[0]["distchave"].ToString()!.Trim();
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

        public DistritoDto GetDistByChave(string distchave)
        {
            var distDto = new DistritoDto();
            if (!string.IsNullOrEmpty(distchave))
            {
                var qry = $"select * from dist where lTrim(rTrim(distchave))='{distchave.Trim()}'";
                var distDt = _distRepository.GetDataTable(qry).Result;
                distDto.Coddist = Convert.ToDecimal(distDt.Rows[0]["coddist"]);
                distDto.Distchave = distDt.Rows[0]["distchave"].ToString();
                distDto.Descricao = distDt.Rows[0]["descricao"].ToString();
                distDto.Provchave = distDt.Rows[0]["provchave"].ToString();
                distDto.Codprov = Convert.ToDecimal(distDt.Rows[0]["codprov"]);

                return distDto;
            }
            else
            {
                return distDto;
            }
        }

        public async Task<string> GetDistByStamp(string distchave)
        {
            var qry = $"select * from dist where lTrim(rTrim(distchave))='{distchave}'";
            var contratoDt = await _distRepository.GetDataTable(qry);
            return contratoDt.Rows.Count == 0 ? "" : contratoDt.Rows[0]["descricao"].ToString();
        }
    }
}
