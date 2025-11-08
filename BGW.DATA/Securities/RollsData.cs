using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Securities
{
    public class RollsData
    {
        public object cboRolls()
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.PopulateComboBox(QuerySecurities.Qr_Roll_Cbo(), "RollId", "RollName", "--select roll--");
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
