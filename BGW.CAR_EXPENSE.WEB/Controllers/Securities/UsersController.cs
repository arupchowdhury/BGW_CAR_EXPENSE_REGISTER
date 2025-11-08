using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.Securities;
using BGW.CAREXPENSE.MANAGER.Securities.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Securities.Interface;
using BGW.CAREXPENSE.MODEL.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Securities
{
    [Authencationbgw]
    public class UsersController : Controller
    {
        private readonly IUsersManager _iusers;
        private readonly UsersData _usersdata;
        private readonly RollsData _rollsdata;
        public UsersController()
        {
            this._iusers = new UsersManager();
            this._usersdata = new UsersData();
            this._rollsdata = new RollsData();
        }
        [Authorizationbgw]
        public ActionResult UserList()
        {
            return View();
        }
        [Authorizationbgw]
        public ActionResult InsertUser()
        {
            ViewBag.cboRolls = _rollsdata.cboRolls();
            return View();
        }
        [Authorizationbgw]
        public ActionResult UpdateUser(Int64 id)
        {
            ViewBag.cboRolls = _rollsdata.cboRolls();
            object model = _usersdata.UsersObject(id);
            return View(model);
        }
        [Authorizationbgw]
        public ActionResult DeleteUser(Int64 id)
        {
            object model = _usersdata.UsersObject(id);
            return View(model);
        }

        #region Post
        [Authorizationbgw]
        [HttpPost]
        public JsonResult InsertUser(UsersModel model)
        {
            try
            {
                if (model.UserCode != null)
                {
                    throw new Exception("User id is system generated. You are not authorized to provide user id.");
                }
                model.AddedBy = Session["UserCode"].Int64Ext();
                model.AddedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iusers.InsertUser(model);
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
        [Authorizationbgw]
        public JsonResult UpdateUser(UsersModel model)
        {
            try
            {
                if (model.UserCode == null)
                {
                    throw new Exception("This document is not updatable. Please contact your administrator.");
                }
                model.ModifiedBy = Session["UserCode"].Int64Ext();
                model.ModifiedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iusers.UpdateUser(model);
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
        [Authorizationbgw]
        public JsonResult DeleteUser(UsersModel model)
        {
            try
            {
                if (model.UserCode == null)
                {
                    throw new Exception("This document is not deletable. Please contact your administrator.");
                }                
                if (ModelState.IsValid)
                {
                    _iusers.DeleteUser((Int64)model.UserCode);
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
        #endregion
    }
}