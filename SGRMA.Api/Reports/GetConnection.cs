using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace SGRMA.Api.Reports
{
    public static class GetConnection
    {
        public static IConfiguration Config;
        public static void Initialize(IConfiguration configuration)
        {
            Config = configuration;
        }
        public static string GetConnectionString()
        { var connection = Config.GetConnectionString("DbConn");
            return connection;
        }

        public static DataTable GetReturnTable(SqlCommand cmd)
        {
            var sqlDataAdapter = new SqlDataAdapter(cmd);
            var dtable = new DataTable();
            sqlDataAdapter.Fill(dtable);
            return dtable;
        }
    }
}
