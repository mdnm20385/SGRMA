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
    public class UnidadeService : IUnidadeService
    {
        private readonly IGenericRepository<Unidade> _unidadeRepository;
        private readonly IMapper _mapper;

        public UnidadeService(IGenericRepository<Unidade> unidadeRepository, IMapper mapper)
        {
            _unidadeRepository = unidadeRepository;
            _mapper = mapper;
        }
        public async Task<List<UnidadeDto>> Lista()
        {
            try
            {
                var listaUnidade = await _unidadeRepository.Consultar();
                return _mapper.Map<List<UnidadeDto>>(listaUnidade.ToList());
            }
            catch(Exception e)
            {
                throw new TaskCanceledException(e.Message);
            }
        }


        public async Task<List<UnidadeDto>> Lista(string descricao,string tipo)
        {
            try
            {
                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from unidade where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%' and tipo={tipo} and descricao<>''
                            order by codunid";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from unidade where tipo={tipo} and descricao<>''
                            order by codunid";
                }

                //var unidadeDto = await _unidadeRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationUnidadeDto(unidadeDto);
                var unidadeDt = await _unidadeRepository.GetDataTable(qry);
                var result = await GetUnidadeDr(unidadeDt);
                return result;
            }
            catch(Exception e)
            {
                throw new TaskCanceledException(e.Message);
            }
        }

        private async Task<List<UnidadeDto>> GetUnidadeDr(DataTable unidadeDt)
        {
            var unidadeList=new List<UnidadeDto>();
            foreach (var dr in unidadeDt.AsEnumerable())
            {
                var unidade = GetUnidadeDtDr(dr);
                unidadeList.Add(unidade);
            }
            return unidadeList;
        }

        private UnidadeDto GetUnidadeDtDr(DataRow dr)
        {
            var unidade = new UnidadeDto();
            unidade.Codunid = !string.IsNullOrEmpty(dr["codunid"].ToString()) ? Convert.ToDecimal(dr["codunid"]) : 0;
            unidade.Descricao = dr["Descricao"].ToString();
            unidade.Tipo = !string.IsNullOrEmpty(dr["tipo"].ToString()) ? Convert.ToDecimal(dr["tipo"]) : 0;
            unidade.Unidchave = dr["unidchave"].ToString();
            return unidade;
        }

        private async Task<Task<PaginationResponse<List<UnidadeDto>>>> GetUnidadeDt(DataTable unidadeDt)
        {
            throw new NotImplementedException();
        }

        private async Task<PaginationResponse<List<UnidadeDto>>> ConvertToPaginationUnidadeDto(DAL.Repository.PaginationResponse<List<Unidade>> unidade)
        {
            var data = GetConvertToUnidadeDto(unidade.Data);

            var result = new PaginationResponse<List<UnidadeDto>>(unidade.TotalCount, data, unidade.CurrentPageNumber, unidade.PageSize);
            await Task.Delay(1);
            return result;
        }
        
        private List<UnidadeDto> GetConvertToUnidadeDto(List<Unidade> unidadeData)
        {
            var listUnidade = new List<UnidadeDto>();

            foreach (var unidade in unidadeData)
            {
                var unidadeDto = GetUnidade(unidade);
                listUnidade.Add(unidadeDto);
            }
            return listUnidade;
        }

        private UnidadeDto GetUnidade(Unidade unidade)
        {
            var unid = new UnidadeDto();
            unid.Codunid = unidade.Codunid;
            unid.Descricao = unidade.Descricao;
            unid.Tipo = unidade.Tipo;
            unid.Unidchave = unidade.Unidchave;
            return unid;
        }

        public async Task<UnidadeDto> Criar(UnidadeDto modelo)
        {
            try
            {
                modelo.Unidchave = Pbl.Stamp().Trim();
                var unidadeCriado = await _unidadeRepository.Criar(_mapper.Map<Unidade>(modelo));
                if (string.IsNullOrEmpty(unidadeCriado.Unidchave))
                {
                    throw new TaskCanceledException("Não foi possivel criar recen");
                }

                var query = await _unidadeRepository.Consultar(u => u.Unidchave == unidadeCriado.Unidchave);
                unidadeCriado = query.First();

                return _mapper.Map<UnidadeDto>(unidadeCriado);

            }
            catch(Exception e)
            {
                throw new TaskCanceledException(e.Message);
            }
        }

        public async Task<bool> Editar(UnidadeDto modelo)
        {
            try
            {
                var unidadeModelo = _mapper.Map<Unidade>(modelo);
                var unidadeEncontrado = await _unidadeRepository.Obter(u => u.Unidchave == modelo.Unidchave);
                if (unidadeEncontrado == null)
                {
                    throw new TaskCanceledException("Unidade nao existe");
                }
                #region Passarem de Parametro

                unidadeEncontrado.Codunid = unidadeModelo.Codunid;
                unidadeEncontrado.Descricao = unidadeModelo.Descricao;
                unidadeEncontrado.Tipo = unidadeModelo.Tipo;
        #endregion

        bool resposta = await _unidadeRepository.Editar(unidadeEncontrado);
        if (!resposta)
        {
            throw new TaskCanceledException("Nao foi possivel actualizar unidade");
                }
        else
        {
            return true;
                }
                    
                
            }
            catch (Exception e)
            {
                throw new TaskCanceledException(e.Message);
            }
        }

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var auxiliarEncontrado = await _unidadeRepository.Obter(u =>
                    u.Unidchave == id);
                if (auxiliarEncontrado == null)
                {
                    throw new TaskCanceledException("Unidade nao existe");
                }

                var resposta = await _unidadeRepository.Eliminar(auxiliarEncontrado);

                if (!resposta)
                {
                    throw new TaskCanceledException("Não foi possivel eliminar unidade");
                }
                else
                {
                    return true;
                }

                
            }
            catch(Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<int> GetMaxCodigo(int tipo)
        {
            var condicao = string.Empty;
            if (tipo>0)
            {
                condicao = $"tipo={tipo}";
            }

            int codlocalid = await _unidadeRepository.Maxiomo("unidade", "codunid", condicao);
            return codlocalid;
        }

        public async Task<string> GetUnidadechave(string unid)
        {
            try
            {
                if (!string.IsNullOrEmpty(unid))
                {
                    var qry = $"select * from unidade where lTrim(rTrim(descricao)) ='{unid.Trim()}'";
                    var dt = await _unidadeRepository.GetDataTable(qry);
                    if (dt.Rows.Count>0)
                    {
                        var result = dt.Rows[0]["unidchave"].ToString()!.Trim();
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

        public async Task<List<UnidadeDto>> GetUnidadeTipos(string tipo)
        {
            try
            {
                var unidList = new List<UnidadeDto>();
                if (!string.IsNullOrEmpty(tipo))
                {
                    var qry = $"select  * from unidade where tipo={tipo.Trim()}";
                    var unidadeDt = await _unidadeRepository.GetDataTable(qry);
                    foreach (DataRow dr in unidadeDt.Rows)
                    {
                        var unidDto = new UnidadeDto();
                        unidDto.Codunid = Convert.ToDecimal(dr["codunid"]);
                        unidDto.Descricao = dr["descricao"].ToString();
                        unidDto.Tipo = Convert.ToDecimal(dr["tipo"]);
                        unidDto.Unidchave = dr["unidchave"].ToString();
                        unidList.Add(unidDto);
                    }

                    return unidList;
                }
                else
                {
                    return unidList;
                }
            }
            catch(Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public UnidadeDto GetUnidadeByChave(string unidchave)
        {
            try
            {
                var unid = new UnidadeDto();
                if (!string.IsNullOrEmpty(unidchave))
                {
                    var qry = $"select * from unidade where lTrim(rTrim(unidchave)) ='{unidchave.Trim()}'";
                    var dt =  _unidadeRepository.GetDataTable(qry).Result;
                    unid.Codunid = Convert.ToDecimal(dt.Rows[0]["codunid"]);
                    unid.Descricao = dt.Rows[0]["descricao"].ToString()!.Trim();
                    unid.Tipo = Convert.ToDecimal(dt.Rows[0]["tipo"]);
                    unid.Unidchave = dt.Rows[0]["unidchave"].ToString()!.Trim();
                    return unid;
                }
                else
                {
                    return unid;
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

        }

       
    }
}
