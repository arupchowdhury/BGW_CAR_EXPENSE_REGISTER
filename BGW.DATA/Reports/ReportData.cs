using BGW.CAREXPENSE.MODEL.Reports;
using BGW.CAREXPENSE.MODEL.ViewModel.Report;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Reports
{
    public class ReportData
    {
        public object ReportList()
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(QueryReportList.Qr_Report_List());
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }        
        public object cboReportModule()
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.PopulateComboBox(QueryReportList.Qr_Report_Module_cbo(), "ModuleId", "DisplayName", "--select module--");
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }
        public object cboReportMenu(string moduleId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.PopulateComboBox(QueryReportList.Qr_Report_Menu_cbo((moduleId=="")?0:moduleId.Int64Ext()), "ReportId", "DisplayName", "--select menu--");
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }
        public ReportsMenuModel ReportMenuObj(string reportId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new ReportsMenuModel(),$"ReportId={reportId.Int64Ext()}");
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }
        public List<ReportChildModel> RptParmList(string reportId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObject(new ReportChildModel()).FindAll(e=>e.ReportID==reportId.Int64Ext());
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }
        public object ReportParmList(string reportId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObjClassMapp(new PreViewReportModel(),QueryReportList.Qr_Report_Parm_List(reportId:reportId.Int64Ext()));
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }

        public List<ReportsModuleModel> RptModules()
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObject(new ReportsModuleModel());
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
            
        }
        public List<ReportsMenuModel> RptMenus()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObject(new ReportsMenuModel());
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }

        }
        public string RptParmListTable(string sqlQry)
        {            
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var html = _getWay.HtmlTableUI(sqlQry);
                    _getWay.CloseCon();
                    return html;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }
    }
}
