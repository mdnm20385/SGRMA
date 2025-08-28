using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SGRMA.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SGRMA.DAL.Repository.Interface
{
    public interface IGenericRepository<TModel>
    {
        Task<TModel> Obter(Expression<Func<TModel, bool>> filtro);
        Task<TModel> Criar(TModel modelo);
        Task<bool> Editar(TModel modelo);
        Task<bool> Eliminar(TModel modelo);
        Task<IQueryable<TModel>> Consultar(Expression<Func<TModel, bool>> filtro=null);
        Task<string> InsertOrUpdate(string query);
        Task<DataTable> GetDataTable(string v);
        Task<PaginationResponse<List<TModel>>> GetObjectPagination(int currentNumber, int pagesize,string qry);
        Task<List<TModel>> GetObjectList(string qry);
        Task<TModel> GetObject(string qry);
        Task<int> Maxiomo(string tabela, string campo, string condicao);
        DatabaseFacade ReturnDataBaseContext();
        Task<DataTable> ConnectExistentUser(SqlConnection conexao, string query);
        Task<DataTable> GetDataAntigoSistema(string querry, SqlConnection conexao);

        Task<ApplicationUser> AddUserAsync(AddUser model);
        Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string oldPassword, string newPassword);

        Task<ApplicationUser> GetUserByUsernameAsync(string login);
        Task<string> GetTokePassAsync(ApplicationUser user);
        Task<string> CheckSingleQuote(string stringNome);
    }
}
