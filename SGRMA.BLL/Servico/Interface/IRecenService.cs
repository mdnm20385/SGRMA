using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IRecenService
    {
        Task<List<RecenDto>> Lista();
        Task<List<RecenDto>> Lista(string nome, string cprm, string rol, int tipo);
        Task<RecenDto> Criar(RecenDto modelo);
        Task<bool> Editar(RecenDto modelo);
        Task<bool> Eliminar(string id);
        Task<List<RecenDto>> GetRecenceador(string prov, DateTime dataInicio, DateTime dataFim);
        Task<int> GetMaxCodigo(int tipo);
        Task<List<RecenDto>> GetRecenceadorActivo(string cprm,string recenNome, int opcao);
        Task<string> GetRecenseadorByNome(string nome,string tipo); 
        Task<List<RecenDto>> GetNomeContralador(string prov,string funcao);
        Task<List<RecenDto>> GetControladorByNome(string nome);
        Task<string> GetCprmByNome(string nome);
        Task<List<RecenDto>> PresidenteJuntaByprov(string provchave);
        Task<string> GetRecenByChave(string recenchave);

       
    }
}
