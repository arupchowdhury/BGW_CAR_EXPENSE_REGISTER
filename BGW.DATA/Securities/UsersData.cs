using BGW.CAREXPENSE.MODEL.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Securities
{
    public class UsersData
    {
        public object Users()
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(QuerySecurities.Qr_User_List());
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
        public UsersModel UsersObject(Int64 userCode)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new UsersModel(),$"UserCode={userCode}");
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
        public bool CheckAdminUser(Int64 userCode)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    bool status = false;
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new UsersModel(), $"UserCode={userCode}");
                    _getWay.CloseCon();
                    if (res == null)
                    {
                        status = true;                        
                    }
                    return status;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }
        public List<UserRollModel> Rolls()
        {
            using (var _getWay = new GetWay()) 
            {
                try
                {
                    _getWay.OpenCon();
                    var rolllist = _getWay.CollectionObject(new UserRollModel());
                    _getWay.CloseCon();
                    return rolllist;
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
