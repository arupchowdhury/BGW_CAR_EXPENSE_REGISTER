using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.DAL
{
    class ConProperties
    {
        private string _Connectionstring;
        internal string Connectionstring
        {
            get { return _Connectionstring; }
            set { _Connectionstring = value; }
        }

        private ConnectionStringSettingsCollection _Connectionproperties;
        internal ConnectionStringSettingsCollection Connectionproperties
        {
            get { return ConfigurationManager.ConnectionStrings; }
            set { _Connectionproperties = value; }
        }

        private string _Connectionname;
        internal string Connectionname
        {
            get { return _Connectionname; }
            set { _Connectionname = value; }
        }

        private IDbConnection _Dbconnection;
        internal IDbConnection Dbconnection
        {
            get { return _Dbconnection; }
            set { _Dbconnection = value; }
        }

        private IDbTransaction _Transaction;
        internal IDbTransaction Transaction
        {
            get { return _Transaction; }
            set { _Transaction = value; }
        }

        private IDataAdapter _Dataadapter;
        internal IDataAdapter Dataadapter
        {
            get { return _Dataadapter; }
            set { _Dataadapter = value; }
        }

        private IDbDataAdapter _Dbataadapter;
        internal IDbDataAdapter Dbataadapter
        {
            get { return _Dbataadapter; }
            set { _Dbataadapter = value; }
        }

        private IDataReader _Reader;
        internal IDataReader Reader
        {
            get { return _Reader; }
            set { _Reader = value; }
        }

        private IDbCommand _Dbcommand;
        internal IDbCommand Dbcommand
        {
            get { return _Dbcommand; }
            set { _Dbcommand = value; }
        }
        private string _Provider;
        public string Provider
        {
            get { return _Provider; }
            set { _Provider = value; }
        }

        public string GetConString()
        {
            try
            {
                for (int i = 0; i < Connectionproperties.Count; i++)
                {
                    if (Connectionproperties[i].Name == "Arup")
                    {
                        Connectionstring = Connectionproperties[i].ConnectionString;
                    }
                }

                return Connectionstring;
            }
            catch (Exception)
            {
                throw new Exception("Connection string is not defined");
            }
        }
        public string ConnectionName()
        {
            try
            {
                ConName conName = new ConName();
                for (int i = 0; i < Connectionproperties.Count; i++)
                {
                    if (Connectionproperties[i].Name == "Arup")
                    {
                        Connectionname = conName.GetConnectionName(Connectionproperties[i].ProviderName);
                    }
                }
                return Connectionname;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public string ProviderName()
        {
            try
            {
                for (int i = 0; i < Connectionproperties.Count; i++)
                {
                    if (Connectionproperties[i].Name == "Arup")
                    {
                        Provider = Connectionproperties[i].ProviderName;
                    }
                }

                return Provider;
            }
            catch (Exception)
            {
                throw new Exception("Connection provider is not defined");
            }
        }
    }
}
