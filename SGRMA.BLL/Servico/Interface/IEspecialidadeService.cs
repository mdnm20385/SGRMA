using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IEspecialidadeService
    {
        Task<List<EspecialidadeDto>> Lista();
        Task<List<EspecialidadeDto>> Lista(string descricao);
        Task<EspecialidadeDto> Criar(EspecialidadeDto modelo);
        Task<bool> Editar(EspecialidadeDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo();
    }
}
