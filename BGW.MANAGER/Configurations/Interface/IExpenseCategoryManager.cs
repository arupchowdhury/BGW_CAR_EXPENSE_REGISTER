using BGW.CAREXPENSE.MODEL.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Configurations.Interface
{
    public interface IExpenseCategoryManager
    {        
        void InsertCT(ExpenseCategoryModel expenseCategory);
        void UpdateCT(ExpenseCategoryModel expenseCategory);
        void DeleteCT(ExpenseCategoryModel expenseCategory);
    }
}
