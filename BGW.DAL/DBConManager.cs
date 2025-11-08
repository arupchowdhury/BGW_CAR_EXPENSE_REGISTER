using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BGW.DAL
{
    class DBConManager : IDBConManager
    {
        ConProperties _conProperties = new ConProperties();
        DbProviderFactory dbFactory;

        public DBConManager()
        {
            dbFactory = DbProviderFactories.GetFactory(_conProperties.ProviderName());
            _conProperties.Dbconnection = dbFactory.CreateConnection();
            _conProperties.Dbconnection.ConnectionString = _conProperties.GetConString();
        }
        /**
         * Connection
         */
        public void OpenConnection()
        {
            try
            {
                if (_conProperties.Dbconnection.State == ConnectionState.Closed)
                    _conProperties.Dbconnection.Open();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void CloseConnection()
        {
            try
            {
                if (_conProperties.Dbconnection.State == ConnectionState.Open)
                    _conProperties.Dbconnection.Close();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        /**
         * Transaction
         */
        public void BeginTransection()
        {
            try
            {
                if (_conProperties.Dbconnection.State == ConnectionState.Closed)
                {
                    OpenConnection();
                    _conProperties.Transaction = _conProperties.Dbconnection.BeginTransaction(IsolationLevel.ReadCommitted);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void BeginTransectionReadUncommited()
        {
            try
            {
                if (_conProperties.Dbconnection.State == ConnectionState.Closed)
                {
                    OpenConnection();
                    _conProperties.Transaction = _conProperties.Dbconnection.BeginTransaction(IsolationLevel.ReadUncommitted);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void CommitTransection()
        {
            try
            {
                if (_conProperties.Dbconnection.State == ConnectionState.Open)
                {
                    _conProperties.Transaction.Commit();
                    CloseConnection();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void TransactionRollback()
        {
            try
            {
                if (_conProperties.Dbconnection.State == ConnectionState.Open)
                {
                    _conProperties.Transaction.Rollback();
                    CloseConnection();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        /**
         * Data preview
         */

        public void ExecuteNonquery(string sql)
        {
            IDbCommand command = _conProperties.Dbconnection.CreateCommand();
            command.Connection = _conProperties.Dbconnection;
            command.Transaction = _conProperties.Transaction;
            try
            {
                command.CommandText = sql;
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void ExecuteNonquery(string spname, Dictionary<string, object> dic)
        {
            try
            {
                IDbCommand command = _conProperties.Dbconnection.CreateCommand();
                command.Connection = _conProperties.Dbconnection;
                command.Transaction = _conProperties.Transaction;
                command.CommandText = spname;
                command.CommandType = CommandType.StoredProcedure;

                string[] keys = new string[dic.Keys.Count];
                dic.Keys.CopyTo(keys, 0);

                for (int i = 0; i < keys.Count(); i++)
                {
                    IDbDataParameter parameter = command.CreateParameter();
                    parameter.ParameterName = "@" + keys[i];
                    parameter.Value = dic[keys[i]] ?? DBNull.Value;
                    command.Parameters.Add(parameter);

                }
                command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void Insert<T>(T obj) where T : new()
        {
            try
            {
                MethodInfo methodInfo = obj.GetType().GetMethod("TableName");
                var Parameters = new object[] { };
                object method = methodInfo.Invoke(obj, Parameters);

                Type type = obj.GetType();
                PropertyInfo[] propertyInfos = type.GetProperties();

                string col = "";
                string val = "";

                col += "(";
                val += "(";

                foreach (PropertyInfo property in propertyInfos)
                {
                    col += property.Name + ",";
                    val += "@" + property.Name + ",";
                }
                col = col.TrimEnd(',');
                val = val.TrimEnd(',');
                col += ")";
                val += ")";

                string query = "INSERT INTO " + method.ToString() + " " + col + " " + " VALUES " + val;

                IDbCommand dbCommand = _conProperties.Dbconnection.CreateCommand();
                dbCommand.Connection = _conProperties.Dbconnection;
                dbCommand.Transaction = _conProperties.Transaction;

                foreach (PropertyInfo property in propertyInfos)
                {
                    IDbDataParameter parameter = dbCommand.CreateParameter();
                    parameter.ParameterName = "@" + property.Name;
                    if (property.GetValue(obj) == null)
                    {
                        parameter.Value = DBNull.Value;
                    }
                    else
                    {
                        if (property.GetValue(obj).GetType() == typeof(DateTime))
                        {
                            if (Convert.ToDateTime(property.GetValue(obj)).ToString() == "01/01/0001 00:00:00" || property.GetValue(obj) == null)
                            {
                                parameter.Value = DBNull.Value;
                            }
                            else
                            {
                                parameter.Value = (property.GetValue(obj) == null) ? DBNull.Value : Convert.ToDateTime(property.GetValue(obj)).DBFormatDate();
                            }

                        }

                        else
                            parameter.Value = (property.GetValue(obj) == null) ? DBNull.Value : property.GetValue(obj);
                    }

                    dbCommand.Parameters.Add(parameter);
                }
                dbCommand.CommandText = query;
                dbCommand.CommandType = CommandType.Text;
                dbCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void Update<T>(T obj, string expression) where T : new()
        {
            try
            {
                MethodInfo methodInfo = obj.GetType().GetMethod("TableName");
                var Parameters = new object[] { };
                object method = methodInfo.Invoke(obj, Parameters);

                Type type = obj.GetType();
                PropertyInfo[] propertyInfos = type.GetProperties();

                string set = "";

                IDbCommand dbCommand = _conProperties.Dbconnection.CreateCommand();
                dbCommand.Connection = _conProperties.Dbconnection;
                dbCommand.Transaction = _conProperties.Transaction;

                foreach (PropertyInfo property in propertyInfos)
                {
                    IDbDataParameter parameter = dbCommand.CreateParameter();

                    if (property.GetValue(obj) == null)
                    {
                        parameter.Value = (property.GetValue(obj) == null) ? DBNull.Value : property.GetValue(obj);

                    }
                    else
                    {
                        if (property.GetValue(obj).GetType() == typeof(DateTime))
                        {
                            if (Convert.ToDateTime(property.GetValue(obj)).ToString() == "01/01/0001 00:00:00" || property.GetValue(obj) == null)
                                continue;
                            else
                            {
                                parameter.ParameterName = "@" + property.Name;
                                set += property.Name + "=" + "@" + property.Name + ",";
                                parameter.Value = (property.GetValue(obj) == null) ? DBNull.Value : Convert.ToDateTime(property.GetValue(obj)).DBFormatDate();
                            }

                        }

                        else
                        {
                            parameter.ParameterName = "@" + property.Name;
                            set += property.Name + "=" + "@" + property.Name + ",";
                            parameter.Value = (property.GetValue(obj).ToString() == "") ? DBNull.Value : property.GetValue(obj);
                        }

                    }

                    dbCommand.Parameters.Add(parameter);
                }

                set = set.TrimEnd(',');

                string query = "UPDATE " + method.ToString() + "" +
                                " SET " + set +
                                " WHERE " + expression;

                dbCommand.CommandText = query;
                dbCommand.CommandType = CommandType.Text;
                dbCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void Delete<T>(T obj,string expression) where T : new()
        {
            try
            {
                MethodInfo methodInfo = obj.GetType().GetMethod("TableName");
                var Parameters = new object[] { };
                object method = methodInfo.Invoke(obj, Parameters);

                IDbCommand dbCommand = _conProperties.Dbconnection.CreateCommand();
                dbCommand.Connection = _conProperties.Dbconnection;
                dbCommand.Transaction = _conProperties.Transaction;

                string query = "DELETE FROM " + method.ToString() + "" +                              
                                " WHERE " + expression;
                dbCommand.CommandText = query;
                dbCommand.CommandType = CommandType.Text;
                dbCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public IDataReader ExecuteReader(string sql, IDataReader reader)
        {
            try
            {
                IDbCommand command = _conProperties.Dbconnection.CreateCommand();
                command.CommandText = sql;
                command.Transaction = _conProperties.Transaction;
                reader = command.ExecuteReader();
                return reader;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public object DataAdapterExe(string sql, ref DataSet ds)
        {
            try
            {
                if (_conProperties.ConnectionName() == "SQL")
                {
                    _conProperties.Dataadapter = new SqlDataAdapter(sql, _conProperties.GetConString());
                }

                if (_conProperties.ConnectionName() == "ORACAL")
                {
                    _conProperties.Dataadapter = new OdbcDataAdapter(sql, _conProperties.GetConString());
                }
                _conProperties.Dataadapter.Fill(ds);

                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public object ExecuteScaler(object output, string spname, object prm)
        {
            try
            {
                IDbCommand idbcommand = _conProperties.Dbconnection.CreateCommand();

                idbcommand.CommandType = CommandType.StoredProcedure;
                idbcommand.CommandText = spname;
                idbcommand.Transaction = _conProperties.Transaction;

                var parameter = Returnparm(idbcommand, "@TableName", prm);
                var parameterout = Returnparmout(idbcommand, output, "", DbType.String, 50);

                idbcommand.Parameters.Add(parameter);
                idbcommand.Parameters.Add(parameterout);

                _conProperties.Reader = idbcommand.ExecuteReader();

                object outputValue = parameterout.Value;
                _conProperties.Reader.Close();
                return outputValue;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public object EexecuteSclar_Return(object prmname, object prmval, string spname)
        {
            try
            {
                IDbCommand idbcommand = _conProperties.Dbconnection.CreateCommand();
                idbcommand.CommandText = spname;
                idbcommand.CommandType = System.Data.CommandType.StoredProcedure;
                idbcommand.Transaction = _conProperties.Transaction;

                IDbDataParameter objectprm = idbcommand.CreateParameter();

                objectprm.ParameterName = "@" + prmname;
                objectprm.Value = prmval;

                IDbDataParameter returnprm = idbcommand.CreateParameter();
                returnprm.Direction = ParameterDirection.ReturnValue;

                idbcommand.Parameters.Add(objectprm);
                idbcommand.Parameters.Add(returnprm);

                idbcommand.ExecuteNonQuery();

                return returnprm.Value;


            }
            catch (Exception)
            {

                throw;
            }
        }

        /**
         * Out parameter
         */
        // Return scaler
        System.Data.IDataParameter Returnparm(IDbCommand idbcommand, string prmname, object parmval)
        {
            try
            {
                var parameter = idbcommand.CreateParameter();
                parameter.ParameterName = prmname;
                parameter.Value = parmval;
                return parameter;
            }
            catch (Exception)
            {

                throw;
            }
        }
        // Return out put parameter
        System.Data.IDataParameter Returnparmout(IDbCommand idbcommand, object prmname, object parmval, DbType dbtype, Int32 size)
        {
            try
            {
                var parameter = idbcommand.CreateParameter();
                parameter.ParameterName = "@" + prmname + "";
                parameter.DbType = dbtype;
                parameter.Direction = ParameterDirection.Output;
                parameter.Size = 50;
                return parameter;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public object EexecuteSclar_Return(string sql)
        {
            try
            {
                IDbCommand command = _conProperties.Dbconnection.CreateCommand();
                command.CommandText = sql;
                command.Transaction = _conProperties.Transaction;
                object scaler = command.ExecuteScalar();

                return scaler;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        
    }
}
