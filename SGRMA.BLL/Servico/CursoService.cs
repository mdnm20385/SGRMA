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
    public class CursoService : ICursoService
    {
        private readonly IGenericRepository<Curso> _cursoRepository;
        private readonly IMapper _mapper;

        public CursoService(IGenericRepository<Curso> cursoRepository, IMapper mapper)
        {
            _cursoRepository = cursoRepository;
            _mapper = mapper;
        }
        public async Task<List<CursoDto>> Lista()
        {
            try
            {
                var listaCurso = await _cursoRepository.Consultar();
                var lista = listaCurso.Where(x => x.Militar == false).ToList();
                return _mapper.Map<List<CursoDto>>(lista);
            }
            catch
            {
                throw;
            }
        }

       


        public async Task<List<CursoDto>> Lista(string descricao)
        {
            try
            {

                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from curso where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%' and descricao<>''
                            order by codigo";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from curso where descricao<>''
                            order by codigo ";
                }

                //var cursoDto = await _cursoRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationCursoDto(cursoDto);
                var cursoDt = await _cursoRepository.GetDataTable(qry);
                var result = await GetCursDt(cursoDt);
                return  result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<CursoDto>> GetCursDt(DataTable cursoDt)
        {
            var cursoList=new List<CursoDto>();
            foreach (var dr in cursoDt.AsEnumerable())
            {
                var curso=GetCursoDr(dr);
                cursoList.Add(curso);
            }
            return cursoList;
        }

        private CursoDto GetCursoDr(DataRow dr)
        {
            var curso = new CursoDto();
            curso.Codigo = !string.IsNullOrEmpty(dr["codigo"].ToString()) ? Convert.ToDecimal(dr["codigo"]) : 0;
            curso.Cursochave = dr["cursochave"].ToString();
            curso.Descricao = dr["descricao"].ToString();
            curso.Militar = Convert.ToBoolean(dr["militar"]);
            return curso;
        }

        private async Task<PaginationResponse<List<CursoDto>>> GetCursoDto(DataTable cursoDt)
        {
            throw new NotImplementedException();
        }

        private async Task<PaginationResponse<List<CursoDto>>> ConvertToPaginationCursoDto(DAL.Repository.PaginationResponse<List<Curso>> curso)
        {
            var data = GetConvertToCursoDto(curso.Data);

            var result = new PaginationResponse<List<CursoDto>>(curso.TotalCount, data, curso.CurrentPageNumber, curso.PageSize);

            return result;
        }
        
        private List<CursoDto> GetConvertToCursoDto(List<Curso> cursoData)
        {
            var listCurso = new List<CursoDto>();

            foreach (var curso in cursoData)
            {
                var cursoDto = GetCurso(curso);
                listCurso.Add(cursoDto);
            }
            return listCurso;
        }

        private CursoDto GetCurso(Curso curso)
        {
            var curs = new CursoDto();
            curs.Codigo = curso.Codigo;
            curs.Descricao = curso.Descricao;
            curs.Cursochave = curso.Cursochave;
            curs.Militar = curso.Militar;
            return curs;
        }

        public async Task<CursoDto> Criar(CursoDto modelo)
        {
            try
            {
                modelo.Cursochave = Pbl.Stamp().Trim();
                var cursoCriado = await _cursoRepository.Criar(_mapper.Map<Curso>(modelo));
                if (string.IsNullOrEmpty(cursoCriado.Cursochave))
                {
                    throw new TaskCanceledException("Não foi possivel criar curso");
                }

                var query = await _cursoRepository.Consultar(u => u.Cursochave == cursoCriado.Cursochave);
                cursoCriado = query.First();

                return _mapper.Map<CursoDto>(cursoCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(CursoDto modelo)
        {
            try
            {
                var cursoModelo = _mapper.Map<Curso>(modelo);
                var cursoEncontrado = await _cursoRepository.Obter(u => u.Cursochave == modelo.Cursochave);
                if (cursoEncontrado == null)
                {
                    throw new TaskCanceledException("Curso não existe");
                }
                #region Passarem de Parametro
                cursoEncontrado.Codigo = cursoModelo.Codigo;
                cursoEncontrado.Descricao = cursoModelo.Descricao;
                cursoEncontrado.Militar = cursoModelo.Militar;
        #endregion

        bool resposta = await _cursoRepository.Editar(cursoEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel actualizar curso");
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
                var cursoEncontrado = await _cursoRepository.Obter(u =>
                    u.Cursochave == id);
                if (cursoEncontrado == null)
                {
                    throw new TaskCanceledException("Curso nao existe");
                }

                bool resposta = await _cursoRepository.Eliminar(cursoEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel eliminar curso");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo()
        {
            int codCurso = await _cursoRepository.Maxiomo("curso", "codigo", "");
            return codCurso;
        }

        public async Task<string> GetCursochave(string curso)
        {
            try
            {
                if (!string.IsNullOrEmpty(curso))
                {
                    var qry = $"select * from curso where lTrim(rTrim(descricao)) ='{curso.Trim()}'";
                    var dt = await _cursoRepository.GetDataTable(qry);
                    if (dt.Rows.Count>0)
                    {
                        var result = dt.Rows[0]["cursochave"].ToString()!.Trim();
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

        public CursoDto GetCursoByChave(string cursochave)
        {
            try
            {
                var curso = new CursoDto();
                if (!string.IsNullOrEmpty(cursochave))
                {
                    var qry = $"select * from curso where lTrim(rTrim(cursochave)) ='{cursochave.Trim()}'";
                    var dt = _cursoRepository.GetDataTable(qry).Result;
                    curso.Codigo = Convert.ToDecimal(dt.Rows[0]["codigo"]);
                    curso.Descricao = dt.Rows[0]["descricao"].ToString();
                    curso.Cursochave= dt.Rows[0]["cursochave"].ToString();
                    curso.Militar = Convert.ToBoolean(dt.Rows[0]["militar"]);
                    return curso;
                }
                else
                {
                    return curso;
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

        }
    }
}
