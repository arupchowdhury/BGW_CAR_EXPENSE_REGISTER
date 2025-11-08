using BGW.CAR_EXPENSE.WEB.Securities;
using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.MANAGER.Configurations.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Configurations.Interface;
using BGW.CAREXPENSE.MODEL.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace BGW.CAR_EXPENSE.WEB.Controllers.Configurations
{
    [Authorizationbgw]
    public class PeriodSettingsController : Controller
    {
        private readonly IPeriodSettingsManager _iperiod;
        private readonly PeriodSettingsData _perioddata;
        public PeriodSettingsController()
        {
            this._iperiod = new PeriodSettingsManager();
            this._perioddata = new PeriodSettingsData();
        }
        [Authencationbgw]
        public ActionResult Period()
        {
            return View();
        }
        [Authencationbgw]
        public ActionResult InsertPeriod()
        {
            return View();
        }
        [Authencationbgw]
        public ActionResult UpdatePeriod(Int64 id)
        {
            object model = _perioddata.PeriodObj(id);
            return View(model);
        }
        [Authencationbgw]
        public ActionResult DeletePeriod(Int64 id)
        {
            object model = _perioddata.PeriodObj(id);
            return View(model);
        }

        #region Post
        [HttpPost]
        [Authencationbgw]
        public JsonResult InsertPeriod(PeriodSettingsModel period)
        {
            try
            {
                if (period.Id != null)
                {
                    throw new Exception("Id is generated autometically.");
                }
                period.AddedBy = 1;
                period.AddedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iperiod.InertPeriod(period);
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
        public JsonResult UpdatePeriod(PeriodSettingsModel period)
        {
            try
            {
                if (period.Id == null)
                {
                    throw new Exception("You cant not update this document. Id is missing.");
                }
                period.ModifiedBy = 1;
                period.ModifiedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iperiod.UpdatePeriod(period);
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
        public JsonResult DeletePeriod(PeriodSettingsModel period)
        {
            try
            {
                if (period.Id == null)
                {
                    throw new Exception("You cant not delete this document. Id is missing.");
                }
                period.ModifiedBy = 1;
                period.ModifiedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _iperiod.DeletePeriod((Int64)period.Id);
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