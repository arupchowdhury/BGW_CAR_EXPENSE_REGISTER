using BGW.CAREXPENSE.MODEL.MasterData;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.MasterData
{
    public class CarInformationData
    {
        public object CarList()
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(QueryMasterData.Qr_Car_List());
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
        public CarsInformationModel CarObj(Int64? carCode)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new CarsInformationModel(),$"CarCode={carCode}");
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
        public CarsInformationModel CarObj(string carCode)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new CarsInformationModel(), $"CarCode={carCode.Int64Ext()}");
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
        public object cboCars()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.PopulateComboBox("SELECT CarCode,DisplayCode+'  -  '+CarName CarName FROM [MasterData].[CarsInformation] WHERE ServiceStatus=1", "CarCode", "CarName", "--select car--");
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
        public List<CarsInformationModel> Car_List()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObject(new CarsInformationModel());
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
