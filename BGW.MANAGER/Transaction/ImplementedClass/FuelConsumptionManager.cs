using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MANAGER.Transaction.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.ImplementedClass
{
    public class FuelConsumptionManager : IFuelConsumptionManager, IFuelClosingEntryManager
    {
        #region Fuel Closing Entry
        public void DeletFuelClosingEntry(long ftransId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var fuelobject = new FuelClosingData().FuelConsumptionObject(ftransId);
                    if (fuelobject == null)
                    {
                        throw new Exception("This record does not exist in database.");
                    }
                    _getWay.BeginTran();
                    _getWay.DeleteObject(fuelobject, $"FtransId={ftransId}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
        public void InsertFuelClosingEntry(FuelClosingEntry model)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    model.FtransId = _getWay.PrimaryKey("Fuel").Int64Ext();
                    _getWay.SaveObject(model);
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
        public void UpdateFuelClosingEntry(FuelClosingEntry model)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var fuelobject = new FuelClosingData().FuelConsumptionObject((Int64)model.FtransId);
                    if (fuelobject == null)
                    {
                        throw new Exception("This record does not exist in database.");
                    }
                    model.AddedBy = fuelobject.AddedBy;
                    model.AddedDate = fuelobject.AddedDate;
                    _getWay.BeginTran();
                    _getWay.UpdateObject(model, $"FtransId={model.FtransId}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
        #endregion

        #region Fuel Consuption
        public void DeletFuelConsumption(long ftransId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var fuelobject = new FuelConsumptionData().FuelConsumptionObject(ftransId);
                    if (fuelobject == null)
                    {
                        throw new Exception("This record does not exist in database.");
                    }
                    _getWay.BeginTran();
                    _getWay.DeleteObject(fuelobject, $"FtransId={ftransId}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
        public void InsertFuelConsumption(FuelConsumptionModel model)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    model.FtransId = _getWay.PrimaryKey("Fuel").Int64Ext();
                    _getWay.SaveObject(model);
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
        public void UpdateFuelConsumption(FuelConsumptionModel model)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var fuelobject = new FuelConsumptionData().FuelConsumptionObject((Int64)model.FtransId);
                    if (fuelobject == null)
                    {
                        throw new Exception("This record does not exist in database.");
                    }
                    model.AddedBy = fuelobject.AddedBy;
                    model.AddedDate = fuelobject.AddedDate;
                    _getWay.BeginTran();
                    _getWay.UpdateObject(model, $"FtransId={model.FtransId}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
        #endregion

    }
}
