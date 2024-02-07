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
    public class ConfiguracaoMapaSituacaoService : IConfiguracaoMapaSituacaoService
    {
        private readonly IGenericRepository<ConfiguracaoMapaSituacao> _configuracaoMapaSituacaoRepository;
        private readonly IMapper _mapper;

        public ConfiguracaoMapaSituacaoService(IGenericRepository<ConfiguracaoMapaSituacao> configuracaoMapaSituacaoRepository, IMapper mapper)
        {
            _configuracaoMapaSituacaoRepository = configuracaoMapaSituacaoRepository;
            _mapper = mapper;
        }
        public async Task<List<ConfiguracaoMapaSituacaoDto>> Lista()
        {
            try
            {
                var listaConfig = await _configuracaoMapaSituacaoRepository.Consultar();
                return _mapper.Map<List<ConfiguracaoMapaSituacaoDto>>(listaConfig.ToList());
            }
            catch
            {
                throw;
            }
        }


        public async Task<PaginationResponse<List<ConfiguracaoMapaSituacaoDto>>> Lista(string descricao, int currentNumber, int pagesize)
        {
            try
            {
                int maxPageSize = 50;
                pagesize = pagesize < maxPageSize ? pagesize : maxPageSize;

                int skip = (currentNumber - 1) * pagesize;
                int take = pagesize;

                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"
                            select count(*) from ConfiguracaoMapaSituacao where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%'

                            select * from ConfiguracaoMapaSituacao where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%'
                            order by codConfiguracaoMapaSituacao 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"
                            select count(*) from ConfiguracaoMapaSituacao

                            select * from ConfiguracaoMapaSituacao
                            order by codConfiguracaoMapaSituacao 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";
                }

                var configDto = await _configuracaoMapaSituacaoRepository.GetObjectPagination(currentNumber, pagesize, qry);
                var result = ConvertToPaginationConfigDto(configDto);
                return await result;
            }
            catch
            {
                throw;
            }
        }
        
        private async Task<PaginationResponse<List<ConfiguracaoMapaSituacaoDto>>> ConvertToPaginationConfigDto(DAL.Repository.PaginationResponse<List<ConfiguracaoMapaSituacao>> config)
        {
            var data = GetConvertToConfigDto(config.Data);

            var result = new PaginationResponse<List<ConfiguracaoMapaSituacaoDto>>(config.TotalCount, data, config.CurrentPageNumber, config.PageSize);

            return result;
        }
        
        private List<ConfiguracaoMapaSituacaoDto> GetConvertToConfigDto(List<ConfiguracaoMapaSituacao> configData)
        {
            var listConfig = new List<ConfiguracaoMapaSituacaoDto>();

            foreach (var config in configData)
            {
                var configDto = GetConfig(config);
                listConfig.Add(configDto);
            }
            return listConfig;
        }

        private ConfiguracaoMapaSituacaoDto GetConfig(ConfiguracaoMapaSituacao config)
        {
            var conf = new ConfiguracaoMapaSituacaoDto();
            conf.CodConfiguracaoMapaSituacao = config.CodConfiguracaoMapaSituacao;
            conf.ConfiguracaoMapaSituacaoStamp = config.ConfiguracaoMapaSituacaoStamp;
            conf.Descricao = config.Descricao;
            conf.Qcriou = config.Qcriou;
            conf.Qcdatahora = config.Qcdatahora;
            conf.Qalterou = config.Qalterou;
            conf.Qadatahora = config.Qadatahora;
            return conf;
        }

        public async Task<ConfiguracaoMapaSituacaoDto> Criar(ConfiguracaoMapaSituacaoDto modelo)
        {
            try
            {
                modelo.ConfiguracaoMapaSituacaoStamp = Pbl.Stamp().Trim();
                modelo.Qalterou = "";
                var configCriado = await _configuracaoMapaSituacaoRepository.Criar(_mapper.Map<ConfiguracaoMapaSituacao>(modelo));
                if (string.IsNullOrEmpty(configCriado.ConfiguracaoMapaSituacaoStamp))
                {
                    throw new TaskCanceledException("Não foi possivel criar configuração");
                }

                var query = await _configuracaoMapaSituacaoRepository.Consultar(u => u.ConfiguracaoMapaSituacaoStamp == configCriado.ConfiguracaoMapaSituacaoStamp);
                configCriado = query.First();

                return _mapper.Map<ConfiguracaoMapaSituacaoDto>(configCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(ConfiguracaoMapaSituacaoDto modelo)
        {
            try
            {
                var configModelo = _mapper.Map<ConfiguracaoMapaSituacao>(modelo);
                var configEncontrado = await _configuracaoMapaSituacaoRepository.Obter(u => u.ConfiguracaoMapaSituacaoStamp == modelo.ConfiguracaoMapaSituacaoStamp);
                if (configEncontrado == null)
                {
                    throw new TaskCanceledException("Configuracão nao existe");
                }
                #region Passarem de Parametro

                configEncontrado.CodConfiguracaoMapaSituacao = configModelo.CodConfiguracaoMapaSituacao;
                configEncontrado.Descricao = configModelo.Descricao;
                //configEncontrado.Qcriou = configModelo.Qcriou;
                //configEncontrado.Qcdatahora = configModelo.Qcdatahora;
                configEncontrado.Qalterou = configModelo.Qalterou;
                configEncontrado.Qadatahora = configModelo.Qadatahora;
        #endregion

        bool resposta = await _configuracaoMapaSituacaoRepository.Editar(configEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel actualizar configuracão");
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
                var configEncontrado = await _configuracaoMapaSituacaoRepository.Obter(u =>
                    u.ConfiguracaoMapaSituacaoStamp == id.Trim());
                if (configEncontrado == null)
                {
                    throw new TaskCanceledException("Configuração não existe");
                }

                bool resposta = await _configuracaoMapaSituacaoRepository.Eliminar(configEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel eliminar configuração");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo()
        {
            int codlocalid = await _configuracaoMapaSituacaoRepository.Maxiomo("ConfiguracaoMapaSituacao", "codConfiguracaoMapaSituacao", "");
            return codlocalid;
        }
    }
}
