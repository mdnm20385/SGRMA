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
    public class RegimeService : IRegimeService
    {
        private readonly IGenericRepository<Regime> _regimeRepository;
        private readonly IMapper _mapper;

        public RegimeService(IGenericRepository<Regime> regimeRepository, IMapper mapper)
        {
            _regimeRepository = regimeRepository;
            _mapper = mapper;
        }
        public async Task<List<RegimeDto>> Lista()
        {
            try
            {
                var listaRegime = await _regimeRepository.Consultar();
                return _mapper.Map<List<RegimeDto>>(listaRegime.ToList());
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<RegimeDto>> Lista(string descricao)
        {
            try
            {
                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from regime where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%'
                            order by codigo";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from regime
                            order by codigo";
                }

                //var regimeDto = await _regimeRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationRegimeDto(regimeDto);
                var regimeDt = await _regimeRepository.GetDataTable(qry);
                var result = await GetRegimeDt(regimeDt);
                return result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<RegimeDto>> GetRegimeDt(DataTable regimeDt)
        {
            var regimeList=new List<RegimeDto>();
            foreach (var dr in regimeDt.AsEnumerable())
            {
                var regime = GetRegimeDtDr(dr);
                regimeList.Add(regime);
            }

            return regimeList;
        }

        private RegimeDto GetRegimeDtDr(DataRow dr)
        {
            var regime = new RegimeDto();
            regime.Codigo = !string.IsNullOrEmpty(dr["codigo"].ToString()) ? Convert.ToDecimal(dr["codigo"]) : 0;
            regime.Descricao = dr["descricao"].ToString();
            regime.Regimechave = dr["regimechave"].ToString();
            return regime;
        }

        private async Task<PaginationResponse<List<RegimeDto>>> ConvertToPaginationRegimeDto(DAL.Repository.PaginationResponse<List<Regime>> regime)
        {
            var data = GetConvertToRegimeDto(regime.Data);

            var result = new PaginationResponse<List<RegimeDto>>(regime.TotalCount, data, regime.CurrentPageNumber, regime.PageSize);

            return result;
        }
        
        private List<RegimeDto> GetConvertToRegimeDto(List<Regime> regimeData)
        {
            var listRegime = new List<RegimeDto>();

            foreach (var regime in regimeData)
            {
                var regimeDto = GetRegime(regime);
                listRegime.Add(regimeDto);
            }
            return listRegime;
        }

        private RegimeDto GetRegime(Regime regime)
        {
            var reg = new RegimeDto();
            reg.Codigo = regime.Codigo;
            reg.Descricao = regime.Descricao;
            reg.Regimechave = regime.Regimechave;
            return reg;
        }

        public async Task<RegimeDto> Criar(RegimeDto modelo)
        {
            try
            {
                modelo.Regimechave = Pbl.Stamp().Trim();
                var regimeCriado = await _regimeRepository.Criar(_mapper.Map<Regime>(modelo));
                if (string.IsNullOrEmpty(regimeCriado.Regimechave))
                {
                    throw new TaskCanceledException("Nao foi possivel criar regime");
                }

                var query = await _regimeRepository.Consultar(u => u.Regimechave == regimeCriado.Regimechave);
                regimeCriado = query.First();

                return _mapper.Map<RegimeDto>(regimeCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(RegimeDto modelo)
        {
            try
            {
                var regimeModelo = _mapper.Map<Regime>(modelo);
                var regimeEncontrado = await _regimeRepository.Obter(u => u.Regimechave == modelo.Regimechave);
                if (regimeEncontrado == null)
                {
                    throw new TaskCanceledException("Regime nao existe");
                }
                #region Passarem de Parametro
                regimeEncontrado.Codigo = regimeModelo.Codigo;
                regimeEncontrado.Descricao = regimeModelo.Descricao;
        #endregion

        bool resposta = await _regimeRepository.Editar(regimeEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar regime");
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
                var regimeEncontrado = await _regimeRepository.Obter(u =>
                    u.Regimechave == id);
                if (regimeEncontrado == null)
                {
                    throw new TaskCanceledException("Regime nao existe");
                }

                bool resposta = await _regimeRepository.Eliminar(regimeEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar regime");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo()
        {
            int codlocalid = await _regimeRepository.Maxiomo("regime", "codigo", "");
            return codlocalid;
        }
    }
}
