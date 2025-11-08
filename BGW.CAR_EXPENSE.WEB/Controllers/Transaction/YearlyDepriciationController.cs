using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.MasterData;
using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MANAGER.Transaction.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Transaction.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Transaction
{
    [Authorizationbgw]
    public class YearlyDepriciationController : Controller
    {
        private readonly IYearlyDepriciationManager _iydepmanager;
        private readonly CarInformationData _cardata;
        private readonly YearlyDepriciationData _yearlydepdata;
        public YearlyDepriciationController()
        {
            this._iydepmanager = new YearlyDepriciationManager();
            this._cardata = new CarInformationData();
            this._yearlydepdata = new YearlyDepriciationData();
        }
        [Authencationbgw]
        public ActionResult YearlyDepList()
        {
            return View();
        }
        [Authencationbgw]
        public ActionResult RunYearDep()
        {
            return View();
        }
        [Authencationbgw] 
        public ActionResult InsertManualYearDep()
        {
            ViewBag.cboCars = _cardata.cboCars();
            return View();
        }
        [Authencationbgw]
        public ActionResult UpdateManualYearDep(Int64 id)
        {
            ViewBag.cboCars = _cardata.cboCars();
            object model = _yearlydepdata.YeralyDepObj(id.ToString());
            return View(model);
        }
        [Authencationbgw]
        public ActionResult DeleteManualYearDep(Int64 id)
        {
            object model = _yearlydepdata.YeralyDepObj(id.ToString());
            return View(model);
        }
        #region Post
        [HttpPost]
        [Authencationbgw]
        public JsonResult RunYearDep(List<YearlyDepriciationModel> yearlyDepriciations)
        {
            try
            {
                if (yearlyDepriciations == null)
                {
                    throw new Exception("Yearly depreciation list is empty.");
                }
                var usercode = Session["UserCode"].Int64Ext();
                if (ModelState.IsValid)
                {
                    _iydepmanager.UpdateYearlyDepriciation(yearlyDepriciations: yearlyDepriciations, usercode: usercode);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Yearly depreciation list is empty.");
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
        public JsonResult InsertManualYearDep(YearlyDepriciationModel yearlyDepriciation)
        {
            try
            {
                yearlyDepriciation.AddedBy = Session["UserCode"].Int64Ext();
                yearlyDepriciation.AddedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iydepmanager.InsertManualDep(yearlyDepriciation);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid.");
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
        public JsonResult UpdateManualYearDep(YearlyDepriciationModel yearlyDepriciation)
        {
            try
            {
                if (yearlyDepriciation.YdepId == null)
                {
                    throw new Exception("This document is not updatable.");
                }
                yearlyDepriciation.ModifiedBy = Session["UserCode"].Int64Ext();
                yearlyDepriciation.ModifiedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iydepmanager.UpdateManualDep(yearlyDepriciation);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid.");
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
        public JsonResult DeleteManualYearDep(YearlyDepriciationModel yearlyDepriciation)
        {
            try
            {
                if (yearlyDepriciation.YdepId == null)
                {
                    throw new Exception("This document is not deletable.");
                }                
                if (ModelState.IsValid)
                {
                    _iydepmanager.DeleteManualDep((Int64)yearlyDepriciation.YdepId);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid.");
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