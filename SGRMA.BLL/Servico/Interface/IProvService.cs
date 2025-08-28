using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IProvService
    {
        Task<List<ProvDto>> Lista();
        Task<List<ProvDto>> GetProvByCprms(string cprm);
        Task<ProvDto> Criar(ProvDto modelo);
        Task<bool> Editar(ProvDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo(string provchave);
        //string GetProvByDesc(string recenMorprov);
        Task<ProvDto> GetProvDesc(string recenMorprov);
        Task<string> GetProvchaves(string prov);
        Task<ProvDto> GetProvByChave(string recprovchave);
        Task<string> GetProvByStamp(string provchave);
    }
}
