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
    public class AuxiliarService:IAuxiliarService
    {
        private readonly IGenericRepository<Auxiliar> _auxiliarRepository;
        private readonly IMapper _mapper;

        public AuxiliarService(IGenericRepository<Auxiliar> auxiliarRepository, IMapper mapper)
        {
            _auxiliarRepository = auxiliarRepository;
            _mapper = mapper;
        }
        public async Task<List<AuxiliarDto>> Lista()
        {
            try
            {
                var listaAuxiliar = await _auxiliarRepository.Consultar();
                return _mapper.Map<List<AuxiliarDto>>(listaAuxiliar.ToList());
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<AuxiliarDto>> GetAuxiliarByTables(int tabela)
        {
            var qry = $"select * from auxiliar where tabela={tabela}";
            var auxiliarDt = await _auxiliarRepository.GetDataTable(qry);
            var auxiliarList = GetAuxiliarDtoList(auxiliarDt);
            return auxiliarList;
        }

        


        public async Task<List<AuxiliarDto>> Lista(string descricao,string tabela)
        {
            try
            {
                var qry = string.Empty;


                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from auxiliar where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%' and tabela={tabela}
                            order by codigo";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from auxiliar where tabela={tabela}
                            order by codigo";
                }

                //var auxiliarDto = await _auxiliarRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationAuxiliarDto(auxiliarDto);
                var auxiliarDt = await _auxiliarRepository.GetDataTable(qry);
                var result = await GetAuxiliarDt(auxiliarDt);
                return  result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<AuxiliarDto>> GetAuxiliarDt(DataTable auxiliarDt)
        {
            var auxiliarList=new List<AuxiliarDto>();
            foreach (var dr in auxiliarDt.AsEnumerable())
            {
                var auxiliar=GetAuxiliarDr(dr);
                auxiliarList.Add(auxiliar);
            }

            return auxiliarList;
        }

        private AuxiliarDto GetAuxiliarDr(DataRow dr)
        {
            var auxiliar = new AuxiliarDto();
            auxiliar.Codigo = !string.IsNullOrEmpty(dr["codigo"].ToString()) ? Convert.ToInt32(dr["codigo"]) : 0;
            auxiliar.Auxiliarchave = dr["auxiliarchave"].ToString();
            auxiliar.Descricao = dr["descricao"].ToString();
            auxiliar.Tabela = !string.IsNullOrEmpty(dr["tabela"].ToString()) ? Convert.ToDecimal(dr["tabela"]) : 0;
            return auxiliar;
        }

        private async Task<PaginationResponse<List<AuxiliarDto>>> ConvertToPaginationAuxiliarDto(DAL.Repository.PaginationResponse<List<Auxiliar>> auxiliar)
        {
            var data = GetConvertToAuxiliarDto(auxiliar.Data);

            var result = new PaginationResponse<List<AuxiliarDto>>(auxiliar.TotalCount, data, auxiliar.CurrentPageNumber, auxiliar.PageSize);

            return result;
        }
        
        private List<AuxiliarDto> GetConvertToAuxiliarDto(List<Auxiliar> auxiliarData)
        {
            var listAuxiliar = new List<AuxiliarDto>();

            foreach (var auxiliar in auxiliarData)
            {
                var auxiliarDto = GetAuxiliar(auxiliar);
                listAuxiliar.Add(auxiliarDto);
            }
            return listAuxiliar;
        }

        private AuxiliarDto GetAuxiliar(Auxiliar auxiliar)
        {
            var aux = new AuxiliarDto();
            aux.Auxiliarchave = auxiliar.Auxiliarchave;
            aux.Codigo = Convert.ToInt32(auxiliar.Codigo);
            aux.Descricao = auxiliar.Descricao;
            aux.Tabela = auxiliar.Tabela;
            return aux;
        }

        public async Task<AuxiliarDto> Criar(AuxiliarDto modelo)
        {
            try
            {
                modelo.Auxiliarchave = Pbl.Stamp().Trim();
                var auxiliarCriado = await _auxiliarRepository.Criar(_mapper.Map<Auxiliar>(modelo));
                if (string.IsNullOrEmpty(auxiliarCriado.Auxiliarchave))
                {
                    throw new TaskCanceledException("Não foi possivel criar "+modelo.Descricao);
                }

                var query = await _auxiliarRepository.Consultar(u => u.Auxiliarchave == auxiliarCriado.Auxiliarchave);
                auxiliarCriado = query.First();

                return _mapper.Map<AuxiliarDto>(auxiliarCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(AuxiliarDto modelo)
        {
            try
            {
                var auxiliarModelo = _mapper.Map<Auxiliar>(modelo);
                var auxiliarEncontrado = await _auxiliarRepository.Obter(u => u.Auxiliarchave == modelo.Auxiliarchave);
                if (auxiliarEncontrado == null)
                {
                    throw new TaskCanceledException(modelo.Descricao+" não existe");
                }
                #region Passarem de Parametro
                auxiliarEncontrado.Codigo = auxiliarModelo.Codigo;
                auxiliarEncontrado.Descricao = auxiliarModelo.Descricao;
                auxiliarEncontrado.Tabela = auxiliarModelo.Tabela;
        #endregion

        bool resposta = await _auxiliarRepository.Editar(auxiliarEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar auxiliar");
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
                var auxiliarEncontrado = await _auxiliarRepository.Obter(u =>
                    u.Auxiliarchave == id.Trim());
                if (auxiliarEncontrado == null)
                {
                    throw new TaskCanceledException("Auxiliar nao existe");
                }

                bool resposta = await _auxiliarRepository.Eliminar(auxiliarEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar auxiliar");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        private List<AuxiliarDto> GetAuxiliarDtoList(DataTable auxiliarDt)
        {
            var auxiliarList = new List<AuxiliarDto>();
            foreach (DataRow auxiliar in auxiliarDt.Rows)
            {
                var aux = new AuxiliarDto();
                aux.Auxiliarchave = auxiliar["Auxiliarchave"].ToString();
                aux.Codigo = Convert.ToInt32(auxiliar["Codigo"]);
                aux.Descricao = auxiliar["Descricao"].ToString();
                aux.Tabela = Convert.ToDecimal(auxiliar["Tabela"]);
                auxiliarList.Add(aux);
            }

            return auxiliarList;
        }

        public async Task<int> GetMaxCodigo(int tabela)
        {
            var condicao = string.Empty;
            if (tabela != 0)
            {
                condicao = $"tabela={tabela}";
            }

            int codlocalid = await _auxiliarRepository.Maxiomo("auxiliar", "codigo", condicao);
            return codlocalid;
        }

        public AuxiliarDto GetAuxiliarDesc(string descricao)
        {
            var provDto = new AuxiliarDto();
            if (!string.IsNullOrEmpty(descricao))
            {
                var qry = $"select * from auxiliar where lTrim(rTrim(descricao))='{descricao.Trim()}'";
                var auxiliarDt = _auxiliarRepository.GetDataTable(qry).Result;
                provDto.Auxiliarchave = auxiliarDt.Rows[0]["auxiliarchave"].ToString()?.Trim();
                provDto.Codigo = Convert.ToInt32(auxiliarDt.Rows[0]["Codigo"]);
                provDto.Descricao = auxiliarDt.Rows[0]["descricao"].ToString()?.Trim();
                provDto.Tabela = Convert.ToDecimal(auxiliarDt.Rows[0]["tabela"]);
                return provDto;
            }
            else
            {
                return provDto;
            }
        }

        public async Task<string> GetAuxiliarChaveByDesc(string desc)
        {
            try
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    var qry = $"select * from auxiliar where lTrim(rTrim(descricao)) ='{desc.Trim()}'";
                    var dt = await _auxiliarRepository.GetDataTable(qry);
                    if (dt.Rows.Count>0)
                    {
                        var result = dt.Rows[0]["auxiliarchave"].ToString()!.Trim();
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

        public async Task<string> GetAuxiliarDescByChave(string auxiliarchave)
        {
            try
            {
                if (!string.IsNullOrEmpty(auxiliarchave))
                {
                    var qry = $"select * from auxiliar where lTrim(rTrim(auxiliarchave)) ='{auxiliarchave.Trim()}'";
                    var dt = await _auxiliarRepository.GetDataTable(qry);
                    if (dt.Rows.Count > 0)
                    {
                        var result = dt.Rows[0]["descricao"].ToString()!.Trim();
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


    }
}
