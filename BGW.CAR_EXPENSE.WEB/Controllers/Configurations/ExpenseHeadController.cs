using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.MANAGER.Configurations.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Configurations.Interface;
using BGW.CAREXPENSE.MANAGER.Transaction.Interface;
using BGW.CAREXPENSE.MODEL.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Configurations
{
    [Authorizationbgw]
    public class ExpenseHeadController : Controller
    {
        private readonly IEnxpenseHeadManager _iheadManager;
        private readonly EnxpenseHeadData _headData;
        private readonly ExpenseCategoryData _exctData;
        public ExpenseHeadController()
        {
            this._iheadManager = new EnxpenseHeadManager();
            this._headData = new EnxpenseHeadData();
            this._exctData = new ExpenseCategoryData();
        }
        [Authencationbgw]
        public ActionResult ExHeads()
        {
            return View();
        }
        [Authencationbgw]
        public ActionResult InsertHead()
        {
            ViewBag.ExCtId = _exctData.cboExCategory();
            return View();
        }
        [Authencationbgw]
        public ActionResult UpdateHead(Int64 id)
        {
            ViewBag.ExCtId = _exctData.cboExCategory();
            object model = _headData.ExHeadObj(id);
            return View(model);
        }
        [Authencationbgw]
        public ActionResult DeleteHead(Int64 id)
        {
            object model = _headData.ExHeadObj(id);
            return View(model);
        }

        #region Post
        [HttpPost]
        [Authencationbgw]
        public JsonResult InsertHead(ExpenseHeadModel expense)
        {
            try
            {
                expense.AddedBy = 1;
                expense.AddedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iheadManager.InsertExHead(expense);
                    return Json(0);
                }
                else
                {
                    return Json("Model state is not valid");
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
        public JsonResult UpdateHead(ExpenseHeadModel expense)
        {
            try
            {
                expense.ModifiedBy = 1;
                expense.ModifiedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iheadManager.UpdateExHead(expense);
                    return Json(0);
                }
                else
                {
                    return Json("Model state is not valid");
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
        public JsonResult DeleteHead(ExpenseHeadModel expense)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _iheadManager.DeleteExHead(expense.ExpenseCode);
                    return Json(0);
                }
                else
                {
                    return Json("Model state is not valid");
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