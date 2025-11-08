using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.MANAGER.Configurations.Interface;
using BGW.CAREXPENSE.MODEL.Configurations;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Configurations.ImplementedClass
{
    public class PeriodSettingsManager : IPeriodSettingsManager
    {
        public void DeletePeriod(long id)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var periodObj = new PeriodSettingsData().PeriodObj(id);
                    if (periodObj == null)
                    {
                        throw new Exception("This record does not exists in database");
                    }
                    _getWay.BeginTran();
                    _getWay.DeleteObject(periodObj, $"Id={id}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void InertPeriod(PeriodSettingsModel period)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    period.Id = _getWay.PrimaryKey("Period").Int64Ext();
                    _getWay.SaveObject(period);
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void UpdatePeriod(PeriodSettingsModel period)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var periodObj = new PeriodSettingsData().PeriodObj(period.Id);
                    if (periodObj == null)
                    {
                        throw new Exception("This record does not exists in database");
                    }
                    _getWay.BeginTran();                    
                    _getWay.UpdateObject(period,$"Id={period.Id}");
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
