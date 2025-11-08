using BGW.CAREXPENSE.DATA.Securities;
using BGW.CAREXPENSE.MANAGER.Securities.Interface;
using BGW.CAREXPENSE.MODEL.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Securities.ImplementedClass
{
    public class PermissionManager : IPermissionManager
    {
        public void Update(ActionPermissionModel permission)
        {
            ActionPermissionModel permission_obj = null;
            try {
                if (permission.SI != null)
                {
                    permission_obj = new PermissionData().Permission_Obj((Int64)permission.SI);
                } 
            }
            catch(Exception ex)
            {
                throw ex;
            }
            using(var getWay=new GetWay())
            {               
                try
                {
                    getWay.BeginTran();
                    if (permission.SI == null)
                    {
                        permission.SI = getWay.PrimaryKey("Permission").Int64Ext();
                        getWay.SaveObject(permission);
                    }
                    else
                    {
                        permission.AddedBy = permission_obj.AddedBy;
                        permission.AddedDate = permission_obj.AddedDate;
                        getWay.UpdateObject(permission, $"SI={permission.SI}");
                    }
                    getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    getWay.RollBack();
                    throw ex;
                }
            }
        }
    }
}
