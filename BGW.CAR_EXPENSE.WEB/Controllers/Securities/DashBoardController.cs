using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.MANAGER.Securities.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Securities.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Securities
{
    /// <summary>
    /// [Authorizationbgw]
    /// </summary>
    public class DashBoardController : Controller
    {
        // GET: DashBoard
        private readonly IMenuManager _imenumanager;
        public DashBoardController()
        {
            this._imenumanager = new MenuManager();
        }
        public ActionResult DashBoard()
        {
            return View();
        }
        public JsonResult LeftMenu()
        {
            try
            {
                return Json(Leftmenu());
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private string Leftmenu()
        {
            var appSettings = "";
            //appSettings = ConfigurationManager.AppSettings.GetValues(ConfigurationManager.AppSettings.GetKey(4))+"/";
            appSettings = ConfigurationManager.AppSettings["url"];
            string htmLM = "";
            string hrf = "";

            htmLM += "<ul class='nav nav-list' style='top: 0px;'>";
            htmLM += "<li class='active'>" +
                    "<a href='#'>" +
                        "<i class='menu-icon fa fa-tachometer'></i>" +
                        "<span class='menu-text'> Menu </span>" +
                    "</a>" +

                    "<b class='arrow'></b>" +
                "</li>";

            foreach (var module in _imenumanager.Modules())
            {
                htmLM += "<li class=''>" +
                    "<a href='#' class='dropdown-toggle'>" +
                        "<i class='menu-icon fa " + module.Icon.ToString() + "'></i>" +
                        "<span class='menu-text'>";
                htmLM += module.DisplayName.ToString();
                htmLM += "</span>" +
                        "<b class='arrow fa fa-angle-down'></b>" +
                    "</a>" +
                    "<b class='arrow'></b>";
                htmLM += "<ul class='submenu'>";

                foreach (var leftmenu in _imenumanager.Menus(module.ModuleCode))
                {
                    if (leftmenu.MenuCode == leftmenu.ParentCode)
                    {
                        if (leftmenu.Action != null)
                        {
                            hrf = "<a href='/" + appSettings + leftmenu.Controller + "/" + leftmenu.Action + "'>";
                            htmLM += "<li class=''>" +
                            hrf +
                                "<i class='menu-icon fa fa-file-text-o red'></i>";
                            htmLM += leftmenu.DisplayName;
                            htmLM += "</span>" +//</span>
                            "<b class=''></b>" +  //arrow fa fa-angle-down
                        "</a>" +
                        "<b class=''></b>"; //arrow
                        }
                        else
                        {
                            hrf = "<a href='#' class='dropdown-toggle'>";

                            htmLM += "<li class=''>" +
                                hrf +
                                    "<i class='menu-icon fa fa-folder-open-o red'></i>";
                            htmLM += leftmenu.DisplayName;
                            htmLM += "</span>" +
                            "<b class='arrow fa fa-angle-down'></b>" +
                        "</a>" +
                        "<b class='arrow'></b>";
                            htmLM += "<ul class='submenu'>";

                            foreach (var leftmenusub in _imenumanager.Menus(module.ModuleCode).Where(e => e.ParentCode == leftmenu.ParentCode))
                            {
                                if (leftmenusub.MenuCode.ToString() != leftmenusub.ParentCode.ToString())
                                {
                                    htmLM +=
                                    "<li class=''>" +
                                        "<a href='/" + appSettings + leftmenusub.Controller + "/" + leftmenusub.Action + "'>" +
                                            "<i class='menu-icon fa fa-file-text-o red'></i>" +
                                            leftmenusub.DisplayName +
                                        "</a>" +

                                        "<b class='arrow'></b>" +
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
    }
}