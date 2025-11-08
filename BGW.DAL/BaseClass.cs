using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.DAL
{
    public class BaseClass
    {
        public virtual object[] SetParameter()
        {
            return new object[] { };
        }
        public virtual object[] SetParm()
        {
            return new object[] { };
        }
        public virtual object MapParameter(IDataReader reader)
        {
            return new object();
        }

        public bool SetAdded;
        public bool SetUpdated;
        public bool SetDeleted;

        public string SpName;
        public virtual string TableName()
        {
            return "";
        }
        public bool Added()
        {
            SetAdded = true;
            return SetAdded;
        }
        public bool Updated()
        {
            SetUpdated = true;
            return SetUpdated;
        }
        public bool Deleted()
        {
            SetDeleted = true;
            return SetDeleted;
        }       
    }
}
