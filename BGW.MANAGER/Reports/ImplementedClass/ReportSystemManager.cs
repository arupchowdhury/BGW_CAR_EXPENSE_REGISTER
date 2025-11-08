using BGW.CAREXPENSE.MANAGER.Reports.Interface;
using BGW.CAREXPENSE.MODEL.Reports;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Reports.ImplementedClass
{
    public class ReportSystemManager : IReportSystemManager
    {
        public void Sys_Insert_Report_Menu(List<ReportsMenuModel> reportsMenus)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    foreach(var rptmenu in reportsMenus)
                    {
                        var res = _getWay.SingleObject(new ReportsMenuModel(), $"ReportID={rptmenu.ReportID}");
                        if (res == null)
                        {
                            _getWay.SaveObject(rptmenu);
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

        public void Sys_Insert_Report_Module(List<ReportsModuleModel> reportsModules)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    foreach (var rptmod in reportsModules)
                    {
                        var res = _getWay.SingleObject(new ReportsMenuModel(), $"ModuleID={rptmod.ModuleID}");
                        if (res == null)
                        {
                            _getWay.SaveObject(rptmod);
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
