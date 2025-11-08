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
    public class MileageEntryController : Controller
    {
        private readonly IMileageEntryManager _imileageEntry;
        private readonly MileageEntryData _mileagedata;
        private readonly CarInformationData _cardata;
        public MileageEntryController()
        {
            this._imileageEntry = new MileageEntryManager();
            this._mileagedata = new MileageEntryData();
            this._cardata = new CarInformationData();
        }
        [Authencationbgw]
        public ActionResult MileageList()
        {
            return View();
        }
        [Authencationbgw]
        public ActionResult InsertMileage()
        {
            ViewBag.RefCar = _cardata.cboCars();
            return View();
        }
        [Authencationbgw]
        public ActionResult UpdateMileage(Int64 id)
        {
            object model = _mileagedata.MileageObj(id);
            ViewBag.RefCar = _cardata.cboCars();
            return View(model);
        }
        [Authencationbgw]
        public ActionResult DeleteMileage(Int64 id)
        {
            object model = _mileagedata.MileageObj(id);
            return View(model);
        }

        #region Post
        [HttpPost]
        [Authencationbgw]
        public JsonResult InsertMileage(MileageEntryModel model)
        {
            try
            {
                if (model.MTransId != null)
                {
                    throw new Exception("Transaction id is system generated");
                }
                model.AddedBy = 1;
                model.AddedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _imileageEntry.InsertMileageLogs(model);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid.");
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
        public JsonResult UpdateMileage(MileageEntryModel model)
        {
            try
            {
                if (model.MTransId == null)
                {
                    throw new Exception("This document is not updatable. Because transaction code is empty");
                }
                model.ModifiedBy = 1;
                model.ModifiedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _imileageEntry.UpdateMileageLogs(model);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid.");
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
        public JsonResult DeleteMileage(MileageEntryModel model)
        {
            try
            {
                if (model.MTransId == null)
                {
                    throw new Exception("This document is not deletable. Because transaction code is empty");
                }               
                if (ModelState.IsValid)
                {
                    _imileageEntry.DeleteMileageLogs((Int64)model.MTransId);
                    return Json(0);
                }
                else
                {
                    throw new Exception("Model state is not valid.");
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