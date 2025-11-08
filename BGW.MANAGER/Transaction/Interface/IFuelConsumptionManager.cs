using BGW.CAREXPENSE.MODEL.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.Interface
{
    public interface IFuelConsumptionManager
    {
        void InsertFuelConsumption(FuelConsumptionModel model);
        void UpdateFuelConsumption(FuelConsumptionModel model);
        void DeletFuelConsumption(Int64 ftransId);
    }
}
