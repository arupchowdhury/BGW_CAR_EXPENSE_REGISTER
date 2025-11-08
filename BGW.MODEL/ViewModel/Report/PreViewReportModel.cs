using BGW.CAREXPENSE.MODEL.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.ViewModel.Report
{
    public class PreViewReportModel:ReportChildModel
    {
        private string _ParmName;
        public new string ParmName
        {
            get { return _ParmName; }
            set { _ParmName = value; }
        }
        private string _ParmVal;
        public string ParmVal
        {
            get { return _ParmVal; }
            set { _ParmVal = value; }
        }
    }
}
