using BGW.CAREXPENSE.DATA.Securities;
using BGW.CAREXPENSE.MODEL.Securities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Securities
{
    public class LogInController : Controller
    {
        private readonly LogInData _logIn;
        public LogInController()
        {
            this._logIn = new LogInData();
        }
        public ActionResult SignIn()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SignIn(LogInModel logIn)
        {
            try
            {
                TempData["ErrorMsg"] = null;
                var loginobj = _logIn.LogInObject(logIn.UserName, logIn.Password);
                if (loginobj == null)
                {
                    throw new Exception("Invalid user name or password");
                }
                Session["UserCode"] = loginobj.UserCode;
                Session["Fullname"] = loginobj.FullName;
                Session["UserName"] = loginobj.UserName;
                return RedirectToAction("DashBoard", "DashBoard");
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = ex.Message;
                return RedirectToAction("SignIn");               
            }
        }
        public ActionResult SignOut()
        {
            try
            {
                Session.Clear();
                return RedirectToAction("SignIn");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}