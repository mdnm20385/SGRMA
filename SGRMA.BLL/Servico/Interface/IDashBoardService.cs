using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IDashBoardService
    {
        Task<DashBoardDto> Resumo();
        Task<DashBoardDto> GetSituacaoManceboUsers(string login);
        Task<List<DashBoardDto>> GetMapaSituacaoManceboUsers(string login);
        Task<List<DashBoardDto>> GetMapaSituacaoManceboAdmins();
        Task<DashBoardDto> GetSituacaoManceboAdmins();
    }
}
