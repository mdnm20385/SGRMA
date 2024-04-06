using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using SGRMA.Model;
using SGRMA.DAL.Repository.Interface;

namespace SGRMA.BLL.Servico
{
    public class OrgaoService : IOrgaoService
    {
        private readonly IGenericRepository<Orgao> _orgaoRepository;
        private readonly IMapper _mapper;

        public OrgaoService(IGenericRepository<Orgao> orgaoRepository, IMapper mapper)
        {
            _orgaoRepository = orgaoRepository;
            _mapper = mapper;
        }
        public async Task<List<OrgaoDto>> Lista()
        {
            try
            {
                var listaOrgao = await _orgaoRepository.Consultar();
                return _mapper.Map<List<OrgaoDto>>(listaOrgao.ToList());
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<OrgaoDto>> Lista(string orgaoDescricao)
        {
            try
            {
                var qry = string.Empty;
                if (!string.IsNullOrEmpty(orgaoDescricao))
                {
                    qry = $@"select * from orgao where lTrim(rTrim(orgaoDescricao)) like '%{orgaoDescricao.Trim()}%'
                            order by codOrgao";
                }
                else if (string.IsNullOrEmpty(orgaoDescricao))
                {
                    qry = $@"select * from orgao
                            order by codOrgao";
                }

                //var orgaoDto = await _orgaoRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationOrgaoDto(orgaoDto);
                var orgaoDt = await _orgaoRepository.GetDataTable(qry);
                var result = await GetOrgaoDt(orgaoDt);
                return  result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<OrgaoDto>> GetOrgaoDt(DataTable orgaoDt)
        {
            var orgaoList=new List<OrgaoDto>();
            foreach (var dr in orgaoDt.AsEnumerable())
            {
                var orgao=GetOrgaoDtDr(dr);
                orgaoList.Add(orgao);
            }

            return orgaoList;
        }

        private OrgaoDto GetOrgaoDtDr(DataRow dr)
        {
            var orgao = new OrgaoDto();
            orgao.CodOrgao = !string.IsNullOrEmpty(dr["codOrgao"].ToString()) ? Convert.ToDecimal(dr["codOrgao"]) : 0;
            orgao.OrgaoStamp = dr["orgaoStamp"].ToString()!.Trim();
            orgao.OrgaoDescricao = dr["orgaoDescricao"].ToString()!.Trim();
            orgao.Qcriou = dr["qcriou"].ToString()!.Trim();
            orgao.Qcdatahora =Convert.ToDateTime(dr["qcdatahora"]);
            orgao.Qalterou = dr["qalterou"].ToString()!.Trim();
            orgao.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
            return orgao;
        }

        private async Task<PaginationResponse<List<OrgaoDto>>> ConvertToPaginationOrgaoDto(DAL.Repository.PaginationResponse<List<Orgao>> orgao)
        {
            var data = GetConvertToOrgaoDto(orgao.Data);

            var result = new PaginationResponse<List<OrgaoDto>>(orgao.TotalCount, data, orgao.CurrentPageNumber, orgao.PageSize);

            return result;
        }
        
        private List<OrgaoDto> GetConvertToOrgaoDto(List<Orgao> orgaoData)
        {
            var listOrgao = new List<OrgaoDto>();

            foreach (var orgao in orgaoData)
            {
                var orgaoDto = GetOrgao(orgao);
                listOrgao.Add(orgaoDto);
            }
            return listOrgao;
        }

        private OrgaoDto GetOrgao(Orgao orgao)
        {
            var org = new OrgaoDto();
            org.CodOrgao = orgao.CodOrgao;
            org.OrgaoStamp = orgao.OrgaoStamp;
            org.OrgaoDescricao = orgao.OrgaoDescricao;
            org.Qcriou = orgao.Qcriou;
            org.Qcdatahora = orgao.Qcdatahora;
            org.Qalterou = orgao.Qalterou;
            org.Qadatahora = orgao.Qadatahora;
            return org;
        }

        public async Task<OrgaoDto> Criar(OrgaoDto modelo)
        {
            try
            {
                modelo.OrgaoStamp = Pbl.Stamp().Trim();
                var orgaoCriado = await _orgaoRepository.Criar(_mapper.Map<Orgao>(modelo));
                if (string.IsNullOrEmpty(orgaoCriado.OrgaoStamp))
                {
                    throw new TaskCanceledException("Não foi possivel criar recen");
                }

                var query = await _orgaoRepository.Consultar(u => u.OrgaoStamp == orgaoCriado.OrgaoStamp);
                orgaoCriado = query.First();

                return _mapper.Map<OrgaoDto>(orgaoCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(OrgaoDto modelo)
        {
            try
            {
                var orgaoModelo = _mapper.Map<Orgao>(modelo);
                var orgaoEncontrado = await _orgaoRepository.Obter(u => u.OrgaoStamp == modelo.OrgaoStamp);
                if (orgaoEncontrado == null)
                {
                    throw new TaskCanceledException("Recen nao existe");
                }
                #region Passarem de Parametro
                orgaoEncontrado.CodOrgao = orgaoModelo.CodOrgao;
                orgaoEncontrado.OrgaoStamp = orgaoModelo.OrgaoStamp;
                orgaoEncontrado.OrgaoDescricao = orgaoModelo.OrgaoDescricao;
               // orgaoEncontrado.Qcriou = orgaoModelo.Qcriou;
                //orgaoEncontrado.Qcdatahora = orgaoModelo.Qcdatahora;
                orgaoEncontrado.Qalterou = orgaoModelo.Qalterou;
                orgaoEncontrado.Qadatahora = orgaoModelo.Qadatahora;
                #endregion

                bool resposta = await _orgaoRepository.Editar(orgaoEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar orgao");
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
                var orgaoEncontrado = await _orgaoRepository.Obter(u =>
                    u.OrgaoStamp == id);
                if (orgaoEncontrado == null)
                {
                    throw new TaskCanceledException("Orgao nao existe");
                }

                bool resposta = await _orgaoRepository.Eliminar(orgaoEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar orgao");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo(string codOrgao)
        {
            var condicao = string.Empty;
            if (!string.IsNullOrEmpty(codOrgao))
            {
                condicao = $"codOrgao='{codOrgao.Trim()}'";
            }

            int codlocalid = await _orgaoRepository.Maxiomo("Orgao", "codOrgao", condicao);
            return codlocalid;
        }

        public async Task<string> GetOrgaoByStamp(string orgaoStamp)
        {
            var qry = $"select * from orgao where lTrim(rTrim(orgaoStamp))='{orgaoStamp}'";
            var contratoDt = await _orgaoRepository.GetDataTable(qry);
            return contratoDt.Rows.Count == 0 ? "" : contratoDt.Rows[0]["orgaoDescricao"].ToString();
        }
    }
}
