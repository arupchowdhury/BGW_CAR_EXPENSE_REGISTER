using BGW.CAREXPENSE.MODEL.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Reports.Interface
{
    public interface IReportsManager
    {
        void InsertReport(ReportsMenuModel menuModel,List<ReportChildModel> childModels);
        void UpdateReport(ReportsMenuModel menuModel, List<ReportChildModel> childModels);
        void DeleteReport(Int64 reportId);
    }
}
