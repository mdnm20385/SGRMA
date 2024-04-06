using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IUsuarService
    {
        Task<List<UsuarDto>> Lista();
        Task<List<UsuarDto>> GetUsuars(string nome);
        Task<SessionDto> ValidarCredenciais(string login, string senha);
        Task<SignInResult> ValidarCredenciais(LoginDto login);
        string CreateToken(ApplicationUser user);
        Task<UsuarDto> Criar(UsuarDto modelo);
        Task<bool> Editar(UsuarDto modelo);
        Task<bool> Eliminar(string id);
        Task<List<UsuarDto>> GetUsuarByProv(string descricao, bool drm);
        Task<UsuarDto> GetUserByChave(string descricao);
        Task<SessionDto> GetUserByLogins(string login);
        Task<string> Enviaremailrecuperarsenha(string login);
        Task<List<UsuarDto>> GetDelegado(string login);

        Task<string> AssociarFuncaoUtilizadors(string nome, string rol);
        Task<string> Mudarsenhas(string login, string senhaActual, string novaSenha, string confirmarSenha);
        Task<int> GetMaxCodigo();
        Task<string> RemoverTelefone(string telefonechave);
        Task<string> RemoverEmail(string emailchave);
        Task<string> GetActivarUtilizadors(string userchave, string username);
        Task<Usuar> GetResetSenhas(string userchave);
        Task<string> ResetSenhas(string login, string antigaSenha, string novaSenha);
        Task<List<UsuarDto>> GetDelegadoByCprm(string cprm);
    }
}
