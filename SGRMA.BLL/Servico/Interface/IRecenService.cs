using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IRecenService
    {
        Task<List<RecenDto>> Lista();
        Task<PaginationResponse<List<RecenDto>>> Lista(string nome, int tipo, int currentNumber, int pagesize);
        Task<RecenDto> Criar(RecenDto modelo);
        Task<bool> Editar(RecenDto modelo);
        Task<bool> Eliminar(string id);
        Task<PaginationResponse<List<RecenDto>>> GetRecenceador(string prov, DateTime dataInicio, DateTime dataFim, int currentNumber, int pagesize);
        Task<int> GetMaxCodigo(int tipo);
        Task<List<RecenDto>> GetRecenceadorActivo(string cprm,string recenNome, int opcao);
        Task<string> GetRecenseadorByNome(string nome);
        Task<List<RecenDto>> GetNomeContralador(string prov,string cond);
        Task<string> GetCprmByNome(string nome);
        Task<List<RecenDto>> PresidenteJuntaByprov(string provchave);
        Task<string> GetRecenByChave(string recenchave);
        
    }
}
