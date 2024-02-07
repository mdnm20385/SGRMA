using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IDispositivoInformaticoService
    {
        Task<List<DispositivoInformaticoDto>> Lista();
        Task<PaginationResponse<List<DispositivoInformaticoDto>>> Lista(string descricao, int currentNumber, int pagesize);
        Task<DispositivoInformaticoDto> Criar(DispositivoInformaticoDto modelo);
        Task<bool> Editar(DispositivoInformaticoDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo();
        Task<string> GetIpAddress();
    }
}
