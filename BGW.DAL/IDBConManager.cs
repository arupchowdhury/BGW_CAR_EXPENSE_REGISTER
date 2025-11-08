using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.DAL
{    
    interface IDBConManager
    {
        /**
         * Connection transaction block
         */
        void OpenConnection();
        void CloseConnection();
        void BeginTransection();
        void BeginTransectionReadUncommited();
        void CommitTransection();
        void TransactionRollback();

        /**
         * ----Execute non Query 
         */
        // Execute Format query
        void ExecuteNonquery(string sql);
        // Excute query with SP and dictionary parameter
        void ExecuteNonquery(string spname, Dictionary<String, object> dic);

        /**
         * Datareader 
         */
        // Data reader execution with format query or procedure
        IDataReader ExecuteReader(string sql, IDataReader reader);
        /**
         * Dataset operation
         */
        // Retrive data and set it on dataset
        object DataAdapterExe(string sql, ref DataSet ds);
        /**
         * Return scalaer object
         */
        // Execute procedure with output parameter
        object ExecuteScaler(object output, string spname, object prm);
        // Execute procedure with return parameter
        object EexecuteSclar_Return(object prmname, object prmval, string spname);
        object EexecuteSclar_Return(string sql);

        /*================================================================*/
        /**
         * Insert and update table through class objetct
         */

        // Data insertion
        void Insert<T>(T obj) where T : new();
        // Data Modification
        void Update<T>(T obj, string expression) where T : new();
        // Delete Record
        void Delete<T>(T obj, string expression) where T : new();


    }
}
