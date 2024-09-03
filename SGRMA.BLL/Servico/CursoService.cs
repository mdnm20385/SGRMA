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

        public async Task<CursoDto> GetCursochave(string curso)
        {
            try
            {
                if (!string.IsNullOrEmpty(curso))
                {
                    var qry = $"select * from curso where lTrim(rTrim(descricao)) ='{curso.Trim()}'";
                    var dt = await _cursoRepository.GetObject(qry);
                    return dt!=null ? _mapper.Map<Curso, CursoDto>(dt) : null;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

        }

        public async Task<CursoDto> GetCursoByChave(string cursochave)
        {
            try
            {
                if (!string.IsNullOrEmpty(cursochave))
                {
                    var qry = $"select * from curso where lTrim(rTrim(cursochave)) ='{cursochave.Trim()}'";
                    var dt =await _cursoRepository.GetObject(qry);
                    var curso = _mapper.Map<Curso, CursoDto>(dt);
                    return curso;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

        }
    }
}
