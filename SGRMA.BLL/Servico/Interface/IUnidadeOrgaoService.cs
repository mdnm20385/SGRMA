using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IUnidadeOrgaoService
    {
        Task<List<UnidadeOrgaoDto>> Lista();
        Task<PaginationResponse<List<UnidadeOrgaoDto>>> Lista(string descricao,string orgaoStamp, int currentNumber, int pagesize);
        Task<UnidadeOrgaoDto> Criar(UnidadeOrgaoDto modelo);
        Task<bool> Editar(UnidadeOrgaoDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo(string codUnidadeOrgao);
        Task<List<UnidadeOrgaoDto>> GetUnidadeOrgaoByUnidade(string orgaoStamp);
    }
}
