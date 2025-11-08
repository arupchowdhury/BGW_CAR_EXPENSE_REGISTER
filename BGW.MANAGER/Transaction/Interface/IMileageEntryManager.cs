using BGW.CAREXPENSE.MODEL.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.Interface
{
    public interface IMileageEntryManager
    {
        void InsertMileageLogs(MileageEntryModel mileageEntry);
        void UpdateMileageLogs(MileageEntryModel mileageEntry);
        void DeleteMileageLogs(Int64 mtransId);
    }
}
