using BGW.CAREXPENSE.MODEL.Configurations;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Configurations
{
    public class ReportParmTypeData
    {
        public object cboRptParmtype()
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.PopulateComboBox(QueryConfigData.Qr_Report_Parm_Type(), "ParmTypeId", "ParmTypeName", "--select param type--");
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
        public bool CheckRptParmTypeObject(Int64 rptParmTypeId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    bool checkobj = false;
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new ReportParmTypeModel() , $"ParmTypeId={rptParmTypeId}");
                    _getWay.CloseCon();
                    if (res == null)
                    {
                        checkobj = true;
                    }
                    return checkobj;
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
