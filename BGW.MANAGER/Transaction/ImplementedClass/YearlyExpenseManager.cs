using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MANAGER.Transaction.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.ImplementedClass
{
    public class YearlyExpenseManager : IYearlyExpenseManager
    {
        public void DeleteYearlyEx(long yexid)
        {
            throw new NotImplementedException();
        }

        public void DeleteYrarlyEx_Row(long rowid)
        {
            using(var _getWay = new GetWay())
            {
                var yearlyExp2s = new YearlyExpenseData().YearlyExpenses2List(rowId: rowid.ToString());
                if (yearlyExp2s.Count == 0)
                {
                    throw new Exception("Records does's not exists in database");
                }
                try
                {
                    _getWay.BeginTran();
                    _getWay.DeleteObject(new YearlyExpenses2Model(), $"YearlyExId={rowid}");
                    _getWay.DeleteObject(new YearlyExpenses1Model(), $"RowId={rowid}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void InsertYearlyEx(YearlyExpensesModel yearlyExpenses, List<YearlyExpenses1Model> yearlyExpenses1s)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    yearlyExpenses.TransId = _getWay.PrimaryKey("YearlyEx").Int64Ext();
                    _getWay.SaveObject(yearlyExpenses);
                    foreach(var item in yearlyExpenses1s)
                    {
                        item.RowId = _getWay.PrimaryKey("YearlyEx1").Int64Ext();
                        item.RefTransId = yearlyExpenses.TransId;
                        item.RefPostingDate = yearlyExpenses.PostingDate;
                        _getWay.SaveObject(item);
                        var res = _getWay.ScalerValue($"[System_Procedure].[Yearly_Expense_Monthy_depreciation_process_] " +
                            $"{item.RowId},'{item.RefPostingDate?.DateDBEx()}','{item.REndDate.DateDBEx()}',{item.UnitAmt},{item.AddedBy}," +
                            $"'{item.AddedDate.DateDBEx()}',{item.ModifiedBy},'{item.ModifiedDate.DateDBEx()}'");
                        if (res.ToString() != "0")
                        {
                            throw new Exception("Monthly expense depreciation process error");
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

        public void UpdateYearlyEx(YearlyExpensesModel yearlyExpenses, List<YearlyExpenses1Model> yearlyExpenses1s)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var expobj = new YearlyExpenseData().YearlyExpenseObj((Int64)yearlyExpenses.TransId);
                    var exp1s = new YearlyExpenseData().YearlyExpense1List(yearlyExpenses.TransId.ToString());
                    if (expobj == null || exp1s == null)
                    {
                        throw new Exception("This record doesn't exists in database");
                    }
                    _getWay.BeginTran();
                    yearlyExpenses.AddedBy = expobj.AddedBy;
                    yearlyExpenses.AddedDate = expobj.AddedDate;
                    _getWay.UpdateObject(yearlyExpenses, $"TransId={yearlyExpenses.TransId}");
                    foreach (var exp1 in yearlyExpenses1s)
                    {
                        exp1.AddedBy = exp1s.FirstOrDefault(e => e.RowId == exp1.RowId).AddedBy;
                        exp1.AddedDate = exp1s.FirstOrDefault(e => e.RowId == exp1.RowId).AddedDate;
                        exp1.RefPostingDate = yearlyExpenses.PostingDate;
                        _getWay.UpdateObject(exp1, $"RowId={exp1.RowId}");

                        var res = _getWay.ScalerValue($"[System_Procedure].[Yearly_Expense_Monthy_depreciation_process_] " +
                            $"{exp1.RowId},'{exp1.RefPostingDate?.DateDBEx()}','{exp1.REndDate.DateDBEx()}',{exp1.UnitAmt},{exp1.AddedBy}," +
                            $"'{exp1.AddedDate.DateDBEx()}',{exp1.ModifiedBy},'{exp1.ModifiedDate.DateDBEx()}'");
                        if (res.ToString() != "0")
                        {
                            throw new Exception("Monthly expense depreciation process error");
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

        public void UpdateYearlyEx(YearlyExpensesModel yearlyExpenses, List<YearlyExpenses1Model> yearlyExpenses1s, ArrayList rowidlist)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    //var expobj = new YearlyExpenseData().YearlyExpenseObj((Int64)yearlyExpenses.TransId);
                    //var exp1s = new YearlyExpenseData().YearlyExpense1List(yearlyExpenses.TransId.ToString());
                    
                    _getWay.BeginTran();

                    foreach(var rowid in rowidlist)
                    {
                        _getWay.DeleteObject(new YearlyExpenses2Model(), $"YearlyExId={rowid}");
                        _getWay.DeleteObject(new YearlyExpenses1Model(), $"RowId={rowid}");
                    }

                    var expobj = _getWay.SingleObject(new YearlyExpensesModel(),$"TransId={yearlyExpenses.TransId}");//new YearlyExpenseData().YearlyExpenseObj((Int64)yearlyExpenses.TransId);
                    var exp1s =_getWay.CollectionObject(new YearlyExpenses1Model()).FindAll(e=>e.RefTransId==yearlyExpenses.TransId);//new YearlyExpenseData().YearlyExpense1List(yearlyExpenses.TransId.ToString());
                    if (expobj == null || exp1s.Count == 0)
                    {
                        throw new Exception("This record doesn't exists in database");
                    }
                    yearlyExpenses.AddedBy = (Int64)expobj.AddedBy;
                    yearlyExpenses.AddedDate = (DateTime)expobj.AddedDate;
                    _getWay.UpdateObject(yearlyExpenses, $"TransId={yearlyExpenses.TransId}");
                    foreach (var exp1 in yearlyExpenses1s)
                    {
                        exp1.AddedBy = (Int64)exp1s.FirstOrDefault(e => e.RowId == exp1.RowId).AddedBy;
                        exp1.AddedDate = (DateTime)exp1s.FirstOrDefault(e => e.RowId == exp1.RowId).AddedDate;
                        exp1.RefPostingDate = yearlyExpenses.PostingDate;
                        _getWay.UpdateObject(exp1, $"RowId={exp1.RowId}");

                        var res = _getWay.ScalerValue($"[System_Procedure].[Yearly_Expense_Monthy_depreciation_process_] " +
                            $"{exp1.RowId},'{exp1.RefPostingDate?.DateDBEx()}','{exp1.REndDate.DateDBEx()}',{exp1.UnitAmt},{exp1.AddedBy}," +
                            $"'{exp1.AddedDate.DateDBEx()}',{exp1.ModifiedBy},'{exp1.ModifiedDate.DateDBEx()}'");
                        if (res.ToString() != "0")
                        {
                            throw new Exception("Monthly expense depreciation process error");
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
