using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IComputerInfoService
    {
        Task<ComputerInfoDto> GetComputerInfo();
        Task<ComputerInfoDto> RegisterProtocolHandler();
        Task<MacAddressDispositivoDto> Criar(ComputerInfoDto comp);
        Task<MacAddressDispositivoDto> GetMac(string username);
    }
}
