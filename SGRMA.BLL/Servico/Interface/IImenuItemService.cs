using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IImenuItemService
    {
        Task<List<ImenuItemDto>> Lista();
        Task<ImenuItemDto> CriarSubmenu(ImenuItemDto submenu);
        Task<bool> EditarSubmenu(ImenuItemDto submenu);
        Task<bool> EliminarSubmenu(int id);
    }
}
