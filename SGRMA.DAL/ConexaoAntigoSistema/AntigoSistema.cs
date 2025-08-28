using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SGRMA.DAL.Repository.Interface;
using SGRMA.Model.AntigoSistema;

namespace SGRMA.DAL.ConexaoAntigoSistema
{
    public static class AntigoSistema
    {        
        public static SqlConnection ConnectionString(string login, string password, string bd)
        {
            var myConnection = new SqlConnection();
            var scsb = new SqlConnectionStringBuilder
            {
                DataSource = "192.168.100.85",
                InitialCatalog = bd,
                MultipleActiveResultSets = true,
                UserID = login,
                Password = password,
                TrustServerCertificate = true
            };
            myConnection.ConnectionString = scsb.ConnectionString;
            return myConnection;
        }

        public async static void CriarLogin(string login, string password, string bd, IGenericRepository<Cadastro> geral)
        {
            try
            {
                bd = GetBd(bd);
                #region Alterar senha do Login do Utilizador no Sql Server
                var checkUser = $"use master select name from sys.syslogins where name='{login.Trim()}'";
                var connectionString = ConnectionString(login, password, bd);
                var connectionStringSa = ConnectionString("sa", "123", bd);
                var cckUser = await geral.ConnectExistentUser(connectionString, checkUser);
                if (cckUser.Rows.Count == 1)
                {
                    var cmd1 = $"use master alter login {login.Trim()} with password ='{password}'";
                    var cmd2 = $"use master alter server role [sysadmin] add member {login.Trim()}";
                    var cmd3 = $"use master alter login {login.Trim()} enable";
                    await geral.ConnectExistentUser(connectionStringSa, cmd1);
                    await geral.ConnectExistentUser(connectionStringSa, cmd2);
                    await geral.ConnectExistentUser(connectionStringSa, cmd3);
                }
                else
                {
                    var criarLogin = $"create login {login.Trim()} with password = '{password.Trim()}', check_expiration = off, check_policy = off";
                    var criarUser = $"create user {login.Trim()} for login {password.Trim()}";
                    await geral.ConnectExistentUser(connectionStringSa, criarLogin);
                    await geral.ConnectExistentUser(connectionStringSa, criarUser);

                }

                #endregion
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        

        public static DataRow GetSituacao(DataTable tabela)
        {
            DataTable test = new DataTable();
            DataRow dataRow;
            test.Columns.Add("DataOrdem", typeof(string));
            test.Columns.Add("Data", typeof(DateTime));
            test.Columns.Add("Codigo", typeof(int));
            var dataClass = Convert.ToDateTime(tabela.Rows[0]["Datasituacao_Class"]).Day + "/" +
                            Convert.ToDateTime(tabela.Rows[0]["Datasituacao_Class"]).Month + "/" +
                            Convert.ToDateTime(tabela.Rows[0]["Datasituacao_Class"]).Year;
            var dataDist = Convert.ToDateTime(tabela.Rows[0]["Datasituacao_Dist"]).Day + "/" +
                           Convert.ToDateTime(tabela.Rows[0]["Datasituacao_Dist"]).Month + "/" +
                           Convert.ToDateTime(tabela.Rows[0]["Datasituacao_Dist"]).Year;
            var dataRec = Convert.ToDateTime(tabela.Rows[0]["Datasituacao_Rec"]).Day + "/" +
                          Convert.ToDateTime(tabela.Rows[0]["Datasituacao_Rec"]).Month + "/" +
                          Convert.ToDateTime(tabela.Rows[0]["Datasituacao_Rec"]).Year;
            test.Rows.Add("Datasituacao_Class", dataClass, tabela.Rows[0]["Situacao_Class"]);
            test.Rows.Add("Datasituacao_Dist", dataDist, tabela.Rows[0]["Situacao_Dist"]);
            test.Rows.Add("Datasituacao_Rec", dataRec, tabela.Rows[0]["Situacao_Rec"]);

            var newDataTable = test.AsEnumerable()
                .OrderByDescending(r => r.Field<DateTime>("Data"))
                .CopyToDataTable();
            dataRow = GetSituacaoRemove(newDataTable).Rows[0];
            return dataRow;
        }
        private static DataTable GetSituacaoRemove(DataTable test)
        {
            for (var i = 0; i < test.Rows.Count; i++)
            {
                if (Convert.ToInt32(test.Rows[i]["Codigo"]) != 0) continue;
                test.Rows.RemoveAt(i);
                GetSituacaoRemove(test);
            }
            return test;
        }

        //public async static Task<string> GetSituacaoCodigo(DataRow situacaoRow, string bd, IGenericRepository<Cadastro> geral)
        //{
        //    string qry;
        //    var result = string.Empty;
        //    if (situacaoRow[0].ToString() == "Datasituacao_Class")
        //    {
        //        var codigo = situacaoRow[2].ToString();
        //        if (!string.IsNullOrEmpty(codigo) && Convert.ToInt32(codigo) != 0)
        //        {
        //            qry = $"select Descricao from  SITCLAS where Codigo={codigo}";
        //            var qryDataTable = await geral.ConnectExistentUser(ConnectionString(Pbl.Login, Pbl.Senha, bd), qry);
        //            var dtResult = qryDataTable.Rows[0]["Descricao"].ToString();
        //            result = dtResult;
        //        }
        //        else
        //        {
        //            result = "";
        //        }
        //    }

        //    if (situacaoRow[0].ToString() == "Datasituacao_Dist")
        //    {
        //        var codigo = situacaoRow[2].ToString();
        //        if (!string.IsNullOrEmpty(codigo) && Convert.ToInt32(codigo) != 0)
        //        {
        //            qry = $"select Descricao from  SITDISTR where Codigo={codigo}";
        //            var qryDataTable = await geral.ConnectExistentUser(ConnectionString(Pbl.Login, Pbl.Senha, bd), qry);
        //            var resultDataTable = qryDataTable.Rows[0]["Descricao"].ToString();
        //            result = resultDataTable;
        //        }
        //        else
        //        {
        //            result = "";
        //        }
        //    }

        //    if (situacaoRow[0].ToString() == "Datasituacao_Rec")
        //    {
        //        var codigo = situacaoRow[2].ToString();
        //        if (!string.IsNullOrEmpty(codigo) && Convert.ToInt32(codigo) != 0)
        //        {
        //            qry = $"select Descricao from  SITREC where Codigo={codigo}";
        //            var qryDataTable = await geral.ConnectExistentUser(ConnectionString(Pbl.Login, Pbl.Senha, bd), qry);
        //            var resultDataTable = qryDataTable.Rows[0]["Descricao"].ToString();
        //            result = resultDataTable;
        //        }
        //        else
        //        {
        //            result = "";
        //        }
        //    }

        //    return result;
        //}
        private static string GetBd(string bd)
        {
            var provincia = string.Empty;
            if (bd == "Cabo Delgado")
            {
                provincia = "CaboDelgado";
            }
            else if (bd == "Niassa")
            {
                provincia = "Niassa";
            }
            else if (bd == "Nampula")
            {
                provincia = "Nampula";
            }
            else if (bd == "Zambezia")
            {
                provincia = "Zambezia";
            }
            else if (bd == "Tete")
            {
                provincia = "Tete";
            }
            else if (bd == "Manica")
            {
                provincia = "Manica";
            }
            else if (bd == "Sofala")
            {
                provincia = "Sofala";
            }
            else if (bd == "Inhambane")
            {
                provincia = "Inhambane";
            }
            else if (bd == "Gaza")
            {
                provincia = "Gaza";
            }
            else if (bd == "Provincia de Maputo")
            {
                provincia = "MaputoProvincia";
            }
            else if (bd == "Cidade de Maputo")
            {
                provincia = "MaputoCidade";
            }

            return provincia;
        }
        
    }
}
