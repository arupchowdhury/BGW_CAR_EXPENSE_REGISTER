using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Transaction
{
    public class YearlyDepriciationData
    {
        public object YearlyDepriciations()
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(QueryTransData.Qr_Yearly_Manual_Depereciation_List());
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
        public object YearlyDepriciationProcess(string postdate,string period)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    object newdate = Convert.ToDateTime(postdate).ToString(StaticInfo.DBDateFormat);
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray($"[System_Procedure].[Yearly_depreciation_process] '{newdate}',{period}");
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
        public YearlyDepriciationModel YeralyDepObj(string ydepId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {                    
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new YearlyDepriciationModel(),$"YdepId={ydepId.Int64Ext()}");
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
        public object CalculateYearlyDepManual(string carCode, string postingDate, string openingVal, string openingDep)
        {
            Int64 _carCode = carCode.Int64Ext();
            var _postingDate = Convert.ToDateTime(postingDate).ToString(StaticInfo.DBDateFormat);
            var _openingVal = openingVal.DecimalExt();
            var _openingDep = openingDep.DecimalExt();

            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray($"[System_Procedure].[Yearly_depreciation_process_Manual] {_carCode},'{_postingDate}',{_openingVal},'{_openingDep}'");
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex) 
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
;        }
    }
}
