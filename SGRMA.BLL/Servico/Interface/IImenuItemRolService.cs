using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IImenuItemRolService
    {
        Task<List<ImenuItemRolDto>> Lista();
        Task<int> GetCodigo();
        Task<ImenuItemRolDto> Criar(ImenuItemRolDto modelo);
        Task<bool> Editar(ImenuItemRolDto modelo);
        Task<bool> Eliminar(string id);
    }
}
