using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Transaction
{
    class QueryTransData
    {
        internal static string Qr_Expense_Doc()
        {
            return $"SELECT T0.TransId,T0.PostingDate,T0.JournalRef,T0.JournalType,T1.JtypeName,T0.TotalExpense,T0.Remarks " +
                $"FROM Expenses.Expenses T0,Configs.JournalType T1 WHERE T0.JournalType = T1.JtypeCode ORDER BY T0.PostingDate DESC";
        }
        internal static string Qr_Expense_Doc(Int64 transId)
        {
            return $"SELECT T0.TransId,T0.PostingDate,T0.JournalRef,T0.JournalType,T1.JtypeName,T0.Remarks " +
                $"FROM Expenses.Expenses T0,Configs.JournalType T1 WHERE T0.JournalType = T1.JtypeCode";
        }
        internal static string Qr_Expense1View_List(Int64 transId)
        {
            return $"SELECT T0.RowId,T1.ExpenseName,T2.CarName,T0.VendorName,T0.Amount,T0.RowRemark FROM Expenses.Expenses1 T0," +
                $"Configs.ExpenseHead T1,MasterData.CarsInformation T2 " +
                $"WHERE T0.RefExpenseCode = T1.ExpenseCode AND T0.RefCarCode = T2.CarCode AND T0.RefTransId={transId}";
        }
        internal static string Qr_Mileage_list()
        {
            return $"SELECT T0.MTransId,T0.RefCarCode,T1.DisplayCode+'-'+T1.CarName CarName,T0.PostingDate,T0.Mileage,T0.Period FROM Expenses.MileageEntry T0, " +
                $"MasterData.CarsInformation T1 WHERE T0.RefCarCode = T1.CarCode ORDER BY T0.PostingDate DESC";
        }
        internal static string Qr_Fuel_Consumption_List()
        {
            return $"SELECT T0.FtransId,T0.PostingDate,T0.RefCarCode,T1.DisplayCode+'-'+T1.CarName CarName,T0.Quantity,T0.Remarks,T0.PeriodCode FROM Expenses.FuelConsumption T0, " +
                $"MasterData.CarsInformation T1 WHERE T0.RefCarCode=T1.CarCode ORDER BY T0.PostingDate DESC";
        }
        internal static string Qr_Fuel_Closing_Entry_List()
        {
            return $"SELECT T0.FtransId,T0.PostingDate,T0.RefCarCode,T1.DisplayCode+'-'+T1.CarName CarName,T0.Quantity,T0.Remarks,T0.PeriodCode FROM [Expenses].[FuelClosingEntry] T0, " +
                $"MasterData.CarsInformation T1 WHERE T0.RefCarCode=T1.CarCode ORDER BY T0.PostingDate DESC";
        }
        internal static string Qr_Yearly_Manual_Depereciation_List()
        {
            return $"SELECT T2.YdepId,T2.PostingDate PostingDate,T2.PeriodCode PeriodCode,T1.CarCode,T1.CarName," +
                $" T2.OpeningVal OpeningVal,T2.OpeningDep OpeningDep, T2.CurrDep CurrDep," +
                $" T2.ClosingDep ClosingDep, T0.DeductionRate DepRate, T0.DepId DepMasterId, T0.DeductUnit DepUnit FROM MasterData.Depriciation T0" +
                $" INNER JOIN MasterData.CarsInformation T1 ON T0.CarCode = T1.CarCode " +
                $" INNER JOIN(SELECT* FROM Expenses.YearlyDepriciation WHERE EntryType= 3) T2 ON T0.DepId = T2.DepMasterId AND T0.CarCode = T2.CarCode" +
                $" ORDER BY T2.YdepId DESC";
        }
        internal static string Qr_Yearly_Expense_Doc()
        {
            return $"SELECT T0.TransId,T0.PostingDate,T0.JournalRef,T0.JournalType,T1.JtypeName,T0.TotalExpense,T0.Remarks " +
                $"FROM Expenses.YearlyExpenses T0,Configs.JournalType T1 WHERE T0.JournalType = T1.JtypeCode ORDER BY PostingDate DESC";
        }
    }
}
