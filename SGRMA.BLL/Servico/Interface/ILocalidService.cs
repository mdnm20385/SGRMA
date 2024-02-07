using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface ILocalidService
    {
        Task<List<LocalidDto>> Lista();
        Task<List<LocalidDto>> Lista(string padchave);
        Task<LocalidDto> Criar(LocalidDto modelo);
        Task<bool> Editar(LocalidDto modelo);
        Task<bool> Eliminar(string id);
        Task<List<LocalidDto>> GetLocalidByPad(string padchave);
        Task<int> GetMaxCodigo(string padchave);
        LocalidDto GetLocalidDesc(string recenMorlocalidade);
        Task<List<LocalidDto>> GetLocalidByPadDesc(string pad);
        Task<string> GetLocalidchaveByLocal(string localid);
        LocalidDto GetLocalidByChave(string reclocalidchave);
    }
}
