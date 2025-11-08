using BGW.CAREXPENSE.MODEL.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.Interface
{
    public interface IExpenseManager
    {
        void InsertExpense(ExpenseModel expenseobj, List<Expense1Model> expense1s);
        void UpdateExpense(ExpenseModel expenseobj, List<Expense1Model> expense1s);
        void DeleteExpense(Int64 extransId);
    }
}
