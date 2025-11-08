using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.DATA.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace BGW.CAR_EXPENSE.WEB.Securities
{
    [AttributeUsage(AttributeTargets.All)]
    public class Authorizationbgw:ActionFilterAttribute
    {        
        private string Controller { get; set; }
        private string Action { get; set; }
        private Int64? UserCode { get; set; }

        private readonly PermissionData _permission;
        private readonly MenuConfigData _menudata;
        public Authorizationbgw()
        {
            this._permission = new PermissionData();
            this._menudata = new MenuConfigData();
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            SetRoute(filterContext.RouteData);
            if (ActionPermission(controller: Controller, action: Action, usercode:UserCode)==null)
            {
                filterContext.Result = new RedirectToRouteResult(ErrorUrl());
            }
        }
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            SetRoute(filterContext.RouteData);
            if (ActionPermission(controller: Controller, action: Action, usercode: UserCode) == null)
            {
                filterContext.Result = new RedirectToRouteResult(ErrorUrl());
            }
        }
        private void SetRoute(RouteData route)
        {
            try
            {
                Controller = route.Values["controller"].ToString();
                Action = route.Values["action"].ToString();
                UserCode= HttpContext.Current.Session["UserCode"].Int64Ext();
                if (UserCode == null || UserCode==0)
                {
                    new RedirectToRouteResult(LogInUrl());
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public RouteValueDictionary ErrorUrl()
        {
            RouteValueDictionary tergateRoute = new RouteValueDictionary();
            tergateRoute.Add("controller","ErrorPage");
            tergateRoute.Add("action", "Error");
            return tergateRoute;
        }
        public RouteValueDictionary LogInUrl()
        {
            RouteValueDictionary tergateRoute = new RouteValueDictionary();
            tergateRoute.Add("controller", "LogIn");
            tergateRoute.Add("action", "SignIn");
            return tergateRoute;
        }
        public RouteValueDictionary DashBordUrl()
        {
            RouteValueDictionary tergateRoute = new RouteValueDictionary();
            tergateRoute.Add("controller", "LogIn");
            tergateRoute.Add("action", "SignIn");
            return tergateRoute;
        }
        private object ActionPermission(string controller,string action,Int64? usercode)
        {
            var menucode = _menudata.Menus().FirstOrDefault(e => e.Controller == controller && e.Action == action).MenuCode;
            var permission_obj = (usercode!=1)?_permission.Access_Permission(menucode: menucode, usercode: (Int64)usercode):
                _permission.Access_Permission_Admin(menucode: menucode, usercode: (Int64)usercode);
            if (controller == "LogIn")
            {
                return null;
            }
            return permission_obj;
        }
    }
}