using BGW.CAREXPENSE.DATA.Reports;
using BGW.CAREXPENSE.MODEL.ViewModel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Reports
{
    public class ViewReportController : Controller
    {
        private readonly ReportData _rptdata;
        public ViewReportController()
        {
            this._rptdata = new ReportData();
        }
        public ActionResult ReportView()
        {
            
            return View();
        }
        public JsonResult ReportMenu()
        {
            try
            {
                return Json(ReportHtml(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public string ReportHtml()
        {
            try
            {
                var reportModuleList = _rptdata.RptModules();
                var reportMenuList = _rptdata.RptMenus();

                string htmLM = "";

                htmLM += "<ul>";

                foreach (var model in reportModuleList)
                {
                    htmLM += "<li class='isFolder'>";
                    htmLM += model.DisplayName;
                    htmLM += "<ul>";
                    foreach (var drMen in reportMenuList.FindAll(e => e.ModuleID == model.ModuleID).ToList())
                    {
                        if (drMen.ReportID == drMen.ParentID)
                        {
                            if (drMen.ReportPath != null)
                            {

                                htmLM += "<li value=" + drMen.ReportID + ">";
                                htmLM += "<a href='#/" + drMen.ReportID + "' name='" + drMen.ReportID + "' class='linkk'>" +
                                                    drMen.DisplayName +
                                            "</a>";
                                // htmLM += drMen.DisplayName;                           
                            }
                            else
                            {
                                htmLM += "<li data-uiicon='ui-icon-scissors'>";
                                //htmLM += drMen.DisplayName;  
                                htmLM += "<a href='#/" + drMen.ReportID + "' name='" + drMen.ReportID + "' class='linkk'>" +
                                                    drMen.DisplayName +
                                            "</a>";
                                htmLM += "<ul>";

                                foreach (var drSub in reportMenuList.FindAll(e => e.ParentID == drMen.ParentID).ToList())
                                {
                                    if (drSub.ReportID != drSub.ParentID)
                                    {
                                        htmLM +=
                                        "<li>" +
                                            "<a class='linkk' href='#/" + drSub.ReportID + "' name='" + drSub.ReportID + "' >" +
                                                    drSub.DisplayName +
                                            "</a>" +
                                        "</li>";
                                    }
                                }
                                htmLM += "</ul>";
                            }
                        }
                    }
                    htmLM += "</li>";
                    htmLM += "</ul>";

                }
                htmLM += "</ul>";

                return htmLM;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        #region View
        [HttpPost]
        public JsonResult ViewReport(List<PreViewReportModel> rptchildlist)
        {
            try
            {
                Session["ParameterList"] = rptchildlist;
                Session["pdf"] = false;
                return Json(0);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        public JsonResult ViewReportPdf(List<PreViewReportModel> rptchildlist)
        {
            try
            {
                Session["ParameterList"] = rptchildlist;
                Session["pdf"] = true;
                return Json(0);
            }
            catch (Exception)
            {

                throw;
            }

        }
        [HttpPost]
        public JsonResult ViewReportFile(List<PreViewReportModel> rptchildlist,string fileType)
        {
            try
            {
                foreach(var item in rptchildlist)
                {
                    if(item.IsRequired==true && item.ParmVal == null)
                    {
                        throw new Exception(item.ParmName+" is required");
                    }
                }
                Session["ParameterList"] = (rptchildlist==null)?null:rptchildlist;
                Session["file"] = fileType;
                return Json(0);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }
        public ActionResult RedirectAction()
        {
            return RedirectToAction("ReportView");
        }
        #endregion
    }
}