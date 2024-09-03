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
        Task<List<DashBoardDto>> GetMapaSituacaoManceboPcAdmins();
        Task<DashBoardDto> GetSituacaoManceboAdmins();
        Task<DashBoardDto> GetSituacaoManceboDelegados(string cprm);
        Task<List<DashBoardDto>> GetMapaSituacaoManceboDelegado(string cprm);
        Task<DashBoardDto> GetSituacaoManceboReservas(string cprm);
        Task<List<DashBoardDto>> GetMapaSituacaoManceboReservas(string cprm);
        Task<DashBoardDto> GetSituacaoManceboRh();
        Task<List<DashBoardDto>> GetMapaSituacaoManceboRh();
        Task<List<DashBoardDto>> GetMapaSituacaoManceboPcsAdmin();
        Task<List<DashBoardDto>> GetMapaSituacaoManceboFirmPcsAdmin();
    }
}
