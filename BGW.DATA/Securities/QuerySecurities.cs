using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Securities
{
    public class QuerySecurities
    {
        public static string Qr_Roll_Cbo()
        {
            return $"SELECT RollId,RollName FROM [Securities].[UserRoll]";
        }
        public static string Qr_User_List()
        {
            return $"SELECT T0.UserCode,T0.FullName,T0.UserName,T1.RollName FROM [Securities].[Users] T0," +
                $"[Securities].[UserRoll] T1 WHERE T0.RefRollId = T1.RollId";
        }
    }
}
