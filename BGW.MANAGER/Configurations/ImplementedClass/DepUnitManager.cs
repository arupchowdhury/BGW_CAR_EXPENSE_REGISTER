using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.MANAGER.Configurations.Interface;
using BGW.CAREXPENSE.MODEL.Configurations;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Configurations.ImplementedClass
{
    public class DepUnitManager : IDepUnitManager
    {
        public void InsertDepUnit(List<DepUnitsModel> deplist)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    var depUnitlist = new DepUnitsData().DepUnitList();
                    _getWay.BeginTran();
                    foreach(var model in deplist)
                    {
                        if (depUnitlist.FirstOrDefault(e => e.UnitID == model.UnitID) == null)
                        {
                            _getWay.SaveObject(model);
                        }                        
                    }
                    _getWay.CommitTran();
                    
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
    }
}
