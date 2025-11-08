using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.MODEL
{
    public static class TableContext
    {
        public static String Modules { get { return "[Securities].[Modules]"; } }
        public static String Menus { get { return "[Securities].[Menus]"; } }
        public static String ExpenseCategory { get { return "[Configs].[ExpenseCategory]"; } }
        public static String ExpenseHead { get { return "[Configs].[ExpenseHead]"; } }
        public static String JournalType { get { return "[Configs].[JournalType]"; } }
        public static String CarUsers { get { return "[MasterData].[CarsUser]"; } }
        public static String CarInformation { get { return "[MasterData].[CarsInformation]"; } }
        public static String Expense { get { return "[Expenses].[Expenses]"; } }
        public static String Expense1 { get { return "[Expenses].[Expenses1]"; } }
        public static String MileageEntry { get { return "[Expenses].[MileageEntry]"; } }
        public static String PeriodSettings { get { return "[Configs].[PeriodSettings]"; } }
        public static String FuelConsumption { get { return "[Expenses].[FuelConsumption]"; } }
        public static String Users { get { return "[Securities].[Users]"; } }
        public static String ReportParmType { get { return "[Configs].[ReportParmType]"; } }
        public static String ReportModule { get { return "[Reports].[ReportModule]"; } }
        public static String ReportMenu { get { return "[Reports].[ReportMenu]"; } }
        public static String ReportChild { get { return "[Reports].[ReportChild]"; } }
        public static String DepUnits { get { return "[Configs].[DepUnits]"; } }
        public static String Depriciation { get { return "[MasterData].[Depriciation]"; } }
        public static String YearlyDepriciation { get { return "[Expenses].[YearlyDepriciation]"; } }
        public static String EntryType { get { return "[Configs].[EntryType]"; } }
        public static String YearlyExpenses { get { return "[Expenses].[YearlyExpenses]"; } }
        public static String YearlyExpenses1 { get { return "[Expenses].[YearlyExpenses1]"; } }
        public static String tblSigneture { get { return "[Securities].[tblSigneture]"; } }
        public static String UserRoll { get { return "Securities.UserRoll"; } }
        public static String ActionPermission { get { return "Securities.ActionPermission"; } }
        public static String YearlyExpenses2 { get { return "Expenses.YearlyExpenses2"; } }
        public static String FuelClosing { get { return "[Expenses].[FuelClosingEntry]"; } }
    }
}
