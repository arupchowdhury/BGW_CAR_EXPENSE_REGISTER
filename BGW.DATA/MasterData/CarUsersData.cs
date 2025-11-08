using BGW.CAREXPENSE.MODEL.MasterData;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.MasterData
{
    public class CarUsersData
    {
        public object CarUserList()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var query = $"SELECT UserCode,CUserName,Designation,T1.Designatin DesignationName,T2.Division FROM MasterData.CarsUser T0," +
                        $"Configs.tblDesignation T1,Configs.tblDivision T2 " +
                        $"WHERE T0.Designation = T1.Code AND T0.Division = T2.DCode";
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(query);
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
        public CarUsersModel CarUserObj(Int64? userCode)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new CarUsersModel(), $"UserCode={userCode}");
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
        public object cboCarUsers()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.PopulateComboBox(QueryMasterData.Qr_cbo_Car_List(), "UserCode", "CUserName", "--select user--");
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
