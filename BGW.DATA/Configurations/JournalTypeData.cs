using BGW.CAREXPENSE.MODEL.Configurations;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Configurations
{
    public class JournalTypeData
    {
        public object cboJournalType()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.PopulateComboBox(QueryConfigData.Qr_Cbo_Journal_Type(), "JtypeCode", "JtypeName", "--select journal type--");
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
        public List<JournalTypeModel> JournalTypes()
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObject(new JournalTypeModel());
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
