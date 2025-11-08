using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.DATA.MasterData;
using BGW.CAREXPENSE.MANAGER.MasterData.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.MasterData.Interface;
using BGW.CAREXPENSE.MODEL.MasterData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.MasterData
{
    [Authorizationbgw]
    public class CarUsersController : Controller
    {
        private readonly ICarUsersManager _iusersManager;
        private readonly DesignationData _designation;
        private readonly CarUsersData _usersData;
        private readonly DivisionData _division;
        public CarUsersController()
        {
            this._iusersManager = new CarUsersManager();
            this._designation = new DesignationData();
            this._usersData = new CarUsersData();
            this._division = new DivisionData();
        }
        [Authencationbgw]
        public ActionResult CrUsers()
        {            
            return View();
        }
        [Authencationbgw]
        public ActionResult InsertCrUser()
        {
            ViewBag.cboDesignation = _designation.cboDesignation();
            ViewBag.cboDivision = _division.cboDivision();
            return View();
        }
        [Authencationbgw]
        public ActionResult UpdateCrUser(Int64 id)
        {
            ViewBag.cboDesignation = _designation.cboDesignation();
            ViewBag.cboDivision = _division.cboDivision();
            object usermodel = _usersData.CarUserObj(id);
            return View(usermodel);
        }
        [Authencationbgw]
        public ActionResult DeleteCrUser(Int64 id)
        {
            object model = _usersData.CarUserObj(id);
            return View(model);
        }
        #region Post
        [HttpPost]
        [Authencationbgw]
        public JsonResult InsertCrUser(CarUsersModel carUsers)
        {
            try
            {
                carUsers.AddedBy = 1;
                carUsers.AddedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iusersManager.InsertCUser(carUsers: carUsers);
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
                throw;
            }
        }

        [HttpPost]
        [Authencationbgw]
        public JsonResult UpdateCrUser(CarUsersModel carUsers)
        {
            try
            {
                carUsers.ModifiedBy = 1;
                carUsers.ModifiedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iusersManager.UpdateCUser(carUsers: carUsers);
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
                throw;
            }
        }

        [HttpPost]
        [Authencationbgw]
        public JsonResult DeleteCrUser(CarUsersModel carUsers)
        {
            try
            {                
                if (ModelState.IsValid)
                {
                    _iusersManager.DeleteCUser(carUsers.UserCode);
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
                throw;
            }
        }
        #endregion
    }
}