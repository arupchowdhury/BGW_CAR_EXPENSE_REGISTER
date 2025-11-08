using BGW.CAREXPENSE.MODEL.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Reports.Interface
{
    public interface IReportSystemManager
    {
        void Sys_Insert_Report_Module(List<ReportsModuleModel> reportsModules);
        void Sys_Insert_Report_Menu(List<ReportsMenuModel> reportsMenus);
    }
}
