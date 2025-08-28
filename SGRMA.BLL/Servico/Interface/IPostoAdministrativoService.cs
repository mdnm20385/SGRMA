using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IPostoAdministrativoService
    {
        Task<List<PadDto>> Lista();
        Task<List<PadDto>> Lista(string distchave);
        Task<PadDto> Criar(PadDto modelo);
        Task<bool> Editar(PadDto modelo);
        Task<bool> Eliminar(string id);
        Task<List<PadDto>> GetPadByDist(string distchave);
        Task<int> GetMaxCodigo(string distchave);
        Task<PadDto> GetPadDesc(string recenMorpad);
        Task<List<PadDto>> GetPadByDistDesc(string dist);
        Task<string> GetPadchaveByPad(string pad);
        Task<PadDto> GetPadByChave(string recpadchave);
        Task<string> GetPadByStamps(string padchave);
    }
}
