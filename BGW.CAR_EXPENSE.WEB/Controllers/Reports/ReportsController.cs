using BGW.CAREXPENSE.DATA.Reports;
using BGW.CAREXPENSE.MANAGER.Reports.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Reports.Interface;
using BGW.CAREXPENSE.MODEL.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Reports
{
    public class ReportsController : Controller
    {
        private readonly IReportsManager _ireports;
        private readonly ReportData _reportData;
        public ReportsController()
        {
            this._ireports = new ReportsManager();
            this._reportData = new ReportData();
        }
        public ActionResult ReportList()
        {
            return View();
        }
        public ActionResult InsertReport()
        {
            ViewBag.cboModule = _reportData.cboReportModule();
            ViewBag.cboParent = _reportData.cboReportMenu("0");
            return View();
        }
        public ActionResult UpdateReport(Int64 id)
        {
            object model = _reportData.ReportMenuObj(id.ToString());
            ViewBag.cboModule = _reportData.cboReportModule();
            ViewBag.cboParent = _reportData.cboReportMenu(((ReportsMenuModel)model).ModuleID.ToString());
            
            return View(model);
        }
        public ActionResult DeleteReport(Int64 id)
        {
            object model = _reportData.ReportMenuObj(id.ToString());
            return View(model);
        }
        #region Post
        [HttpPost]
        public JsonResult InsertReport(ReportsMenuModel reportsMenu,List<ReportChildModel> childModels)
        {
            try
            {
                if (reportsMenu == null)
                {
                    throw new Exception("Object cannot be null.");
                }
                if (ModelState.IsValid)
                {
                    _ireports.InsertReport(reportsMenu, childModels: childModels);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid");
                }
            }
            catch (Exception ex)
            {
                return Json(0);
                throw ex;
            }
        }

        [HttpPost]
        public JsonResult UpdateReport(ReportsMenuModel reportsMenu, List<ReportChildModel> childModels)
        {
            try
            {
                if (reportsMenu == null)
                {
                    throw new Exception("Object cannot be null.");
                }
                if (reportsMenu.ReportID == null)
                {
                    throw new Exception("This document is not updatable");
                }
                if (ModelState.IsValid)
                {
                    _ireports.UpdateReport(reportsMenu, childModels: childModels);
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
        public JsonResult DeleteReport(ReportsMenuModel reportsMenu, List<ReportChildModel> childModels)
        {
            try
            {
                if (reportsMenu == null)
                {
                    throw new Exception("Object cannot be null.");
                }
                if (reportsMenu.ReportID == null)
                {
                    throw new Exception("This document is not deletable");
                }
                if (ModelState.IsValid)
                {
                    _ireports.DeleteReport((Int64)reportsMenu.ReportID);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid");
                }
            }
            catch (Exception ex)
            {
                return Json(0);
                throw ex;
            }
        }
        #endregion
    }
}