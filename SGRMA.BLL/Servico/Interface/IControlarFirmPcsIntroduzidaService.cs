using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IControlarFirmPcsIntroduzidaService
    {
        //Task<List<ProvDto>> GetProvList();
        Task<List<SituacaoDto>> GetSituacaoList();
        //Task<List<DistritoDto>> GetDistrito(string provchave);
        //GetPostoAdministrativo(string distchave);
        Task<List<ManceboDto>> GetFirmPcs(string prov, string dist, string pad, string localid, string situacao, string dataInicio, string dataFim);
    }
}
