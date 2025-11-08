using BGW.CAR_EXPENSE.WEB.CustomDataHandler;
using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.DATA.MasterData;
using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MANAGER.Transaction.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Transaction.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Transaction
{
    [Authencationbgw]
    public class YearlyExpenseController : Controller
    {
        private readonly IYearlyExpenseManager _iexpense;
        private readonly YearlyExpenseData _exdata;
        private readonly JournalTypeData _jtypedata;
        private readonly CarInformationData _cardata;
        private readonly PeriodSettingsData _perioddata;
        
        public YearlyExpenseController()
        {
            this._iexpense = new YearlyExpenseManager();
            this._exdata = new YearlyExpenseData();
            this._jtypedata = new JournalTypeData();
            this._cardata = new CarInformationData();
            this._perioddata = new PeriodSettingsData();           
        }
        [Authorizationbgw]
        public ActionResult YearlyExList()
        {
            Session.Remove("rowid");
            Session["rowid"] = new ArrayList();
            return View();
        }
        [Authorizationbgw]
        public ActionResult InsertYearlyEx()
        {
            Session.Remove("rowid");
            Session["rowid"] = new ArrayList();
            ViewBag.Jtype = _jtypedata.cboJournalType();
            return View();
        }
        [Authorizationbgw]
        public ActionResult UpdateYearlyEx(Int64 id)
        {
            Session.Remove("rowid");
            Session["rowid"] = new ArrayList();
            ViewBag.Jtype = _jtypedata.cboJournalType();
            object model = _exdata.YearlyExpenseObj(id);
            return View(model);
        }
        [Authorizationbgw]
        public ActionResult DeleteYearlyEx()
        {
            Session.Remove("rowid");
            Session["rowid"] = new ArrayList();
            return View();
        }
        #region Post
        [Authorizationbgw]
        [HttpPost]
        public JsonResult InsertYearlyEx(YearlyExpensesModel yexmodel,List<YearlyExpenses1Model> yex1s)
        {
            try
            {
                if (yex1s == null)
                {
                    throw new Exception("Expenses must be non nullable");
                }
                yexmodel.AddedBy = Session["UserCode"].Int64Ext();
                yexmodel.AddedDate = DateTime.Now;


                var obj = _perioddata.Get_EndDate_DaysNo(yexmodel.PostingDate.ToString());
                yexmodel.EndDate = obj.EndDate;
                yexmodel.TotalDays = obj.TotalDays;

                foreach (var exp1 in yex1s)
                {
                    if (exp1.RowId != null)
                    {
                        yex1s.Remove(exp1);
                        throw new Exception("You can only update existing document but not to add new row.");
                    }

                    exp1.RefPostingDate = yexmodel.PostingDate;
                    exp1.REndDate = yexmodel.EndDate;
                    exp1.TotalDays = yexmodel.TotalDays;
                    exp1.UnitAmt = Convert.ToDecimal(exp1.Amount / yexmodel.TotalDays);
                    exp1.AddedBy = yexmodel.AddedBy;
                    exp1.AddedDate = yexmodel.AddedDate;
                }
                if (ModelState.IsValid)
                {
                    _iexpense.InsertYearlyEx(yexmodel, yex1s);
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
        [Authorizationbgw]
        [HttpPost]
        public JsonResult UpdateYearlyEx(YearlyExpensesModel yexmodel, List<YearlyExpenses1Model> yex1s)
        {
            try
            {
                if (yex1s == null)
                {
                    throw new Exception("Expenses must be non nullable");
                }
                yexmodel.ModifiedBy = Session["UserCode"].Int64Ext();
                yexmodel.ModifiedDate = DateTime.Now;
                yexmodel.TotalExpense = yex1s.Sum(e => e.Amount);

                var obj = _perioddata.Get_EndDate_DaysNo(yexmodel.PostingDate.ToString());
                yexmodel.EndDate = obj.EndDate;
                yexmodel.TotalDays = obj.TotalDays;

                foreach (var exp1 in yex1s)
                {
                    if (exp1.RowId == null)
                    {
                        yex1s.Remove(exp1);
                        throw new Exception("You can only update existing document but not to add new row.");
                    }
                    exp1.RefPostingDate = yexmodel.PostingDate;
                    exp1.REndDate = (DateTime)yexmodel.EndDate;
                    exp1.TotalDays = yexmodel.TotalDays;
                    exp1.UnitAmt = Convert.ToDecimal(exp1.Amount / yexmodel.TotalDays);
                    exp1.ModifiedBy = yexmodel.ModifiedBy;
                    exp1.ModifiedDate = yexmodel.ModifiedDate;
                }
                if (ModelState.IsValid)
                {
                    if (((ArrayList)Session["rowid"]).Count == 0)
                        _iexpense.UpdateYearlyEx(yexmodel, yex1s);
                    else
                    {
                        _iexpense.UpdateYearlyEx(yexmodel, yex1s, ((ArrayList)Session["rowid"]));
                        Session.Remove("rowid");
                    }
                        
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

        [Authorizationbgw]
        public JsonResult DeleteYearlyExRow(Int64 rowid)
        {
            try
            {
                //try
                //{
                //    if (((ArrayList)Session["rowid"]).Count > 0)
                //    {
                //        ((ArrayList)Session["rowid"]).Add(rowid);
                //    }
                //}
                //catch (Exception)
                //{
                //    Session["rowid"] = new ArrayList();
                //    ((ArrayList)Session["rowid"]).Add(rowid);                    
                //}
                ((ArrayList)Session["rowid"]).Add(rowid);
                return Json(0);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);                
            }
        }
        #endregion
    }

    
}