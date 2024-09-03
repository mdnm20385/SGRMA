using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IMenuRolService
    {
        Task<List<MenuRolDto>> Lista();
        Task<MenuRolDto> Criar(MenuRolDto modelo);
        Task<bool> Editar(MenuRolDto modelo);
        Task<bool> Eliminar(string id);
    }
}
