using System.Threading.Tasks;
using SGRMA.Model;

namespace SGRMA.DAL.Repository.Interface
{
    public interface IManceboRepository
    {
        Task<Mancebo> Registar(Mancebo modelo);
    }
}
