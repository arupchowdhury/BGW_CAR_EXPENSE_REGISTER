using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.DATA.MasterData;
using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MANAGER.Transaction.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Transaction.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.CAREXPENSE.MODEL.ViewModel.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Transaction
{
    [Authorizationbgw]
    public class ExpenseEntryController : Controller
    {
        private readonly IExpenseManager _iexpense;
        private readonly ExpenseData _exdata;
        private readonly JournalTypeData _jtypedata;
        private readonly CarInformationData _cardata;
        public ExpenseEntryController()
        {
            this._iexpense = new ExpenseManager();
            this._exdata = new ExpenseData();
            this._jtypedata = new JournalTypeData();
            this._cardata = new CarInformationData();
        }
        [Authencationbgw]
        public ActionResult ExpenseList()
        {
            return View();
        }
        [Authencationbgw]
        public ActionResult InsertEx()
        {
            ViewBag.Jtype = _jtypedata.cboJournalType();
            return View();
        }
        [Authencationbgw]
        public ActionResult UpdateEx(Int64 id)
        {
            object model = _exdata.ExpenseObj(id);
            ViewBag.Jtype = _jtypedata.cboJournalType();
            return View(model);
        }
        [Authencationbgw]
        public ActionResult DeleteEx(Int64 id)
        {
            object model = _exdata.ExpenseEntryView(id);
            return View(model);
        }
        #region Post
        [HttpPost]
        [Authencationbgw]
        public JsonResult InsertEx(ExpenseModel expense,List<Expense1Model> expense1s)
        {
            try
            {
                if (expense1s == null)
                {
                    throw new Exception("Expenses must be non nullable");
                }
                expense.AddedBy = 1;
                expense.AddedDate = DateTime.Now;
                foreach(var exp1 in expense1s)
                {
                    exp1.RefPostingDate = expense.PostingDate;
                    exp1.AddedBy = expense.AddedBy;
                    exp1.AddedDate = expense.AddedDate;
                }
                if (ModelState.IsValid)
                {
                    _iexpense.InsertExpense(expense, expense1s);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid");
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
                throw ex;
            }
        }
        [HttpPost]
        [Authencationbgw]
        public JsonResult UpdateEx(ExpenseModel expense, List<Expense1Model> expense1s)
        {
            try
            {
                if (expense1s == null)
                {
                    throw new Exception("Expenses must be non nullable");
                }
                expense.ModifiedBy = 1;
                expense.ModifiedDate = DateTime.Now;
                expense.TotalExpense = expense1s.Sum(e => e.Amount);
                foreach (var exp1 in expense1s)
                {
                    if (exp1.RowId == null)
                    {
                        //expense1s.Remove(exp1);
                        //throw new Exception("You can only update existing document but not to add new row.");
                        exp1.RefPostingDate = expense.PostingDate;
                        exp1.AddedBy = expense.ModifiedBy;
                        exp1.AddedDate = expense.ModifiedDate;
                    }
                    else
                    {
                        exp1.RefPostingDate = expense.PostingDate;
                        exp1.ModifiedBy = expense.ModifiedBy;
                        exp1.ModifiedDate = expense.ModifiedDate;
                    }
                    

                }
                if (ModelState.IsValid)
                {
                    _iexpense.UpdateExpense(expense, expense1s);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid");
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
                throw ex;
            }
        }
        [HttpPost]
        [Authencationbgw]
        public JsonResult DeleteEx(ExpenseEntryViewModel expenseview)
        {
            try
            {
                
                if (ModelState.IsValid)
                {
                    _iexpense.DeleteExpense((Int64)expenseview.ExpenseModel.TransId);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid");
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
                throw ex;
            }
        }
        #endregion
    }
}