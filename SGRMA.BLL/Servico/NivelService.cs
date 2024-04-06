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
    public class NivelService : INivelService
    {
        private readonly IGenericRepository<Nivel> _nivelRepository;
        private readonly IMapper _mapper;

        public NivelService(IGenericRepository<Nivel> nivelRepository, IMapper mapper)
        {
            _nivelRepository = nivelRepository;
            _mapper = mapper;
        }
        public async Task<List<NivelDto>> Lista()
        {
            try
            {
                var qry = $"select * from nivel";
                var docDt = _nivelRepository.GetDataTable(qry).Result;
                var nivelList = new List<NivelDto>();
                foreach (DataRow item in docDt.Rows)
                {
                    var nivelDto = new NivelDto();
                    nivelDto.Codnivel = Convert.ToDecimal(item["codnivel"]);
                    nivelDto.Nivelchave = item["nivelchave"].ToString()!.Trim();
                    nivelDto.Descricao = item["descricao"].ToString()!.Trim();
                    nivelList.Add(nivelDto);
                }

                return nivelList;
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<NivelDto>> Lista(string descricao)
        {
            try
            {
                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from nivel where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%' and descricao<>''
                            order by codnivel";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from nivel where descricao<>''
                            order by codnivel";
                }

                //var nivelDto = await _nivelRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationNivelDto(nivelDto);
                var nivelDt = await _nivelRepository.GetDataTable(qry);
                var result = await GetNivelDt(nivelDt);
                return  result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<NivelDto>> GetNivelDt(DataTable nivelDt)
        {
            var nivelList=new List<NivelDto>();
            foreach (var dr in nivelDt.AsEnumerable())
            {
                var nivel = GetNiveldtDr(dr);
                nivelList.Add(nivel);
            }
            return nivelList;
        }

        private NivelDto GetNiveldtDr(DataRow dr)
        {
            var nivel = new NivelDto();
            nivel.Codnivel = !string.IsNullOrEmpty(dr["codnivel"].ToString()) ? Convert.ToDecimal(dr["codnivel"]) : 0;
            nivel.Descricao = dr["descricao"].ToString()!.Trim();
            nivel.Qcriou = dr["qcriou"].ToString()!.Trim();
            nivel.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
            nivel.Qalterou = dr["qalterou"].ToString()!.Trim();
            nivel.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
            nivel.Nivelchave = dr["nivelchave"].ToString()!.Trim();
            return nivel;
        }

        private async Task<PaginationResponse<List<NivelDto>>> ConvertToPaginationNivelDto(DAL.Repository.PaginationResponse<List<Nivel>> nivel)
        {
            var data = GetConvertToNivelDto(nivel.Data);

            var result = new PaginationResponse<List<NivelDto>>(nivel.TotalCount, data, nivel.CurrentPageNumber, nivel.PageSize);

            return result;
        }
        
        private List<NivelDto> GetConvertToNivelDto(List<Nivel> nivelData)
        {
            var listNivel = new List<NivelDto>();

            foreach (var nivel in nivelData)
            {
                var nivelDto = GetNivel(nivel);
                listNivel.Add(nivelDto);
            }
            return listNivel;
        }

        private NivelDto GetNivel(Nivel nivel)
        {
            var niv = new NivelDto();
            niv.Codnivel = nivel.Codnivel;
            niv.Descricao = nivel.Descricao;
            niv.Qcriou = nivel.Qcriou;
            //niv.Qcdatahora = nivel.Qcdatahora.ToString("dd/MM/yyyy");
            niv.Qcdatahora = nivel.Qcdatahora;
            niv.Qalterou = nivel.Qalterou;
            niv.Qadatahora = nivel.Qadatahora;
            niv.Nivelchave = nivel.Nivelchave;
            return niv;
        }
        private Nivel GetNivels(NivelDto nivel)
        {
            var datac = Convert.ToDateTime(nivel.Qcdatahora);
            var qcdata = datac.Year + "-" + datac.Month + "-" + datac.Day;

            var dataa = Convert.ToDateTime(nivel.Qadatahora);
            var qadata = dataa.Year + "-" + dataa.Month + "-" + dataa.Day;

            var niv = new Nivel();
            niv.Codnivel = nivel.Codnivel;
            niv.Descricao = nivel.Descricao;
            niv.Qcriou = nivel.Qcriou;
            niv.Qcdatahora = Convert.ToDateTime(qcdata);
            niv.Qalterou = nivel.Qalterou;
            niv.Qadatahora = Convert.ToDateTime(qadata);
            niv.Nivelchave = nivel.Nivelchave;
            return niv;
        }

        

        public async Task<NivelDto> Criar(NivelDto modelo)
        {
            try
            {
                modelo.Nivelchave = Pbl.Stamp().Trim();
                modelo.Qalterou = "";

                var nivelCriado = await _nivelRepository.Criar(_mapper.Map<Nivel>(modelo));
                
                if (string.IsNullOrEmpty(nivelCriado.Nivelchave))
                {
                    throw new TaskCanceledException("Não foi possivel criar nivel");

                }

                var query = await _nivelRepository.Consultar(u => u.Nivelchave == nivelCriado.Nivelchave);
                nivelCriado = query.First();

                return _mapper.Map<NivelDto>(modelo);

            }
            catch(Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<bool> Editar(NivelDto modelo)
        {
            try
            {
                //var nivelModelo = _mapper.Map<Nivel>(modelo);
                var nivelModelo = GetNivels(modelo);
                var nivelEncontrado = await _nivelRepository.Obter(u => u.Nivelchave == modelo.Nivelchave);
                if (nivelEncontrado == null)
                {
                    throw new TaskCanceledException("Nivel nao existe");
                }
                #region Passarem de Parametro

                nivelEncontrado.Codnivel = nivelModelo.Codnivel;
                nivelEncontrado.Descricao = nivelModelo.Descricao;
                //nivelEncontrado.Qcriou = nivelModelo.Qcriou;
                //nivelEncontrado.Qcdatahora = nivelModelo.Qcdatahora;
                nivelEncontrado.Qalterou = nivelModelo.Qalterou;
                nivelEncontrado.Qadatahora = nivelModelo.Qadatahora;
        #endregion

        bool resposta = await _nivelRepository.Editar(nivelEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar nivel");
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
                var nivelEncontrado = await _nivelRepository.Obter(u =>
                    u.Nivelchave == id);
                if (nivelEncontrado == null)
                {
                    throw new TaskCanceledException("Nivel nao existe");
                }

                bool resposta = await _nivelRepository.Eliminar(nivelEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar nivel");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo(string codnivel)
        {
            var condicao = string.Empty;
            if (!string.IsNullOrEmpty(codnivel))
            {
                condicao = $"codnivel='{codnivel}'";
            }

            int codlocalid = await _nivelRepository.Maxiomo("nivel", "codnivel", condicao);
            return codlocalid;
        }
        
        public NivelDto GetNivel(string recenNivel)
        {
            var nivelDto = new NivelDto();
            if (!string.IsNullOrEmpty(recenNivel))
            {
                var qry = $"select * from nivel where lTrim(rTrim(descricao))='{recenNivel.Trim()}'";
                var nivelDt = _nivelRepository.GetDataTable(qry).Result;
                nivelDto.Codnivel = Convert.ToDecimal(nivelDt.Rows[0]["codnivel"]);
                nivelDto.Nivelchave = nivelDt.Rows[0]["nivelchave"].ToString()!.Trim();
                nivelDto.Descricao = nivelDt.Rows[0]["descricao"].ToString()!.Trim();
                return nivelDto;
            }
            else
            {
                return nivelDto;
            }
        }

        public async Task<string> GetNivelDesc(string nivel)
        {
            try
            {
                if (!string.IsNullOrEmpty(nivel))
                {
                    var qry = $"select * from nivel where lTrim(rTrim(descricao)) ='{nivel.Trim()}'";
                    var dt = await _nivelRepository.GetDataTable(qry);
                    if (dt.Rows.Count>0)
                    {
                        var result = dt.Rows[0]["nivelchave"].ToString()!.Trim();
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

        public NivelDto GetNiveByChave(string nivelchave)
        {
            var nivel = new NivelDto();
            if (!string.IsNullOrEmpty(nivelchave))
            {
                var qry = $"select * from nivel where lTrim(rTrim(nivelchave)) ='{nivelchave.Trim()}'";
                var dt = _nivelRepository.GetDataTable(qry).Result;
                nivel.Codnivel = Convert.ToDecimal(dt.Rows[0]["codnivel"]);
                nivel.Descricao = dt.Rows[0]["descricao"].ToString()!.Trim();
                nivel.Qcriou = dt.Rows[0]["qcriou"].ToString()!.Trim();
                nivel.Qcdatahora = Convert.ToDateTime(dt.Rows[0]["qcdatahora"]);
                nivel.Qalterou = dt.Rows[0]["qalterou"].ToString()!.Trim();
                nivel.Qadatahora = Convert.ToDateTime(dt.Rows[0]["qadatahora"]);
                nivel.Nivelchave = dt.Rows[0]["nivelchave"].ToString()!.Trim();
                return nivel;
            }
            else
            {
                return nivel;
            }
        }
    }
}
