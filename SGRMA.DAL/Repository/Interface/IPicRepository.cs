using System.Threading.Tasks;
using SGRMA.Model;

namespace SGRMA.DAL.Repository.Interface
{
    public interface IPicRepository
    {
        Task<Pic> Registar(Pic modelo);
    }
}
