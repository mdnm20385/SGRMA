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
    public class TipoGraficoSituacaoService : ITipoGraficoSituacaoService
    {
        private readonly IGenericRepository<TipoGraficoSituacao> _tipoGraficoSituacaoRepository;
        private readonly IMapper _mapper;

        public TipoGraficoSituacaoService(IGenericRepository<TipoGraficoSituacao> tipoGraficoSituacaoRepository, IMapper mapper)
        {
            _tipoGraficoSituacaoRepository = tipoGraficoSituacaoRepository;
            _mapper = mapper;
        }
        public async Task<List<TipoGraficoSituacaoDto>> Lista()
        {
            try
            {
                var listaTipo = await _tipoGraficoSituacaoRepository.Consultar();
                return _mapper.Map<List<TipoGraficoSituacaoDto>>(listaTipo.ToList());
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<TipoGraficoSituacaoDto>> Lista(string descricao)
        {
            try
            {
                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from TipoGraficoSituacao where lTrim(rTrim(tipoSituacao)) like '%{descricao.Trim()}%'
                            order by codTipoGraficoSituacao";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from TipoGraficoSituacao
                            order by codTipoGraficoSituacao";
                }

                //var tipoDto = await _tipoGraficoSituacaoRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationTipoDto(tipoDto);
                var tipoDt = await _tipoGraficoSituacaoRepository.GetDataTable(qry);
                var result = await GetTipoDt(tipoDt);
                return  result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<TipoGraficoSituacaoDto>> GetTipoDt(DataTable tipoDt)
        {
            var tipoGraficoSitList = new List<TipoGraficoSituacaoDto>();
            foreach (var dr in tipoDt.AsEnumerable())
            {
                var tipo= GetTipoGraficoSit(dr);
                tipoGraficoSitList.Add(tipo);
            }
            return tipoGraficoSitList;
        }

        private TipoGraficoSituacaoDto GetTipoGraficoSit(DataRow dr)
        {
            var tipo = new TipoGraficoSituacaoDto();
            tipo.CodTipoGraficoSituacao = !string.IsNullOrEmpty(dr["codTipoGraficoSituacao"].ToString()) ? Convert.ToDecimal(dr["codTipoGraficoSituacao"]) : 0;
            tipo.TipoGraficoSituacaoStamp = dr["tipoGraficoSituacaoStamp"].ToString();
            tipo.Descricao = dr["descricao"].ToString();
            tipo.Qcriou = dr["qcriou"].ToString();
            tipo.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
            tipo.Qalterou = dr["qalterou"].ToString();
            tipo.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
            tipo.ConfiguracaoMapaSituacaoStamp = dr["configuracaoMapaSituacaoStamp"].ToString();
            tipo.TipoSituacao = dr["tipoSituacao"].ToString();
            return tipo;
        }

        private async Task<PaginationResponse<List<TipoGraficoSituacaoDto>>> ConvertToPaginationTipoDto(DAL.Repository.PaginationResponse<List<TipoGraficoSituacao>> tipo)
        {
            var data = GetConvertToTipoDto(tipo.Data);

            var result = new PaginationResponse<List<TipoGraficoSituacaoDto>>(tipo.TotalCount, data, tipo.CurrentPageNumber, tipo.PageSize);

            return result;
        }
        
        private List<TipoGraficoSituacaoDto> GetConvertToTipoDto(List<TipoGraficoSituacao> tipoData)
        {
            var listTipo = new List<TipoGraficoSituacaoDto>();

            foreach (var tipo in tipoData)
            {
                var tipoDto = GetTipoGra(tipo);
                listTipo.Add(tipoDto);
            }
            return listTipo;
        }

        private TipoGraficoSituacaoDto GetTipoGra(TipoGraficoSituacao tipo)
        {
            var tipoGra = new TipoGraficoSituacaoDto();
            tipoGra.CodTipoGraficoSituacao = tipo.CodTipoGraficoSituacao;
            tipoGra.TipoGraficoSituacaoStamp = tipo.TipoGraficoSituacaoStamp;
            tipoGra.Descricao = tipo.Descricao;
            tipoGra.Qcriou = tipo.Qcriou;
            tipoGra.Qcdatahora = tipo.Qcdatahora;
            tipoGra.Qalterou = tipo.Qalterou;
            tipoGra.Qadatahora = tipo.Qadatahora;
            tipoGra.ConfiguracaoMapaSituacaoStamp = tipo.ConfiguracaoMapaSituacaoStamp;
            tipoGra.TipoSituacao = tipo.TipoSituacao;
            return tipoGra;
        }

        public async Task<TipoGraficoSituacaoDto> Criar(TipoGraficoSituacaoDto modelo)
        {
            try
            {
                modelo.TipoGraficoSituacaoStamp = Pbl.Stamp().Trim();
                modelo.Qalterou = "";
                var tipoCriado = await _tipoGraficoSituacaoRepository.Criar(_mapper.Map<TipoGraficoSituacao>(modelo));
                if (string.IsNullOrEmpty(tipoCriado.TipoGraficoSituacaoStamp))
                {
                    throw new TaskCanceledException("Não foi possivel criar tipo gráfico");
                }

                var query = await _tipoGraficoSituacaoRepository.Consultar(u => u.TipoGraficoSituacaoStamp == tipoCriado.TipoGraficoSituacaoStamp);
                tipoCriado = query.First();

                return _mapper.Map<TipoGraficoSituacaoDto>(tipoCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(TipoGraficoSituacaoDto modelo)
        {
            try
            {
                var tipoModelo = _mapper.Map<TipoGraficoSituacao>(modelo);
                var tipoEncontrado = await _tipoGraficoSituacaoRepository.Obter(u => u.TipoGraficoSituacaoStamp == modelo.TipoGraficoSituacaoStamp);
                if (tipoEncontrado == null)
                {
                    throw new TaskCanceledException("Tipo Grafico nao existe");
                }
                #region Passarem de Parametro

                tipoEncontrado.CodTipoGraficoSituacao = tipoModelo.CodTipoGraficoSituacao;
                tipoEncontrado.Descricao = tipoModelo.Descricao;
                //tipoEncontrado.Qcriou = tipoModelo.Qcriou;
               //tipoEncontrado.Qcdatahora = tipoModelo.Qcdatahora;
                tipoEncontrado.Qalterou = tipoModelo.Qalterou;
                tipoEncontrado.Qadatahora = tipoModelo.Qadatahora;
                tipoEncontrado.ConfiguracaoMapaSituacaoStamp = tipoModelo.ConfiguracaoMapaSituacaoStamp;
                tipoEncontrado.TipoSituacao = tipoModelo.TipoSituacao;
        #endregion

        bool resposta = await _tipoGraficoSituacaoRepository.Editar(tipoEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel actualizar Tipo Gráfico");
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
                var tipoEncontrado = await _tipoGraficoSituacaoRepository.Obter(u =>
                    u.TipoGraficoSituacaoStamp == id.Trim());
                if (tipoEncontrado == null)
                {
                    throw new TaskCanceledException("Tipo Grafico não existe");
                }

                bool resposta = await _tipoGraficoSituacaoRepository.Eliminar(tipoEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel eliminar Tipo Grafico");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo()
        {
            int codlocalid = await _tipoGraficoSituacaoRepository.Maxiomo("TipoGraficoSituacao", "codTipoGraficoSituacao", "");
            return codlocalid;
        }
    }
}
