using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface INivelService
    {
        Task<List<NivelDto>> Lista();
        Task<List<NivelDto>> Lista(string descricao);
        Task<NivelDto> Criar(NivelDto modelo);
        Task<bool> Editar(NivelDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo(string codnivel);
        NivelDto GetNivel(string recenNivel);
        Task<string> GetNivelDesc(string nivel);
        NivelDto GetNiveByChave(string nivelchave);
    }
}
