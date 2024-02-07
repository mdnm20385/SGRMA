using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IUnidadeService
    {
        Task<List<UnidadeDto>> Lista();
        Task<PaginationResponse<List<UnidadeDto>>> Lista(string descricao,string tipo, int currentNumber, int pagesize);
        Task<UnidadeDto> Criar(UnidadeDto modelo);
        Task<bool> Editar(UnidadeDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo(int tipo);
        Task<string> GetUnidadechave(string unid);
        Task<List<UnidadeDto>> GetUnidadeTipos(string tipo);
        UnidadeDto GetUnidadeByChave(string unidchave);
    }
}
