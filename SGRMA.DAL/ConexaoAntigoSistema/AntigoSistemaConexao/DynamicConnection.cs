using Microsoft.Data.SqlClient;

namespace SGRMA.DAL.ConexaoAntigoSistema.AntigoSistemaConexao
{
    public class DynamicConnection
    {

        public string GetConnection(string servidor, string usuario, string senha, string nomeBase)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = servidor,
                UserID = usuario,
                Password = senha,
                InitialCatalog = nomeBase,
                IntegratedSecurity = false,
                TrustServerCertificate = true
            };
            var connectionString = builder.ConnectionString;
            return connectionString;
        }

    }
}
