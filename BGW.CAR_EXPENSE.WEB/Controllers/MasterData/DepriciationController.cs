using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.DATA.MasterData;
using BGW.CAREXPENSE.MANAGER.MasterData.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.MasterData.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.MasterData
{
    [Authorizationbgw]
    public class DepriciationController : Controller
    {
        private readonly IDepriciationManager _idepmanager;
        private readonly DepriciationData _depdata;
        private readonly DepUnitsData _depunitdata;
        private readonly CarInformationData _carinfodata;
        public DepriciationController()
        {
            this._idepmanager = new DepriciationManager();
            this._depdata = new DepriciationData();
            this._depunitdata = new DepUnitsData();
            this._carinfodata = new CarInformationData();
        }
        [Authencationbgw]
        public ActionResult DepriciationList()
        {
            return View();
        }
        [Authencationbgw]
        public ActionResult InsertDepriciation()
        {
            ViewBag.cboDepUnit = _depunitdata.cboDepUnits();
            ViewBag.cboCarlist = _carinfodata.cboCars();
            return View();
        }
        [Authencationbgw]
        public ActionResult UpdateDepriciation(Int64 id)
        {
            object model = _depdata.DepriciationObj(id);
            ViewBag.cboDepUnit = _depunitdata.cboDepUnits();
            ViewBag.cboCarlist = _carinfodata.cboCars();
            return View(model);
        }
        [Authencationbgw]
        public ActionResult DeleteDepriciation(Int64 id)
        {
            object model = _depdata.DepriciationObj(id);
            return View(model);
        }
        #region Post
        [HttpPost]
        [Authencationbgw]
        public JsonResult InsertDepriciation(DepriciationModel depmodel)
        {
            try
            {
                if (depmodel.DepId != null)
                {
                    throw new Exception("Depriciation id is system generated.");
                }
                depmodel.AddedBy = Session["UserCode"].Int64Ext();
                depmodel.AddedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _idepmanager.InsertDepriciation(depriciation: depmodel);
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
        [Authencationbgw]
        public JsonResult UpdateDepriciation(DepriciationModel depmodel)
        {
            try
            {
                if (depmodel.DepId == null)
                {
                    throw new Exception("This document is not updatable.");
                }
                depmodel.ModifiyedBy = Session["UserCode"].Int64Ext();
                depmodel.ModifiyedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _idepmanager.UpdateDepriciation(depriciation: depmodel);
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
        [Authencationbgw]
        public JsonResult DeleteDepriciation(DepriciationModel depmodel)
        {
            try
            {
                if (depmodel.DepId == null)
                {
                    throw new Exception("This document is not deletable.");
                }                
                if (ModelState.IsValid)
                {
                    _idepmanager.DeleteDepriciation(depId:(Int64)depmodel.DepId);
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