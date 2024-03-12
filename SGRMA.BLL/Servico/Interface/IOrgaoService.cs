using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IOrgaoService
    {
        Task<List<OrgaoDto>> Lista();
        Task<PaginationResponse<List<OrgaoDto>>> Lista(string orgaoDescricao, int currentNumber, int pagesize);
        Task<OrgaoDto> Criar(OrgaoDto modelo);
        Task<bool> Editar(OrgaoDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo(string codOrgao);
        Task<string> GetOrgaoByStamp(string orgaoStamp);
    }
}
