using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IRegimeService
    {
        Task<List<RegimeDto>> Lista();
        Task<List<RegimeDto>> Lista(string descricao);
        Task<RegimeDto> Criar(RegimeDto modelo);
        Task<bool> Editar(RegimeDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo();
    }
}
