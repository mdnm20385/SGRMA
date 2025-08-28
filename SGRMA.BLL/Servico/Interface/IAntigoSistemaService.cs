using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model.AntigoSistema;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IAntigoSistemaService
    {
        Task<List<CadastroDto>> GetDataAntigoSistema(string nimnome, string login, string bd);
        Task<CadastroSituacaoDto> GetCadastroAntigoSistemas(string nim, string nome, string cprm, string login);
        Task<List<Cadastro>> Lista(string username, string basedados);
        Task SetLoginAntigoSistema(string login, string bd);
    }
}