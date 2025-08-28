using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface ITokenService
    { string CreateToken(ApplicationUser user,string rol);
    }
}
