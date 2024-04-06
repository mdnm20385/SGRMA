using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface ITipoGraficoSituacaoService
    {
        Task<List<TipoGraficoSituacaoDto>> Lista();
        Task<List<TipoGraficoSituacaoDto>> Lista(string descricao);
        Task<TipoGraficoSituacaoDto> Criar(TipoGraficoSituacaoDto modelo);
        Task<bool> Editar(TipoGraficoSituacaoDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo();
    }
}
