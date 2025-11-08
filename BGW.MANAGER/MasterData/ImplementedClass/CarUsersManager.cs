using BGW.CAREXPENSE.DATA.MasterData;
using BGW.CAREXPENSE.MANAGER.MasterData.Interface;
using BGW.CAREXPENSE.MODEL.MasterData;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.MasterData.ImplementedClass
{
    public class CarUsersManager : ICarUsersManager
    {
        public void DeleteCUser(long? userCode)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var carlist = new CarInformationData().Car_List().FindAll(e=>e.RefCUserCode==userCode);
                    if (carlist.Count > 0)
                    {
                        throw new Exception("This user cannot be deleted. This user is already tagged with cars'.");
                    }
                    if (userCode == null)
                    {
                        throw new Exception("User code is null.");
                    }
                    var caruserobj = new CarUsersData().CarUserObj(userCode);
                    if (caruserobj == null)
                    {
                        throw new Exception("This record doesn't exists in database.");
                    }                    
                    _getWay.BeginTran();
                    _getWay.DeleteObject(caruserobj, $"UserCode={userCode}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void InsertCUser(CarUsersModel carUsers)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    if (carUsers.UserCode != null)
                    {
                        throw new Exception("User code is automatically generated. So please don't try to pass any use code manually.");
                    }
                    _getWay.BeginTran();
                    carUsers.UserCode = _getWay.PrimaryKey("CarUser").Int64Ext();
                    _getWay.SaveObject(carUsers);
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void UpdateCUser(CarUsersModel carUsers)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    if (carUsers.UserCode == null)
                    {
                        throw new Exception("User code is null.");
                    }
                    var caruserobj = new CarUsersData().CarUserObj(carUsers.UserCode);
                    if (caruserobj == null)
                    {
                        throw new Exception("This record doesn't exists in database.");
                    }
                    carUsers.AddedBy = caruserobj.AddedBy;
                    carUsers.AddedDate = caruserobj.AddedDate;
                    _getWay.BeginTran();                    
                    _getWay.UpdateObject(carUsers,$"UserCode={carUsers.UserCode}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
    }
}
