using System.Threading.Tasks;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico
{
    public class DashBoardService: IDashBoardService
    {
        public async Task<DashBoardDto> Resumo()
        {
            var dashBoardDto = new DashBoardDto();
            return dashBoardDto;
        }
    }
}
