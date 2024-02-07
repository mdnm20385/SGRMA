using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IConfiguracaoMapaSituacaoService
    {
        Task<List<ConfiguracaoMapaSituacaoDto>> Lista();
        Task<PaginationResponse<List<ConfiguracaoMapaSituacaoDto>>> Lista(string descricao, int currentNumber, int pagesize);
        Task<ConfiguracaoMapaSituacaoDto> Criar(ConfiguracaoMapaSituacaoDto modelo);
        Task<bool> Editar(ConfiguracaoMapaSituacaoDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo();
    }
}
