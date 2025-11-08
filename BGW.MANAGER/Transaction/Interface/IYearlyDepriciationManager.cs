using BGW.CAREXPENSE.MODEL.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.Interface
{
    public interface IYearlyDepriciationManager
    {
        void UpdateYearlyDepriciation(List<YearlyDepriciationModel> yearlyDepriciations,Int64 usercode);
        void InsertManualDep(YearlyDepriciationModel yearlyDepriciation);
        void UpdateManualDep(YearlyDepriciationModel yearlyDepriciation);
        void DeleteManualDep(Int64 ydepId);
    }
}
