using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Reports
{
    class QueryReportList
    {
        internal static string Qr_Report_List()
        {
            return $"SELECT T0.ReportID,T1.ModuleName Module,T2.DisplayName Menu,T0.DisplayName Report,T0.ReportPath FROM Reports.ReportMenu T0 " +
                $"INNER JOIN Reports.ReportModule T1 ON T0.ModuleID = T1.ModuleID " +
                $"LEFT JOIN(SELECT* FROM Reports.ReportMenu WHERE IsParent= 1) T2 ON T2.ReportID=T0.ParentID " +
                $"WHERE T0.IsParent <> 1";
        }
        internal static string Qr_Report_Module_cbo()
        {
            return $"SELECT ModuleID,DisplayName FROM Reports.ReportModule";
        }
        internal static string Qr_Report_Menu_cbo(Int64 moduleId)
        {
            return $"SELECT ReportID,DisplayName FROM Reports.ReportMenu WHERE IsParent=1 AND ModuleID='{moduleId}'";
        }
        internal static string Qr_Report_Parm_List(Int64 reportId)
        {
            return $"SELECT *,NULL ParmVal FROM Reports.ReportChild WHERE ReportID={reportId}";
        }
    }
}
