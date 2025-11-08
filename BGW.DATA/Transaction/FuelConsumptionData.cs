using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Transaction
{
    public class FuelConsumptionData
    {
        public object FuelConsumptionList()
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(QueryTransData.Qr_Fuel_Consumption_List());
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
        public FuelConsumptionModel FuelConsumptionObject(Int64 ftransId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new FuelConsumptionModel(),$"FtransId={ftransId}");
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
