using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IDashBoardService
    {
        Task<DashBoardDto> Resumo();
    }
}
