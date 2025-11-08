using BGW.CAREXPENSE.MODEL.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.ViewModel.Transaction
{
    public class ExpenseEntryViewModel
    {
        public ExpenseModel ExpenseModel { get; set; }
        public List<Expense1ViwModel> Expense1ViwModels { get; set; }
    }
}
