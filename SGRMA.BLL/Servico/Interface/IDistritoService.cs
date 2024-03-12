using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IDistritoService
    {
        Task<List<DistritoDto>> Lista();
        Task<List<DistritoDto>> Lista(string provchave);
        Task<DistritoDto> Criar(DistritoDto modelo);
        Task<bool> Editar(DistritoDto modelo);
        Task<bool> Eliminar(string id);
        Task<List<DistritoDto>> GetDistByProv(string provchave);
        Task<int> GetMaxCodigo(string provchave);
        DistritoDto GetDistDesc(string descricao);
        Task<List<DistritoDto>> GetDistByProvDesc(string prov);
        Task<string> GetDistchave(string dist);
        DistritoDto GetDistByChave(string distchave);
        Task<string> GetDistByStamp(string distchave);
    }
}
