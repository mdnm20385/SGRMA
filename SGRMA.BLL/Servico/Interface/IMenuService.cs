using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IMenuService
    {
        Task<List<MenuDto>> Lista(string idUtilizador);
        Task<MenuDto> Criar(MenuDto modelo);
        Task<bool> Editar(ImenuDto modelo);
        Task<bool> Eliminar(int id);
    }
}
