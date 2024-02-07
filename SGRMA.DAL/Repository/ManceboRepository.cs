using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SGRMA.DAL.DbContext;
using SGRMA.DAL.Repository.Interface;
using SGRMA.Model;

namespace SGRMA.DAL.Repository
{
    public class ManceboRepository: GenericRepository<Mancebo>,IManceboRepository
    {
        private readonly DbSgrmContext _dbContext;
        public ManceboRepository(DbSgrmContext dbContext, UserManager<ApplicationUser> userManager, DbSgrmContextSql dbContextSql) : base(dbContext, userManager, dbContextSql)
        {
            _dbContext = dbContext;
        }
        public async Task<Mancebo> Registar(Mancebo modelo)
        {
            var mancebo = new Mancebo();
            using (var trasation = _dbContext.Database.BeginTransaction())
            {

            }

                return mancebo;

        }

        
    }
}
