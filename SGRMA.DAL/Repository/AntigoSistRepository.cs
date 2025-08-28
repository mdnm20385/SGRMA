using SGRMA.DAL.Repository.Interface;
using System.Linq.Expressions;
using System.Linq;
using System.Threading.Tasks;
using System;
using SGRMA.DAL.ConexaoAntigoSistema.AntigoSistemaConexao;

namespace SGRMA.DAL.Repository
{
    public class AntigoSistRepository<TModelo> : IAntigoSistRepository<TModelo> where TModelo : class
    {
        private readonly AntigoSistemaDbContext _dbContext;
        public AntigoSistRepository(string connectionString)
        {
            _dbContext = new AntigoSistemaDbContext(connectionString);
        }
        

        public async Task<IQueryable<TModelo>> Consultar(Expression<Func<TModelo, bool>> filtro = null)
        {
            try
            {
                IQueryable<TModelo> queryModelo = filtro == null ? _dbContext.Set<TModelo>() : _dbContext.Set<TModelo>().Where(filtro);

                return queryModelo;

            }
            catch (Exception e)
            {
                throw;
            }
        }
    }

    
}
