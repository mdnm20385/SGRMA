using System;
using System.Collections.Generic;
using System.Data;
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
    public class PaisService : IPaisService
    {
        private readonly IGenericRepository<Paise> _paisrRepository;
        private readonly IMapper _mapper;

        public PaisService(IGenericRepository<Paise> paisrRepository, IMapper mapper)
        {
            _paisrRepository = paisrRepository;
            _mapper = mapper;
        }
        public async Task<List<PaisesDto>> Lista()
        {
            try
            {
                var listaPais = await _paisrRepository.Consultar();
                return _mapper.Map<List<PaisesDto>>(listaPais.ToList());
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<PaisesDto>> Lista(string descricao)
        {
            try
            {

                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from Paises where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%' and Descricao<>''
                            order by codigo";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from Paises where Descricao<>''
                            order by codigo";
                }

                //var paisDto = await _paisrRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationPaisDto(paisDto);
                var paisDt = await _paisrRepository.GetDataTable(qry);
                var result= await GetPaisDt(paisDt);
                return result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<PaisesDto>> GetPaisDt(DataTable paisDt)
        {
            var paises=new List<PaisesDto>();
            foreach (var dr in paisDt.AsEnumerable())
            {
                var pais=GetPaisDtDr(dr);
                paises.Add(pais);
            }
            return paises;
        }

        private PaisesDto GetPaisDtDr(DataRow dr)
        {
            var pais = new PaisesDto();
            pais.Paiseschave = dr["paiseschave"].ToString()!.Trim();
            pais.Codigo = dr["Codigo"].ToString()!.Trim();
            pais.Descricao = dr["Descricao"].ToString()!.Trim();
            pais.Nacional = dr["nacional"].ToString()!.Trim();
            pais.Defeito = Convert.ToBoolean(dr["defeito"]);
            return pais;
        }

        private async Task<PaginationResponse<List<PaisesDto>>> ConvertToPaginationPaisDto(DAL.Repository.PaginationResponse<List<Paise>> pais)
        {
            var data = GetConvertToPaisDto(pais.Data);

            var result = new PaginationResponse<List<PaisesDto>>(pais.TotalCount, data, pais.CurrentPageNumber, pais.PageSize);

            return result;
        }
        
        private List<PaisesDto> GetConvertToPaisDto(List<Paise> paisData)
        {
            var listPais = new List<PaisesDto>();

            foreach (var pais in paisData)
            {
                var paisDto = GetPaisDto(pais);
                listPais.Add(paisDto);
            }
            return listPais;
        }

        private PaisesDto GetPaisDto(Paise pais)
        {
            var pai = new PaisesDto();
            pai.Paiseschave = pais.Paiseschave;
            pai.Codigo = pais.Codigo;
            pai.Descricao = pais.Descricao;
            pai.Nacional = pais.Nacional;
            pai.Defeito = pais.Defeito;
            return pai;
        }

        public async Task<PaisesDto> Criar(PaisesDto modelo)
        {
            try
            {
                modelo.Paiseschave = Pbl.Stamp().Trim();
                var paisCriado = await _paisrRepository.Criar(_mapper.Map<Paise>(modelo));
                if (string.IsNullOrEmpty(paisCriado.Paiseschave))
                {
                    throw new TaskCanceledException("Nao foi possivel criar pais");
                }

                var query = await _paisrRepository.Consultar(u => u.Paiseschave == paisCriado.Paiseschave);
                paisCriado = query.First();

                return _mapper.Map<PaisesDto>(paisCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(PaisesDto modelo)
        {
            try
            {
                var paisModelo = _mapper.Map<Paise>(modelo);
                var paisEncontrado = await _paisrRepository.Obter(u => u.Paiseschave == modelo.Paiseschave);
                if (paisEncontrado == null)
                {
                    throw new TaskCanceledException("Pais nao existe");
                }
                #region Passarem de Parametro
                paisEncontrado.Codigo = paisModelo.Codigo.Trim();
                paisEncontrado.Descricao = paisModelo.Descricao.Trim();
                paisEncontrado.Nacional = paisModelo.Nacional.Trim();
                paisEncontrado.Defeito = paisModelo.Defeito;
                #endregion

                bool resposta = await _paisrRepository.Editar(paisEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar pais");
                return resposta;
            }
            catch (Exception ex)
            {
                var error = ex.Message;
                throw;
            }
        }

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var paisEncontrado = await _paisrRepository.Obter(u =>
                    u.Paiseschave == id);
                if (paisEncontrado == null)
                {
                    throw new TaskCanceledException("Pais nao existe");
                }

                bool resposta = await _paisrRepository.Eliminar(paisEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar pais");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<string> GetPaischave(string pais)
        {
            if (!string.IsNullOrEmpty(pais))
            {
                var qry = $"select * from paises where lTrim(rTrim(Descricao))='{pais.Trim()}'";
                var provDt = _paisrRepository.GetDataTable(qry).Result;
                if (provDt.Rows.Count>0)
                {
                    var paiseschave = provDt.Rows[0]["paiseschave"].ToString()?.Trim();
                    return paiseschave;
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

        public PaisesDto GetPaisByChave(string paiseschave)
        {
            var paiss=new PaisesDto();
            if (!string.IsNullOrEmpty(paiseschave))
            {
                var qry = $"select * from paises where lTrim(rTrim(paiseschave))='{paiseschave.Trim()}'";
                var provDt = _paisrRepository.GetDataTable(qry).Result;
                paiss.Paiseschave = provDt.Rows[0]["paiseschave"].ToString()?.Trim();
                paiss.Codigo = provDt.Rows[0]["codigo"].ToString()?.Trim();
                paiss.Descricao = provDt.Rows[0]["descricao"].ToString()?.Trim();
                paiss.Nacional = provDt.Rows[0]["nacional"].ToString()?.Trim();
                paiss.Defeito = Convert.ToBoolean(provDt.Rows[0]["defeito"]);

                return paiss;
            }
            else
            {
                return paiss;
            }
        }
    }
}
