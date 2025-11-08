using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.DAL
{
    interface IGetWay
    {
        void OpenCon();
        void CloseCon();
        /**==================================================*/
        void BeginTran();
        void BeginTranReadUncommited();
        void CommitTran();
        void RollBack();

        /**==================================================*/
        void SaveCollectionSP(params object[] prm);
        void SaveUserCommand(string sql);

        /**==================================================*/
        void SaveObject<T>(T classobject) where T : new();
        void UpdateObject<T>(T classobject, string condition) where T : new();
        void DeleteObject<T>(T classobject, string condition) where T : new();
        /**==================================================*/
        List<T> CollectionObjCustomMapp<T>(T classobject, string classmethod, string sqlquery) where T : new();
        List<T> CollectionObjClassMapp<T>(T classobject, string sqlquery) where T : new();


        /**==================================================*/
        T SingleObjectCustomMapp<T>(T classobject, string classmethod, string sqlquery) where T : new();
        T SingleObjectClassMapp<T>(T classobject, string sqlquery) where T : new();


        /**==================================================*/
        T SingleObject<T>(T classobject, string condition) where T : new();
        List<T> CollectionObject<T>(T classobject) where T : new();
        object GetJsonArray(string sqlquery);

        /**==================================================*/
        object PrimaryKey(object TableName);
        object PopulateComboBox(string sql, object value, object text, object initialtext);
        object GetDataset(string sql, ref DataSet ds);
        Dictionary<string, object> DicObject(string sql);
        object KeyForReport(string TableName);
        /***===============================================*/
        object ScalerValue(string sql);

    }
}
