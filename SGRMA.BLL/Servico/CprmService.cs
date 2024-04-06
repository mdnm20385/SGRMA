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
    public class CprmService : ICprmService
    {
        private readonly IGenericRepository<Cprm> _cprmRepository;
        private readonly IMapper _mapper;

        public CprmService(IGenericRepository<Cprm> cprmRepository, IMapper mapper)
        {
            _cprmRepository = cprmRepository;
            _mapper = mapper;
        }
        public async Task<List<CprmDto>> Lista()
        {
            try
            {
                var listaCprm = await _cprmRepository.Consultar();
                return _mapper.Map<List<CprmDto>>(listaCprm.ToList());
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<CprmDto>> Lista(string descricao)
        {
            try
            {
                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select  * from Cprm where lTrim(rTrim(descricao)) like '%{descricao}%'
                            order by codcprm";
                }
                else 
                {
                    qry = $@"select * from Cprm 
                            order by codcprm";
                }

                //var cprmDto = await _cprmRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationCprmDto(cprmDto);
                var cprmDt = await _cprmRepository.GetDataTable(qry);
                var result = await GetCprmDt(cprmDt);
                return  result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<CprmDto>> GetCprmDt(DataTable cprmDt)
        {
            var cprmList=new List<CprmDto>();
            foreach (var dr in cprmDt.AsEnumerable())
            {
                var cprm=GetCprmDtDr(dr);
                cprmList.Add(cprm);
            }
            return cprmList;
        }

        private CprmDto GetCprmDtDr(DataRow dr)
        {
            var cprm = new CprmDto();
            cprm.Codcprm = !string.IsNullOrEmpty(dr["codcprm"].ToString()) ? Convert.ToDecimal(dr["codcprm"]) : 0;
            cprm.Provchave = dr["provchave"].ToString()!.Trim();
            cprm.Descricao = dr["descricao"].ToString()!.Trim();
            cprm.Localizacao = dr["localizacao"].ToString()!.Trim();
            cprm.Telefax = dr["telefax"].ToString()!.Trim();
            cprm.Email = dr["email"].ToString()!.Trim();
            cprm.Telefone = dr["telefone"].ToString()!.Trim();
            cprm.NrRuaAvenida = dr["nr_rua_avenida"].ToString()!.Trim();
            cprm.Qcriou = dr["qcriou"].ToString()!.Trim();
            cprm.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
            cprm.Qalterou = dr["qalterou"].ToString()!.Trim();
            cprm.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
            return cprm;
        }

        private async Task<PaginationResponse<List<CprmDto>>> ConvertToPaginationCprmDto(DAL.Repository.PaginationResponse<List<Cprm>> Cprm)
        {
            var data = GetConvertToCprmDto(Cprm.Data);

            var result = new PaginationResponse<List<CprmDto>>(Cprm.TotalCount, data, Cprm.CurrentPageNumber, Cprm.PageSize);

            return result;
        }
        
        private List<CprmDto> GetConvertToCprmDto(List<Cprm> CprmData)
        {
            var listCprm = new List<CprmDto>();

            foreach (var cprm in CprmData)
            {
                var cprmDto = GetCprm(cprm);
                listCprm.Add(cprmDto);
            }
            return listCprm;
        }

        private CprmDto GetCprm(Cprm cprm)
        {
            var cprmDto = new CprmDto();
            cprmDto.Codcprm = cprm.Codcprm;
            cprmDto.Provchave = cprm.Provchave;
            cprmDto.Descricao = cprm.Descricao;
            cprmDto.Localizacao = cprm.Localizacao;
            cprmDto.Telefax = cprm.Telefax;
            cprmDto.Email = cprm.Email;
            cprmDto.Telefone = cprm.Telefone;
            cprmDto.NrRuaAvenida = GetRuaAvenida(cprmDto.Provchave).Result;
            cprmDto.Qcriou = cprm.Qcriou;
            cprmDto.Qcdatahora = cprm.Qcdatahora;
            cprmDto.Qalterou = cprm.Qalterou;
            cprmDto.Qadatahora = cprm.Qadatahora;
            return cprmDto;
        }

        private async Task<string> GetRuaAvenida(string provchave)
        {
            var qry = $"select nr_rua_avenida,* from cprm where lTrim(rTrim(provchave))='{provchave.Trim()}'";
            var ruaAvenidaDt = await _cprmRepository.GetDataTable(qry);
            if (ruaAvenidaDt.Rows.Count>0)
            {
                var ruaavenida = ruaAvenidaDt.Rows[0]["nr_rua_avenida"].ToString();
                return ruaavenida;
            }
            else
            {
                return "";
            }
        }

        public async Task<CprmDto> Criar(CprmDto modelo)
        {
            try
            {
                modelo.Provchave = Pbl.Stamp().Trim();
                modelo.Qalterou = "";
                var cprmCriado = await _cprmRepository.Criar(_mapper.Map<Cprm>(modelo));
                if (string.IsNullOrEmpty(cprmCriado.Provchave))
                {
                    throw new TaskCanceledException("Não foi possivel criar CPRM");
                }

                var query = await _cprmRepository.Consultar(u => u.Provchave == cprmCriado.Provchave);
                cprmCriado = query.First();

                return _mapper.Map<CprmDto>(cprmCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(CprmDto modelo)
        {
            try
            {
                var cprmModelo = _mapper.Map<Cprm>(modelo);
                var CprmEncontrado = await _cprmRepository.Obter(u => u.Provchave == modelo.Provchave);
                if (CprmEncontrado == null)
                {
                    throw new TaskCanceledException("CPRM nao existe");
                }
                #region Passarem de Parametro
                
                CprmEncontrado.Codcprm = cprmModelo.Codcprm;
                CprmEncontrado.Descricao = cprmModelo.Descricao;
                CprmEncontrado.Localizacao = cprmModelo.Localizacao;
                CprmEncontrado.Telefax = cprmModelo.Telefax;
                CprmEncontrado.Email = cprmModelo.Email;
                CprmEncontrado.Telefone = cprmModelo.Telefone;
                CprmEncontrado.NrRuaAvenida = cprmModelo.NrRuaAvenida;
                //CprmEncontrado.Qcriou = cprmModelo.Qcriou;
                //CprmEncontrado.Qcdatahora = cprmModelo.Qcdatahora;
                CprmEncontrado.Qalterou = cprmModelo.Qalterou;
                CprmEncontrado.Qadatahora = cprmModelo.Qadatahora;
                #endregion

                bool resposta = await _cprmRepository.Editar(CprmEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel actualizar CPRM");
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
                var CprmEncontrado = await _cprmRepository.Obter(u =>
                    u.Provchave == id.Trim());
                if (CprmEncontrado == null)
                {
                    throw new TaskCanceledException("Cprm não existe");
                }

                bool resposta = await _cprmRepository.Eliminar(CprmEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel eliminar Cprm");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo()
        {
            int codcprm = await _cprmRepository.Maxiomo("cprm", "codcprm", "");
            return codcprm;
        }
    }
}
