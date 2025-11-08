using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MANAGER.Transaction.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.ImplementedClass
{
    public class ExpenseManager : IExpenseManager
    {
        public void DeleteExpense(long extransId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var expobj = new ExpenseData().ExpenseObj(extransId);
                    var exp1s = new ExpenseData().Expense1List(extransId.ToString());
                    if (expobj == null || exp1s == null)
                    {
                        throw new Exception("This record doesn't exists in database");
                    }
                    _getWay.BeginTran();                    
                    _getWay.DeleteObject(expobj, $"TransId={extransId}");
                    foreach (var exp1 in exp1s)
                    {                        
                        _getWay.DeleteObject(exp1, $"RowId={exp1.RowId}");
                    }                            
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
        public void InsertExpense(ExpenseModel expenseobj, List<Expense1Model> expense1s)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    expenseobj.TransId = _getWay.PrimaryKey("Expense").Int64Ext();
                    _getWay.SaveObject(expenseobj);
                    foreach(var exp1 in expense1s)
                    {
                        exp1.RowId = _getWay.PrimaryKey("Expense1").Int64Ext();
                        exp1.RefTransId = (Int64)expenseobj.TransId;
                        _getWay.SaveObject(exp1);
                    }
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
        public void UpdateExpense(ExpenseModel expenseobj, List<Expense1Model> expense1s)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var expobj = new ExpenseData().ExpenseObj((Int64)expenseobj.TransId);
                    var exp1s = new ExpenseData().Expense1List(expenseobj.TransId.ToString());
                    if(expobj==null || exp1s == null)
                    {
                        throw new Exception("This record doesn't exists in database");
                    }
                    _getWay.BeginTran();
                    expenseobj.AddedBy = expobj.AddedBy;
                    expenseobj.AddedDate = expobj.AddedDate;
                    _getWay.UpdateObject(expenseobj,$"TransId={expenseobj.TransId}");
                    foreach (var exp1 in expense1s)
                    {
                        if (exp1.RowId == null)
                        {
                            exp1.RowId = _getWay.PrimaryKey("Expense1").Int64Ext();
                            exp1.RefTransId = (Int64)expenseobj.TransId;
                            _getWay.SaveObject(exp1);
                        }
                        else
                        {
                            exp1.AddedBy = exp1s.FirstOrDefault(e => e.RowId == exp1.RowId).AddedBy;
                            exp1.AddedDate = exp1s.FirstOrDefault(e => e.RowId == exp1.RowId).AddedDate;
                            _getWay.UpdateObject(exp1, $"RowId={exp1.RowId}");
                        }
                        
                    }
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
    }
}
