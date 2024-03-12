using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.DTO.MenuCore;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IImenuService
    {
        //Task<List<ImenuDto>> Lista();
        Task<List<ImenuDto>> Lista(string userchave);
        Task<List<NavDataDto>> ListaCoreMenu(string userchave, bool develop);
        Task<List<ImenuDto>> GetLista();
        Task<PaginationResponse<List<ImenuDto>>> GetMenu(string descricao, int currentNumber, int pagesize);
        Task<ImenuDto> Criar(ImenuDto menu);
        Task<bool> Editar(ImenuDto menu);
        Task<bool> Eliminar(int id);
    }
}
