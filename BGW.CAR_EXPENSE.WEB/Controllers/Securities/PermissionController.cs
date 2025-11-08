using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.MANAGER.Securities.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Securities.Interface;
using BGW.CAREXPENSE.MODEL.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Securities
{
    [Authorizationbgw]
    [Route("[controller]/[action]")]

    public class PermissionController : Controller
    {
        private readonly IMenuManager _imenumanager;
        private readonly MenuConfigData _menudata;
        private readonly IPermissionManager _permissionmanager;
        public PermissionController()
        {
            this._imenumanager = new MenuManager();
            this._menudata = new MenuConfigData();
            this._permissionmanager = new PermissionManager();
        }
        [Authencationbgw]
        [Route("[controller]/[action]")]
        public ActionResult Update_Permission(Int64 id)
        {
            ViewData["user_id"] = id;
            return View();
        }
        [HttpPost]
        [Authencationbgw]
        public JsonResult Update_Permission(ActionPermissionModel permission)
        {
            try
            {
                if (permission.SI == null)
                {
                    permission.AddedBy = Session["UserCode"].Int64Ext();
                    permission.AddedDate = DateTime.Now;
                }
                else
                {
                    permission.ModifiedBy = Session["UserCode"].Int64Ext();
                    permission.ModifiedDate = DateTime.Now;
                }
                if (ModelState.IsValid)
                {
                    _permissionmanager.Update(permission);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state error");
                }
                
            }
            catch (Exception ex)
            {

                return Json(ex.Message);
            }
        }
        public JsonResult MenuList(Int64 user_id)
        {
            return Json(ReportHtml(user_id));
        }

        public string ReportHtml(Int64 user_id)
        {
            try
            {
                var modules = _imenumanager.Modules();
                var menus = _menudata.MenuView_List(user_id);
                string htmLM = "";

                htmLM += "<ul>";

                foreach (var model in modules)
                {
                    htmLM += "<li class='isFolder'>";
                    htmLM += model.DisplayName;
                    htmLM += "<ul>";
                    foreach (var drMen in menus.FindAll(e => e.ModuleCode == model.ModuleCode))
                    {
                        if (drMen.MenuCode == drMen.ParentCode)
                        {
                            if (drMen.Parent != "Parent")
                            {

                                htmLM += "<li value=" + drMen.MenuCode + ">";
                                htmLM += "<a href='#/" + drMen.MenuCode + "' name='" + drMen.MenuCode + "' class='linkk'>" +
                                                    drMen.MenuName+" - "+drMen.Authorize +
                                            "</a>";
                                // htmLM += drMen.DisplayName;                           
                            }
                            else
                            {
                                htmLM += "<li data-uiicon='ui-icon-scissors'>";
                                //htmLM += drMen.DisplayName;  
                                htmLM += "<a href='#/" + drMen.MenuCode + "' name='" + drMen.MenuCode + "' class='linkk'>" +
                                                    drMen.MenuName +
                                            "</a>";
                                htmLM += "<ul>";

                                foreach (var drSub in menus.FindAll(e => e.ParentCode == drMen.ParentCode).ToList())
                                {
                                    if (drSub.MenuCode != drSub.ParentCode)
                                    {
                                        htmLM +=
                                        "<li>" +
                                            "<a class='linkk' href='#/" + drSub.MenuCode + "' name='" + drSub.MenuCode + "' >" +
                                                    drSub.MenuName + " - " + drSub.Authorize +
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

        public JsonResult PermissionObj(Int64 user_id,Int32 menu_code)
        {
            try
            {
                var menu_obj = _menudata.MenuView_List(user_id).FirstOrDefault(e=>e.MenuCode==menu_code && e.Parent==string.Empty);
                return Json(menu_obj);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}