using BGW.CAREXPENSE.DATA.Reports;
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
    public class ReportsManager : IReportsManager
    {
        public void DeleteReport(long reportId)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    var reportMenuobj = new ReportData().ReportMenuObj(reportId: reportId.ToString());
                    var reportChiels = new ReportData().RptParmList(reportId: reportId.ToString());
                    if (reportMenuobj == null)
                    {
                        throw new Exception("This report does not exist in database");
                    }
                    _getWay.BeginTran();
                    _getWay.DeleteObject(reportMenuobj, $"ReportID={reportId}");
                    if (reportChiels != null)
                    {
                        foreach(var rptchild in reportChiels)
                        {
                            _getWay.DeleteObject(rptchild, $"ParmID={rptchild.ParmID}");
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

        public void InsertReport(ReportsMenuModel menuModel, List<ReportChildModel> childModels)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    menuModel.ReportID = _getWay.PrimaryKey("ReportMenu").Int64Ext();
                    _getWay.SaveObject(menuModel);
                    if (childModels != null)
                    {
                        foreach (var child in childModels)
                        {
                            child.ParmID = _getWay.PrimaryKey("ReportParm").Int64Ext();
                            child.ReportID = menuModel.ReportID;
                            _getWay.SaveObject(child);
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

        public void UpdateReport(ReportsMenuModel menuModel, List<ReportChildModel> childModels)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    _getWay.UpdateObject(menuModel, $"ReportID={menuModel.ReportID}");
                    if (childModels != null)
                    {
                        foreach (var child in childModels)
                        {
                            if (child.ParmID == null)
                            {
                                child.ParmID = _getWay.PrimaryKey("ReportParm").Int64Ext();
                                child.ReportID = menuModel.ReportID;
                                _getWay.SaveObject(child);
                            }
                            else
                            {
                                _getWay.UpdateObject(child, $"ParmID={child.ParmID}");
                            }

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
