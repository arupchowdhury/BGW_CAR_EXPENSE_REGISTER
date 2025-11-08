using BGW.CAREXPENSE.MODEL.Configurations;
using BGW.CAREXPENSE.MODEL.ViewModel.UtilityCl;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Configurations
{
    public class PeriodSettingsData
    {
        public object Periods()
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(QueryConfigData.Qr_Period_list());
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
        public PeriodSettingsModel PeriodObj(Int64? id)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new PeriodSettingsModel(),$"Id={id}");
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
        public PeriodSettingsModel Periodbydate(string date)
        {
            var date1 = Convert.ToDateTime(date).ToString(StaticInfo.DBDateFormat);
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new PeriodSettingsModel(), $"'{date1}' BETWEEN FromDate AND ToDate");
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
        public object TodateAndDaysNo(string date)
        {
            var date1 = Convert.ToDateTime(date).ToString(StaticInfo.DBDateFormat);
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(QueryConfigData.Qr_Todate_DaysNo(date:date1));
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
        public Utility_1 Get_EndDate_DaysNo(string date)
        {
            var date1 = Convert.ToDateTime(date).ToString(StaticInfo.DBDateFormat);
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObjectClassMapp(new Utility_1(), QueryConfigData.Qr_Todate_DaysNo(date: date1));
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

    }
}
