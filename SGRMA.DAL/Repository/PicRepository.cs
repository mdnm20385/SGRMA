using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SGRMA.DAL.DbContext;
using SGRMA.DAL.Repository.Interface;
using SGRMA.Model;

namespace SGRMA.DAL.Repository
{
    public class PicRepository : GenericRepository<Pic>, IPicRepository
    {
        private readonly DbSgrmContext _dbContext;
        public PicRepository(DbSgrmContext dbContext, UserManager<ApplicationUser> userManager, DbSgrmContextSql dbContextSql) : base(dbContext, userManager, dbContextSql)
        {
            _dbContext = dbContext;
        }
        public async Task<Pic> Registar(Pic modelo)
        {
            var pic = new Pic();
            using (var trasation = _dbContext.Database.BeginTransaction())
            {

            }

            return pic;

        }

        
    }
}
