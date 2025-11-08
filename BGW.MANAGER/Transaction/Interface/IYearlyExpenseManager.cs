using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MODEL.Transaction;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.Interface
{
    public interface IYearlyExpenseManager
    {
        void InsertYearlyEx(YearlyExpensesModel yearlyExpenses, List<YearlyExpenses1Model> yearlyExpenses1s);
        void UpdateYearlyEx(YearlyExpensesModel yearlyExpenses, List<YearlyExpenses1Model> yearlyExpenses1s);
        void UpdateYearlyEx(YearlyExpensesModel yearlyExpenses, List<YearlyExpenses1Model> yearlyExpenses1s,ArrayList rowidlist);
        void DeleteYearlyEx(Int64 yexid);
        void DeleteYrarlyEx_Row(Int64 rowid);
    }
}
