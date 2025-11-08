using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using BGW.DAL;

namespace BGW.CAR_EXPENSE.WEB.Securities
{
    //[AttributeUsage(AttributeTargets.Class)]
    public class Authencationbgw : AuthorizeAttribute
    {
        private Int64? User_id { get; set; }
        public Authencationbgw()
        {
            this.User_id = HttpContext.Current.Session["UserCode"].Int64Ext();
        }
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            bool authorize = false;
            var token = User_id;//httpContext.Request.Headers.GetValues("authToken").FirstOrDefault();
            if (token != null)
            {                
                authorize= true;                
            }

            return authorize;
        }
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (!AuthorizeCore(filterContext.HttpContext))
            {
                RouteValueDictionary redirectTargetDiretory = new RouteValueDictionary();
                redirectTargetDiretory.Add("controller", "ErrorPage");
                redirectTargetDiretory.Add("action", "Error");
                filterContext.Result = new RedirectToRouteResult(redirectTargetDiretory);
            }
        }

        public bool IsValidToken(string authToken)
        {
            //validate Token here  
            string token = "abcd123xyz";
            if (authToken == token)
                return true;
            else
                return false;
        }
    }
}