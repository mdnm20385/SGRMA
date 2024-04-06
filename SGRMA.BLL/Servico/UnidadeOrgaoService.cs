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
    public class UnidadeOrgaoService : IUnidadeOrgaoService
    {
        private readonly IGenericRepository<UnidadeOrgao> _unidadeOrgaoRepository;
        private readonly IMapper _mapper;

        public UnidadeOrgaoService(IGenericRepository<UnidadeOrgao> unidadeOrgaoRepository, IMapper mapper)
        {
            _unidadeOrgaoRepository = unidadeOrgaoRepository;
            _mapper = mapper;
        }
        public async Task<List<UnidadeOrgaoDto>> Lista()
        {
            try
            {
                var listaUnidadeOrgao = await _unidadeOrgaoRepository.Consultar();
                return _mapper.Map<List<UnidadeOrgaoDto>>(listaUnidadeOrgao.ToList());
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<UnidadeOrgaoDto>> Lista(string descricao,string orgaoStamp)
        {
            try
            {
                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from UnidadeOrgao where lTrim(rTrim(unidadeDescricao)) like '%{descricao.Trim()}%' and orgaoStamp='{orgaoStamp.Trim()}'
                            order by codUnidadeOrgao";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from UnidadeOrgao where lTrim(rTrim(orgaoStamp))='{orgaoStamp.Trim()}'
                            order by codUnidadeOrgao";
                }

                //var unidadeOrgaoDto = await _unidadeOrgaoRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationUnidadeOrgaoDto(unidadeOrgaoDto);
                var unidadeOrgaoDt = await _unidadeOrgaoRepository.GetDataTable(qry);
                var result= await GetUnidadeOrgaoDt(unidadeOrgaoDt);
                return  result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<UnidadeOrgaoDto>> GetUnidadeOrgaoDt(DataTable unidadeOrgaoDt)
        {
            var unidadeOrgaoList=new List<UnidadeOrgaoDto>();
            foreach (var dr in unidadeOrgaoDt.AsEnumerable())
            {
                var unidadeOrgao = GetUnidadeOrgaoDr(dr);
                unidadeOrgaoList.Add(unidadeOrgao);
            }

            return unidadeOrgaoList;
        }

        private UnidadeOrgaoDto GetUnidadeOrgaoDr(DataRow dr)
        {
            var unidadeOrgao = new UnidadeOrgaoDto();
            unidadeOrgao.CodUnidadeOrgao = !string.IsNullOrEmpty(dr["codUnidadeOrgao"].ToString()) ? Convert.ToDecimal(dr["codUnidadeOrgao"]) : 0;
            unidadeOrgao.UnidadeOrgaoStamp = dr["unidadeOrgaoStamp"].ToString();
            unidadeOrgao.UnidadeDescricao = dr["unidadeDescricao"].ToString();
            unidadeOrgao.Cibm = !string.IsNullOrEmpty(dr["cibm"].ToString()) && Convert.ToBoolean(dr["cibm"]);
            unidadeOrgao.EstabelecimentEnsino = !string.IsNullOrEmpty(dr["estabelecimentEnsino"].ToString()) && Convert.ToBoolean(dr["estabelecimentEnsino"]);
            unidadeOrgao.Qcriou = dr["qcriou"].ToString();
            unidadeOrgao.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
            unidadeOrgao.Qalterou = dr["qalterou"].ToString();
            unidadeOrgao.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
            unidadeOrgao.OrgaoStamp = dr["orgaoStamp"].ToString();
            return unidadeOrgao;
        }

        private async Task<PaginationResponse<List<UnidadeOrgaoDto>>> ConvertToPaginationUnidadeOrgaoDto(DAL.Repository.PaginationResponse<List<UnidadeOrgao>> unidadeOrgao)
        {
            var data = GetConvertToUnidadeOrgaoDto(unidadeOrgao.Data);

            var result = new PaginationResponse<List<UnidadeOrgaoDto>>(unidadeOrgao.TotalCount, data, unidadeOrgao.CurrentPageNumber, unidadeOrgao.PageSize);

            return result;
        }
        
        private List<UnidadeOrgaoDto> GetConvertToUnidadeOrgaoDto(List<UnidadeOrgao> unidadeOrgaoData)
        {
            var listUnidadeOrgao = new List<UnidadeOrgaoDto>();

            foreach (var unidadeOrgao in unidadeOrgaoData)
            {
                var unidadeOrgaoDto = GetUnidadeOrgao(unidadeOrgao);
                listUnidadeOrgao.Add(unidadeOrgaoDto);
            }
            return listUnidadeOrgao;
        }

        private UnidadeOrgaoDto GetUnidadeOrgao(UnidadeOrgao unidadeOrgao)
        {
            var unidade = new UnidadeOrgaoDto();
            unidade.CodUnidadeOrgao = unidadeOrgao.CodUnidadeOrgao;
            unidade.UnidadeOrgaoStamp = unidadeOrgao.UnidadeOrgaoStamp;
            unidade.UnidadeDescricao = unidadeOrgao.UnidadeDescricao;
            unidade.Cibm = unidadeOrgao.Cibm;
            unidade.EstabelecimentEnsino = unidadeOrgao.EstabelecimentEnsino;
            unidade.Qcriou = unidadeOrgao.Qcriou;
            unidade.Qcdatahora = unidadeOrgao.Qcdatahora;
            unidade.Qalterou = unidadeOrgao.Qalterou;
            unidade.Qadatahora = unidadeOrgao.Qadatahora;
            unidade.OrgaoStamp = unidadeOrgao.OrgaoStamp;
            return unidade;
        }

        public async Task<UnidadeOrgaoDto> Criar(UnidadeOrgaoDto modelo)
        {
            try
            {
                modelo.UnidadeOrgaoStamp = Pbl.Stamp().Trim();
                var unidadeOrgaoCriado = await _unidadeOrgaoRepository.Criar(_mapper.Map<UnidadeOrgao>(modelo));
                if (string.IsNullOrEmpty(unidadeOrgaoCriado.UnidadeOrgaoStamp))
                {
                    throw new TaskCanceledException("Não foi possivel criar unidade");
                }

                var query = await _unidadeOrgaoRepository.Consultar(u => u.UnidadeOrgaoStamp == unidadeOrgaoCriado.UnidadeOrgaoStamp);
                unidadeOrgaoCriado = query.First();

                return _mapper.Map<UnidadeOrgaoDto>(unidadeOrgaoCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(UnidadeOrgaoDto modelo)
        {
            try
            {
                var unidadeOrgaoModelo = _mapper.Map<UnidadeOrgao>(modelo);
                var unidadeOrgaoEncontrado = await _unidadeOrgaoRepository.Obter(u => u.UnidadeOrgaoStamp == modelo.UnidadeOrgaoStamp);
                if (unidadeOrgaoEncontrado == null)
                {
                    throw new TaskCanceledException("Unidade não existe");
                }
                #region Passarem de Parametro
                unidadeOrgaoEncontrado.CodUnidadeOrgao = unidadeOrgaoModelo.CodUnidadeOrgao;
                unidadeOrgaoEncontrado.UnidadeOrgaoStamp = unidadeOrgaoModelo.UnidadeOrgaoStamp;
                unidadeOrgaoEncontrado.UnidadeDescricao = unidadeOrgaoModelo.UnidadeDescricao;
                unidadeOrgaoEncontrado.Cibm = unidadeOrgaoModelo.Cibm;
                unidadeOrgaoEncontrado.EstabelecimentEnsino = unidadeOrgaoModelo.EstabelecimentEnsino;
                //unidadeOrgaoEncontrado.Qcriou = unidadeOrgao.Qcriou;
                //unidadeOrgaoEncontrado.Qcdatahora = unidadeOrgao.Qcdatahora.ToString("dd/MM/yyyy");
                unidadeOrgaoEncontrado.Qalterou = unidadeOrgaoModelo.Qalterou;
                unidadeOrgaoEncontrado.Qadatahora = unidadeOrgaoModelo.Qadatahora;
                unidadeOrgaoEncontrado.OrgaoStamp = unidadeOrgaoModelo.OrgaoStamp;
                #endregion

                bool resposta = await _unidadeOrgaoRepository.Editar(unidadeOrgaoEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel actualizar Unidade");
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
                var unidadeOrgaoEncontrado = await _unidadeOrgaoRepository.Obter(u =>
                    u.UnidadeOrgaoStamp == id);
                if (unidadeOrgaoEncontrado == null)
                {
                    throw new TaskCanceledException("Unidade não existe");
                }

                bool resposta = await _unidadeOrgaoRepository.Eliminar(unidadeOrgaoEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel eliminar Unidade ");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo(string codUnidadeOrgao)
        {
            var condicao = string.Empty;
            if (!string.IsNullOrEmpty(codUnidadeOrgao))
            {
                condicao = $"codUnidadeOrgao={codUnidadeOrgao}";
            }

            int codlocalid = await _unidadeOrgaoRepository.Maxiomo("UnidadeOrgao", "codUnidadeOrgao", condicao);
            return codlocalid;
        }

        public async Task<List<UnidadeOrgaoDto>> GetUnidadeOrgaoByUnidade(string orgaoStamp)
        {
            var qry = $"select * from UnidadeOrgao where lTrim(rTrim(orgaoStamp))='{orgaoStamp}'";
            var unidadeOrgaoDt = await _unidadeOrgaoRepository.GetDataTable(qry);
            var result = GetUnidadeOrgaoDto(unidadeOrgaoDt);
            return await result;
        }

        private async Task<List<UnidadeOrgaoDto>> GetUnidadeOrgaoDto(DataTable unidadeOrgaoDt)
        {
            var unidadeOrgaoList = new List<UnidadeOrgaoDto>();
            foreach (DataRow unidadeOrgaoDto in unidadeOrgaoDt.Rows)
            {
                var unid = new UnidadeOrgaoDto();
                unid.CodUnidadeOrgao = Convert.ToDecimal(unidadeOrgaoDto["CodUnidadeOrgao"]);
                unid.UnidadeOrgaoStamp = unidadeOrgaoDto["UnidadeOrgaoStamp"].ToString();
                unid.UnidadeDescricao = unidadeOrgaoDto["UnidadeDescricao"].ToString();
                unid.Cibm = Convert.ToBoolean(unidadeOrgaoDto["Cibm"]);
                unid.EstabelecimentEnsino = Convert.ToBoolean(unidadeOrgaoDto["EstabelecimentEnsino"]);
                unid.Qcriou = unidadeOrgaoDto["Qcriou"].ToString();
                unid.Qcdatahora = Convert.ToDateTime(unidadeOrgaoDto["Qcdatahora"]);
                unid.Qalterou = unidadeOrgaoDto["Qalterou"].ToString();
                unid.Qadatahora = Convert.ToDateTime(unidadeOrgaoDto["Qadatahora"]);
                unid.OrgaoStamp = unidadeOrgaoDto["OrgaoStamp"].ToString();
                unidadeOrgaoList.Add(unid);
            }

            await Task.Delay(1);
            return unidadeOrgaoList;
        }
    }
}
