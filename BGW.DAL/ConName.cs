using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.DAL
{
    class ConName
    {
        public String ConnectionName { get; set; }

        public String GetConnectionName(String providerName)
        {
            if (providerName == "System.Data.SqlClient")
                ConnectionName = "SQL";
            else if (providerName == "System.Data.OleDb")
                ConnectionName = "ORACAL";

            return ConnectionName;
        }
    }
}
