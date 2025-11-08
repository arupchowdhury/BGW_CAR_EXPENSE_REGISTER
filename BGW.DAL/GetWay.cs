using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BGW.DAL
{
    public class GetWay : IGetWay, IHtmlTable, IDisposable
    {
        #region Object declaration
        private readonly IDBConManager dBCon;
        #endregion
        #region Constructor
        public GetWay()
        {
            this.dBCon = new DBConManager();
        }
        #endregion
        /**==================================== Connection===========================================*/
        public void OpenCon()
        {
            try
            {
                dBCon.OpenConnection();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void CloseCon()
        {
            try
            {
                dBCon.CloseConnection();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        /**================================ Transaction===============================================*/
        public void BeginTran()
        {
            try
            {
                dBCon.BeginTransection();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void BeginTranReadUncommited()
        {
            try
            {
                dBCon.BeginTransectionReadUncommited();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void RollBack()
        {
            try
            {
                dBCon.TransactionRollback();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void CommitTran()
        {
            try
            {
                dBCon.CommitTransection();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /**================================== Retrive collection=============================================*/
        public List<T> CollectionObjClassMapp<T>(T classobject, string sqlquery) where T : new()
        {
            try
            {
                IDataReader reader = null;
                reader = dBCon.ExecuteReader(sqlquery, reader);
                List<T> objlist = reader.MapToList(classobject);
                reader.Close();
                return objlist;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<T> CollectionObjCustomMapp<T>(T classobject, string classmethod, string sqlquery) where T : new()
        {
            try
            {
                IDataReader reader = null;
                reader = dBCon.ExecuteReader(sqlquery, reader);
                var Parameters = new object[] { reader };
                List<object> list = new List<object>();
                while (reader.Read())
                {
                    object obj = new object();
                    MethodInfo methodInfo = classobject.GetType().GetMethod(classmethod);
                    obj = methodInfo.Invoke(classobject, Parameters);
                    list.Add(obj);
                }
                reader.Close();
                return list.Cast<T>().ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public List<T> CollectionObject<T>(T classobject) where T : new()
        {
            try
            {
                MethodInfo methodInfo = classobject.GetType().GetMethod("TableName");
                var Parameters = new object[] { };
                object method = methodInfo.Invoke(classobject, Parameters);

                string query = String.Format("SELECT * FROM {0}", method.ToString());
                IDataReader reader = null;
                reader = dBCon.ExecuteReader(query, reader);
                List<T> objList = reader.MapToList(classobject);
                reader.Close();
                return objList;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public object GetJsonArray(string sqlquery)
        {
            try
            {
                IDataReader reader = null;
                reader = dBCon.ExecuteReader(sqlquery, reader);
                List<Dictionary<string, object>> objlist = reader.Serialize();
                object jsonArry = SerializeToJson(objlist);
                reader.Close();
                return jsonArry;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /**===================================Retrive single object============================================*/
        public T SingleObject<T>(T classobject, string condition) where T : new()
        {
            try
            {
                MethodInfo methodInfo = classobject.GetType().GetMethod("TableName");
                var Parameters = new object[] { };
                object method = methodInfo.Invoke(classobject, Parameters);

                string query = String.Format("SELECT * FROM {0} WHERE {1}", method.ToString(), condition);
                IDataReader reader = null;
                reader = dBCon.ExecuteReader(query, reader);
                T obj = reader.MapToSingle(classobject);
                reader.Close();
                return obj;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public T SingleObjectClassMapp<T>(T classobject, string sqlquery) where T : new()
        {
            try
            {
                IDataReader reader = null;
                reader = dBCon.ExecuteReader(sqlquery, reader);
                T sobj = reader.MapToSingle(classobject);
                reader.Close();
                return sobj;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public T SingleObjectCustomMapp<T>(T classobject, string classmethod, string sqlquery) where T : new()
        {
            try
            {
                IDataReader reader = null;
                reader = dBCon.ExecuteReader(sqlquery, reader);
                var Parameters = new object[] { reader };
                object obj = null;
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        MethodInfo methodInfo = classobject.GetType().GetMethod(classmethod);
                        obj = methodInfo.Invoke(classobject, Parameters);
                    }
                }
                reader.Close();
                return (T)obj;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /**================================Utility section ===============================================*/
        public object GetDataset(string sql, ref DataSet ds)
        {
            try
            {
                return dBCon.DataAdapterExe(sql, ref ds);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public object PopulateComboBox(string sql, object value, object text, object initialtext)
        {
            try
            {
                IDataReader reader = null;
                reader = dBCon.ExecuteReader(sql, reader);

                var selectListItem = new List<SelectListItem> { new SelectListItem { Value = "", Text = initialtext.ToString() } };
                while (reader.Read())
                {
                    selectListItem.Add(new SelectListItem()
                    {
                        Value = reader["" + value + ""].ToString(),
                        Text = reader["" + text + ""].ToString(),

                    });
                }
                reader.Close();
                return selectListItem;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public object PrimaryKey(object TableName)
        {
            try
            {
                var _scalerval = dBCon.ExecuteScaler("SystemID", "[Securities].[spGenerateSystemID]", TableName);
                return _scalerval;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public object KeyForReport(string TableName)
        {
            //_con.BeginTransection();

            var _scalerval = dBCon.ExecuteScaler("Key", "spGenerateKeyForReport", TableName);
            return _scalerval;
        }

        /**=====================================Save and update list object and custom user query==========================================*/
        public void SaveCollectionSP(params object[] prm)
        {
            try
            {
                foreach (var p in prm)
                {
                    var objlist = ((IEnumerable)p).Cast<object>().ToList();
                    DicQueryString(objlist);
                }
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        public void SaveUserCommand(string sql)
        {
            try
            {
                dBCon.ExecuteNonquery(sql);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /**===================================Save, update and delete model object without procedure============================================*/
        public void SaveObject<T>(T classobject) where T : new()
        {
            try
            {
                dBCon.Insert(classobject);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void UpdateObject<T>(T classobject, string condition) where T : new()
        {
            try
            {
                dBCon.Update(classobject, condition);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void DeleteObject<T>(T classobject, string condition) where T : new()
        {
            try
            {
                dBCon.Delete(classobject, condition);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /**
         * Independent method        
         */
        /**==============================Private methods=================================================*/
        private void DicQueryString<T>(List<T> obj)
        {

            try
            {
                Type testType = typeof(BaseClass);
                testType.GetType();
                foreach (var i in obj)
                {
                    object prma = ParmDic(i);
                    var saname = testType.GetField("SpName").GetValue(i);
                    Dictionary<String, object> prmarry = ((object[])prma)[0] as Dictionary<String, object>;
                    dBCon.ExecuteNonquery(saname.ToString(), prmarry);

                }
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        private object ParmDic(object obj)
        {
            try
            {
                Type testType = typeof(BaseClass);
                MethodInfo methodInfo = testType.GetMethod("SetParm");
                object[] Parameters = new object[] { };
                var prmarray = methodInfo.Invoke(obj, Parameters);
                return prmarray;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        /**=====================Private Method 'Json conversion' ===========================*/
        object SerializeToJson(List<Dictionary<string, object>> dicCollection)
        {
            try
            {
                int index = 0;
                object[] jsonArry = new object[dicCollection.Count];
                foreach (Dictionary<string, object> dic in dicCollection)
                {
                    object jsonObj = MyDictionaryToJson(dic);
                    jsonArry[index] = jsonObj;
                    index++;
                }
                return jsonArry;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        object MyDictionaryToJson(Dictionary<string, object> dict)
        {
            //var entries = dict.Select(d =>
            //    string.Format("\"{0}\": [{1}]", d.Key, string.Join(",", d.Value)));
            //return "{" + string.Join(",", entries) + "}";

            var entries = dict.Select(d =>
                    string.Format("{0}: {1}", Convert.ToString('"' + d.Key.ToString() + '"'), string.Join(",", '"' + d.Value.ToString() + '"')));


            return '{' + string.Join(",", entries) + '}';
        }


        /// <summary>
        /// Dictionary object
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public Dictionary<string, object> DicObject(string sql)
        {
            try
            {
                IDataReader reader = null;
                reader = dBCon.ExecuteReader(sql, reader);
                List<Dictionary<string, object>> objlist = reader.Serialize();
                reader.Close();
                return objlist[0];
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        /// <summary>
        /// Return html table
        /// </summary>
        /// <param name="sqlQuery"></param>
        /// <returns></returns>
        public string HtmlTableUI(string sqlQuery)
        {
            try
            {
                DataSet ds = new DataSet();
                dBCon.DataAdapterExe(sqlQuery, ref ds);
                string res = ds.ModalFinderTbl();
                return res;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        /// <summary>
        /// Function that return scaler value
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public object ScalerValue(string sql)
        {
            try
            {
                return dBCon.EexecuteSclar_Return(sql);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }



        //private GetWay managedResource = new GetWay();
        bool isDisposed = false;
        public void Dispose()
        {
            //this.Disposes(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Disposes(bool disposing)
        {
            if (isDisposed) return;

            if (disposing)
            {                
                this.Dispose();
            }

           

            isDisposed = true;
        }
        ~GetWay()
        {
            // Finalizer calls Dispose(false)
            Disposes(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        /// <param name="objParam"></param>
        /// <returns></returns>
        public IDataReader ExecuteReader(String sqlString, IDbDataParameter[] objParam)
        {
            try
            {
                string query = "";
                string sqlquery = "";
                if (objParam != null)
                {
                    for (int i = 0; i < objParam.Count(); i++)
                    {
                        query += "@" + objParam[i].ParameterName + "='" + objParam[i].Value + "',";
                    }
                    query = query.TrimEnd(',');
                    sqlquery = sqlString + " " + query;
                }
                else
                {
                    sqlquery = sqlString;
                }
                IDataReader reader = null;
                reader = dBCon.ExecuteReader(sqlquery, reader);
                return reader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        
        
    }
}
