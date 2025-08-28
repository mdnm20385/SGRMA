using System.Linq.Expressions;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace SGRMA.DAL.Repository.Interface
{
    public interface IAntigoSistRepository<TModel>
    {        Task<IQueryable<TModel>> Consultar(Expression<Func<TModel, bool>> filtro = null);
    }
    
}
