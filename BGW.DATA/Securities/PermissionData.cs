using BGW.CAREXPENSE.MODEL.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Securities
{
    public class PermissionData
    {
        public ActionPermissionModel Permission_Obj(Int64 si)
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var obj = getWay.SingleObject(new ActionPermissionModel(), $"SI={si}");
                    getWay.CloseCon();
                    return obj;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }
        public ActionPermissionModel Access_Permission(Int64 menucode,Int64 usercode)
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var obj = getWay.SingleObject(new ActionPermissionModel(), $"RefActionCode={menucode} AND RefUserCode={usercode} AND IsAuthorize=1");
                    getWay.CloseCon();
                    return obj;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
           
        }
        public ActionPermissionModel Access_Permission_Admin(Int64 menucode, Int64 usercode)
        {
            using (var getWay = new GetWay())
            {
                try
                {
                    var permission_obj = new ActionPermissionModel();
                    getWay.OpenCon();
                    var obj = getWay.SingleObject(new MenusModel(), $"MenuCode={menucode}");
                    getWay.CloseCon();
                    permission_obj.IsAuthorize = true;
                    permission_obj.RefActionCode = obj.MenuCode;
                    permission_obj.RefUserCode = usercode;                  

                    
                    return permission_obj;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }
    }
}
