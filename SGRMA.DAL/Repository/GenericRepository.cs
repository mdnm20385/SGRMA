using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SGRMA.DAL.DbContext;
using SGRMA.DAL.Enum;
using SGRMA.DAL.Repository.Interface;
using SGRMA.Model;

namespace SGRMA.DAL.Repository
{
    public class GenericRepository<TModelo>:IGenericRepository<TModelo> where TModelo:class
    {
        private readonly DbSgrmContext _dbContext;
        private readonly DbSgrmContextSql _dbContextSql;
        private SqlConnection _sqlCon;
        private SqlCommand _cmd;
        private readonly UserManager<ApplicationUser> _userManager;

        public GenericRepository(DbSgrmContext dbContext, UserManager<ApplicationUser> userManager, DbSgrmContextSql dbContextSql)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _dbContextSql = dbContextSql;
            _sqlCon = new SqlConnection(_dbContextSql.Database.GetDbConnection().ConnectionString);
        }
        public async Task<TModelo> Obter(Expression<Func<TModelo, bool>> filtro)
        {
            try
            {
                TModelo modelo = await _dbContext.Set<TModelo>().FirstOrDefaultAsync(filtro);
                return modelo;
            }
            catch (Exception e)
            {
                throw;
            }
        }
        public async Task<TModelo> Criar(TModelo modelo)
        {
            try
            {
               var teste= _dbContext.Set<TModelo>().Add(modelo);
               await _dbContext.SaveChangesAsync();
                return modelo;
            }
            catch (Exception e)
            {
                throw;
            }
        }
        public async Task<bool> Editar(TModelo modelo)
        {
            try
            {
                _dbContext.Set<TModelo>().Update(modelo);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<bool> Eliminar(TModelo modelo)
        {
            try
            {
                _dbContext.Set<TModelo>().Remove(modelo);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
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

        public async Task<PaginationResponse<List<TModelo>>> GetObjectPagination(int currentNumber, int pagesize,string qry)
        {
            
            using (var conn = new SqlConnection(_dbContext.Database.GetDbConnection().ConnectionString))
            {

                //var reader = conn.QueryMultiple(query, new { Skip = skip, Take = take });
                conn.Open();
                var reader = conn.QueryMultiple(qry,commandTimeout: 20000);
                int totalCount = reader.Read<int>().FirstOrDefault();

                List<TModelo> mancebos = reader.Read<TModelo>().ToList();
                var result = new PaginationResponse<List<TModelo>>(totalCount, mancebos, currentNumber, pagesize);
                conn.Close();
                return result;
            }
        }

        public async Task<List<TModelo>> GetObjectList(string qry)
        {

            //using (var conn = new SqlConnection(_dbContext.Database.GetDbConnection().ConnectionString))
            //{
            //    conn.Open();
            //    var reader = conn.QueryMultiple(qry, commandTimeout: 20000);

            //    List<TModelo> mancebos = reader.Read<TModelo>().ToList();
            //    var result = new List<TModelo>(mancebos);
            //    conn.Close();
            //    return result;
            //}

            await _sqlCon.OpenAsync();
            var reader = _sqlCon.QueryMultiple(qry, commandTimeout: 20000);
            var modeloList = reader.Read<TModelo>().ToList();
            var result = new List<TModelo>(modeloList);
            await _sqlCon.CloseAsync();
            return result;
        }

        public async Task<TModelo> GetObject(string qry)
        {
            //using (var conn = new SqlConnection(_dbContext.Database.GetDbConnection().ConnectionString))
            //{
            //    conn.Open();
            //    var reader = await conn.QueryFirstOrDefaultAsync<TModelo>(qry, commandTimeout: 20000);
            //    var result = reader;
            //    conn.Close();
            //    return result;
            //}

            await _sqlCon.OpenAsync();
            var reader = await _sqlCon.QueryFirstOrDefaultAsync<TModelo>(qry, commandTimeout: 20000);
            await _sqlCon.CloseAsync();
            return reader;
        }

        public async Task<int> Maxiomo(string tabela, string campo, string condicao)
        {
            string sql;
            try
            {
                if (string.IsNullOrEmpty(condicao))
                {
                    sql = "select ISNULL(max(" + campo + "),0) +1 as " + campo + " from " + tabela;
                }
                else
                {
                    sql = "select ISNULL(max(" + campo + "),0) +1 as " + campo + " from " + tabela + " where " + condicao;
                }

                _sqlCon.Open();
                var sqlComando = new SqlCommand(sql, _sqlCon);
                var result = await GetReturnTable(sqlComando);
                var number = Convert.ToInt32(result.Rows[0][0]);
                _sqlCon.Close();
                return number;
            }
            catch
            {
                throw;
            }
        }

        public async Task<string> InsertOrUpdate(string query)
        {
            try
            {
                _sqlCon.Open();
                _cmd = new SqlCommand(query, _sqlCon);
                var result = _cmd.ExecuteNonQuery();
                _cmd.CommandTimeout = 5000;
                _sqlCon.Close();
                return result.ToString();
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<DataTable> GetDataTable(string v)
        {
            try
            {
                _sqlCon.Open();
                var sqlComando = new SqlCommand(v, _sqlCon);
                sqlComando.CommandTimeout = 5000;
                var result = await GetReturnTable(sqlComando);
                _sqlCon.Close();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Task<DataTable> ConnectExistentUser(SqlConnection conexao, string query)
        {
            try
            {
                conexao.Open();
                var sqlComando = new SqlCommand(query, conexao);
                sqlComando.CommandTimeout = 5000;
                var result = GetReturnTable(sqlComando);
                conexao.Close();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Task<DataTable> GetDataAntigoSistema(string querry, SqlConnection conexao)
        {
            try
            {
                conexao.Open();
                var sqlComando = new SqlCommand(querry, conexao);
                sqlComando.CommandTimeout = 20000;
                var result = GetReturnTable(sqlComando);
                conexao.Close();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        private async Task<DataTable> GetReturnTable(SqlCommand cmd)
        {
            var sqlDataAdapter = new SqlDataAdapter(cmd);
            var dtable = new DataTable();
            sqlDataAdapter.Fill(dtable);
            return dtable;
        }

        public async Task<ApplicationUser> AddUserAsync(AddUser model)
        {
            ApplicationUser user = new ApplicationUser();
            user.Address = model.Cprm;
            user.Email = model.Emailendereco;
            user.FirstName = model.UserName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.Numerotelefone;
            user.UserName = model.UserName;
            user.Userchave = model.Userchave;

            IdentityResult result = await _userManager.CreateAsync(user, model.Password);
            if (result != IdentityResult.Success)
            {
                return null;
            }

            string tipoUtilizador = TipoUtilizador.Normal.ToString();
            ApplicationUser newUser = await GetUserByUsernameAsync(model.Login);
            //await AddUserToRoleAsync(newUser, tipoUtilizador);
            return newUser;
        }

        public async Task AddUserToRoleAsync(ApplicationUser user, string roleName)
        {
            await _userManager.AddToRoleAsync(user, roleName);
        }

        public async Task<ApplicationUser> GetUserByUsernameAsync(string login)
        {
            var user = await _userManager.FindByNameAsync(login);
            return user;
        }

        public async Task<string> GetTokePassAsync(ApplicationUser user)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            return token;
        }
        public async Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string oldPassword, string newPassword)
        {
            return await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);
        }
        public  DatabaseFacade ReturnDataBaseContext()
        {
            var db=  this._dbContext.Database;
            return db;
        }

        public async Task<string> CheckSingleQuote(string stringNome)
        {

            var result = string.Empty;
            if (stringNome.Contains("'"))
            {
                int quoteIndex = stringNome.IndexOf("'");
                if (quoteIndex >= 0)
                {
                    var leftFragment = stringNome.Substring(0, quoteIndex);
                    var rightFragment = stringNome.Substring(quoteIndex + 1);
                    result = leftFragment + "''" + rightFragment;
                }
                return result;
            }
            else
            {
                result = stringNome;
                return stringNome;
            }

        }
    }
}
