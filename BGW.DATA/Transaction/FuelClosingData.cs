using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Transaction
{
    public class FuelClosingData
    {
        public object FuelClosingEntryList()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(QueryTransData.Qr_Fuel_Closing_Entry_List());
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
        public FuelClosingEntry FuelConsumptionObject(Int64 ftransId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new FuelClosingEntry(), $"FtransId={ftransId}");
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
