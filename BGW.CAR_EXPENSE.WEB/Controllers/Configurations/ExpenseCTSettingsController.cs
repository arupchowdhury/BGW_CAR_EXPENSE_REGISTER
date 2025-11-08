using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.MANAGER.Configurations.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Configurations.Interface;
using BGW.CAREXPENSE.MODEL.Configurations;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Configurations
{
    [Authorizationbgw]
    public class ExpenseCTSettingsController : Controller
    {
        private readonly IExpenseCategoryManager _iexcManager;
        private readonly ExpenseCategoryData _excdata;
        public ExpenseCTSettingsController()
        {
            this._iexcManager = new ExpenseCategoryManager();
            this ._excdata = new ExpenseCategoryData();
        }
        [Authencationbgw]
        public ActionResult ExCategory()
        {
            return View();
        }
        [Authencationbgw]
        public ActionResult InsertCT()
        {
            return View();
        }
        [Authencationbgw]
        public ActionResult UpdateCT(Int64 id)
        {
            try
            {
                object model = _excdata.ExCategoryObj(ctId: id);
                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction("ExCategory");                
            }
        }
        [Authencationbgw]
        public ActionResult DeleteCT(Int64 id)
        {
            try
            {
                object model = _excdata.ExCategoryObj(ctId: id);
                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction("ExCategory");
            }
        }

        #region Post
        [HttpPost]
        [Authencationbgw]
        public JsonResult InsertCT(ExpenseCategoryModel expenseCategory)
        {
            try
            {                               
                expenseCategory.AddedBy = Session["UserCode"].Int64Ext();
                expenseCategory.AddedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iexcManager.InsertCT(expenseCategory);
                    return Json(0);
                }
                else
                {
                    return Json("Model state is not valid.");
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
        public JsonResult UpdateCT(ExpenseCategoryModel expenseCategory)
        {
            try
            {                
                expenseCategory.ModifiedBy = Session["UserCode"].Int64Ext();
                expenseCategory.ModifiedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iexcManager.UpdateCT(expenseCategory);
                    return Json(0);
                }
                else
                {
                    return Json("Model state is not valid.");
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
                throw;
            }
        }
        [HttpPost]
        [Authencationbgw]
        public JsonResult DeleteCT(ExpenseCategoryModel expenseCategory)
        {
            try
            {                               
                if (ModelState.IsValid)
                {
                    _iexcManager.DeleteCT(expenseCategory);
                    return Json(0);
                }
                else
                {
                    return Json("Model state is not valid.");
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
                throw;
            }
        }
        #endregion
    }
}