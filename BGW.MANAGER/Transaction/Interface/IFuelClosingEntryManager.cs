using BGW.CAREXPENSE.MODEL.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.Interface
{
    public interface IFuelClosingEntryManager
    {
        void InsertFuelClosingEntry(FuelClosingEntry model);
        void UpdateFuelClosingEntry(FuelClosingEntry model);
        void DeletFuelClosingEntry(Int64 ftransId);
    }
}
