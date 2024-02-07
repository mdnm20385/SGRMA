using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface ISitService
    {
        Task<List<SitDto>> Lista();
        Task<PaginationResponse<List<SitDto>>> Lista(string descricao,int tabela, int currentNumber, int pagesize);
        Task<SitDto> Criar(SitDto modelo);
        Task<bool> Editar(SitDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo(int tabela);
        Task<List<SitDto>> GetSitDesmobilizados();
        Task<List<SitDto>> GetSitByTables(int tabela);
        SitDto GetSitDesc(string descricao);
        Task<string> GetSitDescChave(string desc);
        SitDto GetSitByChave(string sitchave);
        Task<List<SitlDto>> GetSitl();
        Task<List<SitDto>> GetSituacao();
    }
}
