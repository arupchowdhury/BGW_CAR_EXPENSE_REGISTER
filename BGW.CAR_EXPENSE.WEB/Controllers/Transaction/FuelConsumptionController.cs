using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.MasterData;
using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MANAGER.Transaction.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Transaction.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Transaction
{
    [Authorizationbgw]
    public class FuelConsumptionController : Controller
    {
        private readonly IFuelConsumptionManager _ifuelconsuption;
        private readonly CarInformationData _cardata;
        private readonly FuelConsumptionData _fuelconsumptiondata;
        public FuelConsumptionController()
        {
            this._ifuelconsuption = new FuelConsumptionManager();
            this._cardata = new CarInformationData();
            this._fuelconsumptiondata = new FuelConsumptionData();
        }
        [Authencationbgw]
        public ActionResult FCList()
        {
            return View();
        }
        [Authencationbgw]
        public ActionResult InsertFC()
        {
            ViewBag.RefCar = _cardata.cboCars();
            return View();
        }
        [Authencationbgw]
        public ActionResult UpdateFC(Int64 id)
        {
            ViewBag.RefCar = _cardata.cboCars();
            object model = _fuelconsumptiondata.FuelConsumptionObject(id);
            return View(model);
        }
        [Authencationbgw]
        public ActionResult DeleteFC(Int64 id)
        {
            object model = _fuelconsumptiondata.FuelConsumptionObject(id);
            return View(model);
        }
        #region Post
        [HttpPost]
        [Authencationbgw]
        public JsonResult InsertFC(FuelConsumptionModel model)
        {
            try
            {
                if (model.FtransId != null)
                {
                    throw new Exception("Transatin code is generated autometically.");
                }
                model.AddedBy = 1;
                model.AddedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _ifuelconsuption.InsertFuelConsumption(model);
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
        public JsonResult UpdateFC(FuelConsumptionModel model)
        {
            try
            {
                if (model.FtransId == null)
                {
                    throw new Exception("This document is not updatable.");
                }
                model.ModifiedBy = 1;
                model.ModifiedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _ifuelconsuption.UpdateFuelConsumption(model);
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
        public JsonResult DeleteFC(FuelConsumptionModel model)
        {
            try
            {
                if (model.FtransId == null)
                {
                    throw new Exception("This document is not updatable.");
                }                
                if (ModelState.IsValid)
                {
                    _ifuelconsuption.DeletFuelConsumption((Int64)model.FtransId);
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