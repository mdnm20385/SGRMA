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
    public class SitService : ISitService
    {
        private readonly IGenericRepository<Sit> _sitRepository;
        private readonly IMapper _mapper;

        public SitService(IGenericRepository<Sit> sitRepository, IMapper mapper)
        {
            _sitRepository = sitRepository;
            _mapper = mapper;
        }
        public async Task<List<SitDto>> Lista()
        {
            try
            {
                var listaSit = await _sitRepository.Consultar();
                return _mapper.Map<List<SitDto>>(listaSit.ToList());
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<SitDto>> Lista(string descricao, int tabela)
        {
            try
            {

                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from sit where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%' and tabela={tabela} and descricao<>''
                            order by codsit";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from sit where tabela={tabela} and descricao<>''
                            order by codsit";
                }

                //var sitDto = await _sitRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationSitDto(sitDto);
                var sitDt = await _sitRepository.GetDataTable(qry);
                var result = GetSitDt(sitDt);
                return await result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<SitDto>> GetSitDt(DataTable sitDt)
        {
            var sitList = new List<SitDto>();
            foreach (var dr in sitDt.AsEnumerable())
            {
                var sit = GetSitDtDr(dr);
                sitList.Add(sit);
            }

            return sitList;
        }

        private SitDto GetSitDtDr(DataRow dr)
        {
            var sit = new SitDto();
            sit.Codsit = !string.IsNullOrEmpty(dr["codsit"].ToString()) ? Convert.ToDecimal(dr["codsit"]) : 0;
            sit.Descricao = dr["descricao"].ToString();
            sit.Sitchave = dr["sitchave"].ToString();
            sit.Tabela = !string.IsNullOrEmpty(dr["tabela"].ToString()) ? Convert.ToDecimal(dr["tabela"]) : 0;
            return sit;
        }

        private async Task<PaginationResponse<List<SitDto>>> ConvertToPaginationSitDto(DAL.Repository.PaginationResponse<List<Sit>> sit)
        {
            var data = GetConvertToSitDto(sit.Data);

            var result = new PaginationResponse<List<SitDto>>(sit.TotalCount, data, sit.CurrentPageNumber, sit.PageSize);

            return result;
        }

        private List<SitDto> GetConvertToSitDto(List<Sit> sitData)
        {
            var listSit = new List<SitDto>();

            foreach (var sit in sitData)
            {
                var sitDto = GetSit(sit);
                listSit.Add(sitDto);
            }
            return listSit;
        }

        private SitDto GetSit(Sit sit)
        {
            var si = new SitDto();
            si.Codsit = sit.Codsit;
            si.Descricao = sit.Descricao;
            si.Sitchave = sit.Sitchave;
            si.Tabela = sit.Tabela;
            return si;
        }

        public async Task<SitDto> Criar(SitDto modelo)
        {
            try
            {
                modelo.Sitchave = Pbl.Stamp().Trim();
                var sitCriado = await _sitRepository.Criar(_mapper.Map<Sit>(modelo));
                if (string.IsNullOrEmpty(sitCriado.Sitchave))
                {
                    throw new TaskCanceledException("Não foi possivel criar sit");
                }

                var query = await _sitRepository.Consultar(u => u.Sitchave == sitCriado.Sitchave);
                sitCriado = query.First();

                return _mapper.Map<SitDto>(sitCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(SitDto modelo)
        {
            try
            {
                var sitModelo = _mapper.Map<Sit>(modelo);
                var sitEncontrado = await _sitRepository.Obter(u => u.Sitchave == modelo.Sitchave);
                if (sitEncontrado == null)
                {
                    throw new TaskCanceledException("Sit não existe");
                }
                #region Passarem de Parametro
                sitEncontrado.Codsit = sitModelo.Codsit;
                sitEncontrado.Descricao = sitModelo.Descricao;
                sitEncontrado.Sitchave = sitModelo.Sitchave;
                sitEncontrado.Tabela = sitModelo.Tabela;
                #endregion

                bool resposta = await _sitRepository.Editar(sitEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel actualizar sit");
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
                var sitEncontrado = await _sitRepository.Obter(u =>
                    u.Sitchave == id);
                if (sitEncontrado == null)
                {
                    throw new TaskCanceledException("Sit nao existe");
                }

                bool resposta = await _sitRepository.Eliminar(sitEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar sit");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo(int tabela)
        {
            var condicao = string.Empty;
            if (tabela != 0)
            {
                condicao = $"tabela={tabela}";
            }

            int codlocalid = await _sitRepository.Maxiomo("sit", "codsit", condicao);
            return codlocalid;
        }

        public async Task<List<SitDto>> GetSitDesmobilizados()
        {
            var qry = "select * from sit where codsit=3 and tabela=1";
            var sitDt = await _sitRepository.GetDataTable(qry);
            var result = GetSitDto(sitDt);
            return await result;
        }

        public async Task<List<SitDto>> GetSitByTables(int tabela)
        {
            var qry = $"select * from sit  where descricao<>'' and tabela={tabela}";
            var sitDt = await _sitRepository.GetDataTable(qry);
            var sitList = new List<SitDto>();
            foreach (DataRow sit in sitDt.Rows)
            {
                var sitDto = new SitDto();
                sitDto.Codsit = Convert.ToDecimal(sit["codsit"]);
                sitDto.Descricao = sit["descricao"].ToString()!.Trim();
                sitDto.Sitchave = sit["sitchave"].ToString()!.Trim();
                sitDto.Tabela = Convert.ToDecimal(sit["tabela"]);
                sitList.Add(sitDto);
            }
            return sitList;
        }


        public SitDto GetSitDesc(string descricao)
        {
            var sitDto = new SitDto();
            if (!string.IsNullOrEmpty(descricao))
            {
                var qry = $"select * from sit where lTrim(rTrim(descricao))='{descricao.Trim()}'";
                var sitDt = _sitRepository.GetDataTable(qry).Result;
                if (sitDt.Rows.Count > 0)
                {
                    sitDto.Sitchave = sitDt.Rows[0]["sitchave"].ToString()?.Trim();
                    sitDto.Codsit = Convert.ToDecimal(sitDt.Rows[0]["codsit"]);
                    sitDto.Descricao = sitDt.Rows[0]["descricao"].ToString()?.Trim();
                    sitDto.Tabela = Convert.ToDecimal(sitDt.Rows[0]["tabela"]);
                    return sitDto;
                }
                else
                {
                    return sitDto;
                }

            }
            else
            {
                return sitDto;
            }
        }


        private async Task<List<SitDto>> GetSitDto(DataTable sitDt)
        {
            var sitList = new List<SitDto>();
            foreach (DataRow sitDto in sitDt.Rows)
            {
                var sit = new SitDto();
                sit.Codsit = Convert.ToDecimal(sitDto["Codsit"]);
                sit.Sitchave = sitDto["Sitchave"].ToString();
                sit.Descricao = sitDto["Descricao"].ToString();
                sit.Tabela = Convert.ToDecimal(sitDto["Tabela"]);
                sitList.Add(sit);
            }

            await Task.Delay(1);

            return sitList;
        }

        public async Task<string> GetSitDescChave(string desc)
        {
            try
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    var qry = $"select * from sit where lTrim(rTrim(descricao)) ='{desc.Trim()}'";
                    var sit = await _sitRepository.GetObject(qry);
                    return sit != null ? sit.Sitchave.Trim() : "";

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

        public SitDto GetSitByChave(string sitchave)
        {
            var sit = new SitDto();
            if (!string.IsNullOrEmpty(sitchave))
            {
                var qry = $"select * from sit where lTrim(rTrim(sitchave))='{sitchave.Trim()}'";
                var sitDt = _sitRepository.GetDataTable(qry).Result;
                sit.Sitchave = sitDt.Rows[0]["sitchave"].ToString()?.Trim();
                sit.Codsit = Convert.ToDecimal(sitDt.Rows[0]["codsit"]);
                sit.Descricao = sitDt.Rows[0]["descricao"].ToString()?.Trim();
                sit.Tabela = Convert.ToDecimal(sitDt.Rows[0]["tabela"]);
                return sit;
            }
            else
            {
                return sit;
            }
        }

        public async Task<List<SitlDto>> GetSitl()
        {
            var qry = "select * from sitl order by descricao";
            var sitlDt = await _sitRepository.GetDataTable(qry);
            var sitlList = GetSitlList(sitlDt);
            return sitlList;
        }

        public async Task<List<SitDto>> GetSituacao()
        {
            List<SitDto> sitList = new List<SitDto>();
            DataTable dt = new DataTable("Testtable");
            DataColumn[] dtcol = { new DataColumn("descricao"), new DataColumn("sitchave") };
            dt.Columns.AddRange(dtcol);

            DataRow dr = dt.NewRow();
            dr["descricao"] = "Alistado";
            dr["sitchave"] = "1";
            dt.Rows.Add(dr);
            dr = dt.NewRow();

            dr["descricao"] = "Recruta Incorporado";
            dr["sitchave"] = "2";
            dt.Rows.Add(dr);
            dr = dt.NewRow();
            dt.Rows.Add(dr);

            foreach (DataRow item in dt.Rows)
            {
                SitDto sit = new SitDto();
                if (!string.IsNullOrEmpty(item["sitchave"].ToString()))
                {
                    sit.Descricao = item["descricao"].ToString();
                    sit.Sitchave = item["sitchave"].ToString();
                    sitList.Add(sit);
                }

            }

            return sitList;
        }

        public string GetFuncao(string funcao)
        {
            if (!string.IsNullOrEmpty(funcao))
            {
                var qry = $"select * from sit where lTrim(rTrim(descricao))='{funcao.Trim()}'";
                var sit = _sitRepository.GetObject(qry).Result;
                return sit != null ? sit.Sitchave!.Trim() : "";
            }
            else
            {
                return "";
            }
        }

        private List<SitlDto> GetSitlList(DataTable sitlDt)
        {
            List<SitlDto> sitlList = new List<SitlDto>();
            foreach (DataRow item in sitlDt.Rows)
            {
                var sitl = new SitlDto();
                sitl.Sitlchave = item["sitlchave"].ToString()?.Trim();
                sitl.Descricao = item["descricao"].ToString()?.Trim();
                sitl.Sitchave = item["sitchave"].ToString()?.Trim();
                sitlList.Add(sitl);
            }

            return sitlList;
        }
    }
}
