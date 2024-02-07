using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IMensagemSmsService
    {
        Task<List<MensagemSmsDto>> Lista();
        Task<PaginationResponse<List<MensagemSmsDto>>> Lista(string situacao, int currentNumber, int pagesize);
        Task<MensagemSmsDto> Criar(MensagemSmsDto modelo);
        Task<bool> Editar(MensagemSmsDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo();
    }
}
