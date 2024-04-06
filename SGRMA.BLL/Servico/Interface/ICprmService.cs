using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
namespace SGRMA.BLL.Servico.Interface
{
    public interface ICprmService
    {
        Task<List<CprmDto>> Lista();
        Task<List<CprmDto>> Lista(string descricao);
        Task<CprmDto> Criar(CprmDto modelo);
        Task<bool> Editar(CprmDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo();
    }
}
