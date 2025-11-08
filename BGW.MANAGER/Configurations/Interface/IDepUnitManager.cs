using BGW.CAREXPENSE.DATA.MasterData;
using BGW.CAREXPENSE.MODEL.Configurations;
using BGW.CAREXPENSE.MODEL.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Configurations.Interface
{
    public interface IDepUnitManager
    {
        void InsertDepUnit(List<DepUnitsModel> deplist);
    }
}
