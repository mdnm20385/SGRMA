using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IAuxiliarService
    {
        Task<List<AuxiliarDto>> Lista();
        Task<PaginationResponse<List<AuxiliarDto>>> Lista(string descricao,string tabela, int currentNumber, int pagesize);
        Task<AuxiliarDto> Criar(AuxiliarDto modelo);
        Task<bool> Editar(AuxiliarDto modelo);
        Task<bool> Eliminar(string id);
        Task<List<AuxiliarDto>> GetAuxiliarByTables(int tabela);
        Task<int> GetMaxCodigo(int tabela);
        AuxiliarDto GetAuxiliarDesc(string descricao);
        Task<string> GetAuxiliarChaveByDesc(string opcao);
        Task<string> GetAuxiliarDescByChave(string auxiliarchave);
    }
}
