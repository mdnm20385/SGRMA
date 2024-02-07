using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;

namespace SGRMA.BLL.GetObject
{
    public static class GetObjectInstance
    {
        public static object GetInstance(string className)
        {
            Type objectType = null;
            dynamic instance = null;

            Assembly assembly = Assembly.GetExecutingAssembly();
            foreach (var type in assembly.GetTypes())
            {
                if (type.Namespace != null)
                {
                    if (type.Namespace.Contains("SGRMF.API.Data.Entities"))
                    {
                        if (type.Name.Trim() == className.Trim())
                        {
                            objectType = type;
                        }
                    }
                }

            }


            if (objectType != null)
            {
                instance = Activator.CreateInstance(objectType);
            }

            return instance;
        }


        public static List<T> ConvertDataTable<T>(DataTable dt, T obj) where T : class, new()
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row, obj);
                data.Add(item);
            }
            return data;
        }
        private static T GetItem<T>(DataRow dr, T objecto)
        {
            Type temp = objecto.GetType();
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    var columnName = FirstLetterToUpper(column.ColumnName);
                    if (pro.Name == columnName)
                    {
                        var valor = dr[column.ColumnName];
                        if (dr[column.ColumnName] != DBNull.Value)
                        {
                            pro.SetValue(obj, dr[column.ColumnName], null);
                        }
                        else
                        {
                            string ins = pro.PropertyType.Name;
                            switch (ins)
                            {
                                case "Int32":
                                    pro.SetValue(obj, 0, null);
                                    break;
                                case "Decimal":
                                    pro.SetValue(obj, null);
                                    break;

                            }
                        }

                    }
                    else
                    {
                        continue;
                    }

                }
            }
            return obj;
        }

        public static T ConvertedObjToEntity<T>(object data, T entity) where T : class, new()
        {

            var dataValue = JsonConvert.DeserializeObject<T>(data.ToString());

            var t = dataValue.GetType();
            var propertiesList = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var p in propertiesList)
            {

                #region String data
                if (p.PropertyType == typeof(string))
                {
                    var valor = p.GetValue(dataValue, null);
                    if (valor == null)
                    {
                        if (p.PropertyType == typeof(string))
                        {
                            p.SetValue(dataValue, "".Trim());
                        }
                    }
                    else
                    {
                        if (p.PropertyType == typeof(string))
                        {
                            p.SetValue(dataValue, valor);
                        }
                    }
                }
                #endregion

                #region DateTime data
                if (p.PropertyType == typeof(DateTime))
                {
                    var valor = p.GetValue(dataValue, null);
                    var dateValue = Convert.ToDateTime(valor).ToString("dd/MM/yyyy");
                    var dataValor = DateTime.ParseExact(dateValue, "dd/MM/yyyy", new CultureInfo("en-US"));
                    p.SetValue(dataValue, dataValor);
                }
                #endregion

                #region Decimal data
                if (p.PropertyType == typeof(Decimal))
                {
                    var valor = p.GetValue(dataValue, null);
                    if (valor == null)
                    {
                        if (p.PropertyType == typeof(Decimal))
                        {
                            p.SetValue(dataValue, Convert.ToDecimal("0.0"));
                        }
                    }
                    else
                    {
                        if (p.PropertyType == typeof(Decimal))
                        {
                            p.SetValue(dataValue, valor);
                        }
                    }
                }
                #endregion
                #region Decimal data
                if (p.PropertyType == typeof(int))
                {
                    var valor = p.GetValue(dataValue, null);
                    if (valor == null)
                    {
                        if (p.PropertyType == typeof(int))
                        {
                            p.SetValue(dataValue, Convert.ToInt32("0"));
                        }
                    }
                    else
                    {
                        if (p.PropertyType == typeof(int))
                        {
                            p.SetValue(dataValue, valor);
                        }
                    }
                }
                #endregion
                #region Decimal data
                if (p.PropertyType == typeof(long))
                {
                    var valor = p.GetValue(dataValue, null);
                    if (valor == null)
                    {
                        if (p.PropertyType == typeof(long))
                        {
                            p.SetValue(dataValue, Convert.ToInt64(0));
                        }
                    }
                    else
                    {
                        if (p.PropertyType == typeof(long))
                        {
                            p.SetValue(dataValue, valor);
                        }
                    }
                }
                #endregion
                #region Bool data
                if (p.PropertyType == typeof(bool))
                {
                    var valor = p.GetValue(dataValue, null);
                    if (valor == null)
                    {
                        if (p.PropertyType == typeof(bool))
                        {
                            p.SetValue(dataValue, false);
                        }
                    }
                    else
                    {
                        if (p.PropertyType == typeof(bool))
                        {
                            p.SetValue(dataValue, valor);
                        }
                    }
                }
                #endregion

                var properties = p.PropertyType;

            }
            return dataValue;
        }

        public static string[] GetColumnsByDataTable(DataTable dt)
        {
            string[] strColumns = null;

            if (dt.Columns.Count > 0)
            {
                int columnNum = 0;
                columnNum = dt.Columns.Count;
                strColumns = new string[columnNum];
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    strColumns[i] = dt.Columns[i].ColumnName;
                }
            }

            return strColumns;
        }

        public static T GetObjectEntityFromDt<T>(DataRow dr, T ent)
        {
            Type temp = ent.GetType();
            T obj = Activator.CreateInstance<T>();
            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    var columnName = FirstLetterToUpper(column.ColumnName);
                    if (pro.Name == columnName)
                    {
                        if (pro.Name == "Doc")
                        {

                        }

                        if (pro.PropertyType == typeof(string))
                        {
                            if (dr[column.ColumnName] != null)
                            {
                                pro.SetValue(obj, dr[column.ColumnName].ToString().Trim(), null);
                            }
                            else
                            {
                                pro.SetValue(obj, "".Trim(), null);
                            }

                        }
                        if (pro.PropertyType == typeof(Decimal))
                        {
                            if (dr[column.ColumnName] != null)
                            {
                                pro.SetValue(obj, Convert.ToDecimal(dr[column.ColumnName]), null);
                            }
                            else
                            {
                                pro.SetValue(obj, Convert.ToDecimal(0), null);
                            }
                        }
                        if (pro.PropertyType == typeof(Double))
                        {
                            if (dr[column.ColumnName] != null)
                            {
                                pro.SetValue(obj, Convert.ToDecimal(dr[column.ColumnName]), null);
                            }
                            else
                            {
                                pro.SetValue(obj, Convert.ToDecimal(0), null);
                            }
                        }

                        if (pro.PropertyType == typeof(DateTime))
                        {
                            var dateValue = Convert.ToDateTime(dr[column.ColumnName]).ToString("dd/MM/yyyy");
                            var dataValor = DateTime.ParseExact(dateValue, "dd/MM/yyyy", new CultureInfo("en-US"));
                            pro.SetValue(obj, dataValor, null);
                        }

                        if (pro.PropertyType == typeof(int))
                        {
                            if (dr[column.ColumnName] != null)
                            {
                                pro.SetValue(obj, Convert.ToInt32(dr[column.ColumnName]), null);
                            }
                            else
                            {
                                pro.SetValue(obj, Convert.ToInt32(0), null);
                            }
                        }

                        if (pro.PropertyType == typeof(bool))
                        {

                            if (dr[column.ColumnName] != null)
                            {
                                pro.SetValue(obj, Convert.ToBoolean(dr[column.ColumnName]), null);
                            }
                            else
                            {
                                pro.SetValue(obj, false, null);
                            }
                        }
                        if (pro.PropertyType == typeof(byte[]))
                        {

                            if (dr[column.ColumnName] != null)
                            {
                                byte[] imgByte = new byte[32];
                                pro.SetValue(obj, imgByte, null);
                            }
                            else
                            {
                                byte[] imgByte = new byte[32];
                                pro.SetValue(obj, imgByte, null);
                            }
                        }

                    }
                    else
                    {
                        continue;
                    }
                }
            }
            return obj;
        }

        public static string FirstLetterToUpper(string s)
        {
            var resultado = string.Empty;
            if (s == "NIM")
            {
                string res = s.ToLower();
                resultado = char.ToUpper(res[0]) + res.Substring(1);
                return resultado;
            }
            else
            {
                resultado = char.ToUpper(s[0]) + s.Substring(1);
            }

            return resultado;
        }

        public static string GetPrimaryKeyValue<T>(string pk, T entity) where T : class
        {
            var temp = typeof(T);
            var result = string.Empty;
            foreach (PropertyInfo pro in temp.GetProperties())
            {
                if (pro.Name == pk)
                {
                    //var test = entity.GetType().GetProperty(pro.Name).GetValue(entity, null);
                    result = pro.GetValue(entity, null).ToString();
                }

            }

            return result;
        }
        public static List<string> GetNavKeyNames<T>() where T : class
        {
            Type entityType = typeof(T);

            List<string> properties = new List<string>();
            PropertyInfo[] props = typeof(T).GetProperties();
            foreach (PropertyInfo prop in props)
            {
                properties.Add(prop.Name);
            }
            return properties;
        }

        public static int InsertOrUpdate(string qry, string con)
        {
            var _sqlCon = new SqlConnection(con);
            _sqlCon.Open();
            var sqlComando = new SqlCommand(qry, _sqlCon);
            int valor = sqlComando.ExecuteNonQuery();
            sqlComando.CommandTimeout = 5000;
            _sqlCon.Close();
            return valor;
        }


        public static DataTable GetDataTable(string qry, string con)
        {
            var _sqlCon = new SqlConnection(con);
            _sqlCon.Open();
            var sqlComando = new SqlCommand(qry, _sqlCon);
            sqlComando.CommandTimeout = 5000;
            var result = GetReturnTable(sqlComando);
            _sqlCon.Close();
            return result;
        }

        private static DataTable GetReturnTable(SqlCommand cmd)
        {
            var sqlDataAdapter = new SqlDataAdapter(cmd);
            var dtable = new DataTable();
            sqlDataAdapter.Fill(dtable);
            return dtable;
        }

        public static int Delete(string qry, string con)
        {
            var _sqlCon = new SqlConnection(con);
            _sqlCon.Open();
            var sqlComando = new SqlCommand(qry, _sqlCon);
            int valor = sqlComando.ExecuteNonQuery();
            sqlComando.CommandTimeout = 5000;
            _sqlCon.Close();
            return valor;
        }

        public static T TrimEntity<T>(T entity) where T : class, new()
        {
            var t = entity.GetType();
            var propertiesList = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var p in propertiesList)
            {
                #region String data
                if (p.PropertyType == typeof(string))
                {
                    var valor = p.GetValue(entity, null);
                    if (valor == null)
                    {
                        if (p.PropertyType == typeof(string))
                        {
                            p.SetValue(entity, "".Trim());
                        }
                    }
                    else
                    {
                        if (p.PropertyType == typeof(string))
                        {
                            p.SetValue(entity, valor);
                        }
                    }
                }
                #endregion
                #region Bool data
                if (p.PropertyType == typeof(bool))
                {
                    var valor = p.GetValue(entity, null);
                    if (valor == null)
                    {
                        if (p.PropertyType == typeof(bool))
                        {
                            p.SetValue(entity, false);
                        }
                    }
                    else
                    {
                        if (p.PropertyType == typeof(bool))
                        {
                            p.SetValue(entity, valor);
                        }
                    }
                }
                #endregion
            }
            return entity;
        }
    }
}
