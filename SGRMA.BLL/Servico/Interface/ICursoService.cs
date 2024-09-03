using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface ICursoService
    {
        Task<List<CursoDto>> Lista();
        Task<List<CursoDto>> Lista(string descricao);
        Task<CursoDto> Criar(CursoDto modelo);
        Task<bool> Editar(CursoDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo();
        Task<CursoDto> GetCursochave(string curso);
        Task<CursoDto> GetCursoByChave(string cursochave);
    }
}
