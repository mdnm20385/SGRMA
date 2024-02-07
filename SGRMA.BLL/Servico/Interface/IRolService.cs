using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IRolService
    {
        Task<List<RolDto>> Lista();
        Task<RolDto> Criar(RolDto modelo);
        Task<bool> Editar(RolDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo();
        Task<PaginationResponse<List<RolDto>>> GetFuncao(string nome, int currentNumber, int pagesize);
    }
}
