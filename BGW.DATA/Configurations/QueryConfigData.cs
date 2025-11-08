using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Configurations
{
    class QueryConfigData
    {
        static internal string Qr_Expense_List()
        {
            return $"SELECT T0.ExpenseCode,T0.RefCTId,T1.CategoryName,T0.ExpenseName " +
                        "FROM Configs.ExpenseHead T0,Configs.ExpenseCategory T1 WHERE T0.RefCTId = T1.CTId";
        }
        static internal string Qr_Cbo_Expense_Head()
        {
            return $"SELECT ExpenseCode,ExpenseName+'('+T1.CategoryName+')' ExpenseName FROM [Configs].[ExpenseHead] T0,Configs.ExpenseCategory T1 " +
                $"WHERE T0.RefCTId = T1.CTId AND T1.CategoryName <> 'Yearly' ORDER BY T1.CategoryName";
        }
        static internal string Qr_Cbo_Expense_Head_Yearly()
        {
            return $"SELECT ExpenseCode,ExpenseName+'('+T1.CategoryName+')' ExpenseName FROM [Configs].[ExpenseHead] T0,Configs.ExpenseCategory T1 " +
                $"WHERE T0.RefCTId = T1.CTId AND T1.CategoryName = 'Yearly' ORDER BY T1.CategoryName";
        }
        static internal string Qr_Cbo_Journal_Type()
        {
            return $"SELECT * FROM [Configs].[JournalType]";
        }
        static internal string Qr_Period_list()
        {
            return $"SELECT * FROM [Configs].[PeriodSettings]";
        }
        static internal string Qr_Report_Parm_Type()
        {
            return $"SELECT ParmTypeId,ParmTypeName FROM [Configs].[ReportParmType]";
        }
        static internal string Qr_Depriciation_unit_cbo()
        {
            return $"SELECT UnitId,UnitName FROM [Configs].[DepUnits]";
        }
        static internal string Qr_Todate_DaysNo(object date)
        {
            return $"DECLARE @EndDate DATETIME " +
                $"SELECT @EndDate=DATEADD(year, 1, '{date}')-DAY('{date}') " +
                $"SELECT @EndDate EndDate,DATEDIFF(DAY,'{date}',@EndDate)+1 AS TotalDays";
        }
        static internal string Qr_Menu_Views_By_UserCode(Int64 user_id)
        {
            return $"DECLARE @User_Id BIGINT={user_id} " +
                $"SELECT T1.ModuleCode,T1.DisplayName ModuleName, T0.MenuCode,T0.ParentCode,T0.DisplayName MenuName,'Not Authorize' Authorize, " +
                $"CASE WHEN T0.ParentCode = T0.MenuCode THEN 'Parent' ELSE '' END Parent,NULL SI " +
                $"FROM Securities.Menus T0, Securities.Modules T1 " +
                $"WHERE T0.RefModuleCone = T1.ModuleCode AND " +
                $"T0.MenuCode NOT IN(SELECT RefActionCode FROM Securities.ActionPermission WHERE RefUserCode = @User_Id) " +
                $"UNION ALL " +
                $"SELECT T1.ModuleCode,T1.DisplayName ModuleName, T0.MenuCode,T0.ParentCode,T0.DisplayName MenuName, " +
                $" CASE WHEN T2.IsAuthorize = 1 THEN 'Authorize' ELSE 'Not Authorize' END Authorize," +
                $"CASE WHEN T0.ParentCode = T0.MenuCode THEN 'Parent' ELSE '' END Parent,T2.SI " +
                $"FROM Securities.Menus T0, Securities.Modules T1, Securities.ActionPermission T2 " +
                $"WHERE T0.RefModuleCone = T1.ModuleCode AND T0.MenuCode = T2.RefActionCode AND RefUserCode = @User_Id";
        }
    }
}
