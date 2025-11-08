using BGW.CAREXPENSE.MODEL.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Configurations.Interface
{
    public interface IPeriodSettingsManager
    {
        void InertPeriod(PeriodSettingsModel period);
        void UpdatePeriod(PeriodSettingsModel period);
        void DeletePeriod(Int64 id);

    }
}
