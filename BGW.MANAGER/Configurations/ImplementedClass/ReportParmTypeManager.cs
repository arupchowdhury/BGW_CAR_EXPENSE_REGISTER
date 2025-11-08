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
    public class ReportParmTypeManager : IReportParmTypeManager
    {
        public void InsertRptParmType(List<ReportParmTypeModel> reportParms)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    foreach(var parm in reportParms)
                    {
                        var parmobj = _getWay.SingleObject(new ReportParmTypeModel(), $"ParmTypeId={parm.ParmTypeId}");
                        if (parmobj == null)
                        {
                            _getWay.SaveObject(parm);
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
