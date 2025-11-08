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
    public class UsersManager : IUsersManager, IUserRollManager
    {
        public void DeleteUser(long userCode)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    var userobj = new UsersData().UsersObject(userCode: userCode);
                    if (userobj == null)
                    {
                        throw new Exception("This record does not exist in database.");
                    }                    
                    _getWay.BeginTran();
                    _getWay.DeleteObject(userobj, $"UserCode={userCode}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }     

        public void InsertUser(UsersModel user)
        {
            using (var _getWay = new GetWay())
            {
                try
                { 
                    _getWay.BeginTran();
                    user.UserCode = _getWay.PrimaryKey("Users").Int64Ext();
                    _getWay.SaveObject(user);
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void UpdateUser(UsersModel user)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var userobj = new UsersData().UsersObject(userCode: (Int64)user.UserCode);
                    if (userobj == null)
                    {
                        throw new Exception("This record does not exist in database.");
                    }
                    user.AddedBy = userobj.AddedBy;
                    user.AddedDate = userobj.AddedDate;
                    _getWay.BeginTran();
                    _getWay.UpdateObject(user, $"UserCode={user.UserCode}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void InsertRollData(List<UserRollModel> userRolls)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    var rolls = new UsersData().Rolls();
                    _getWay.BeginTran();
                    foreach(var item in userRolls)
                    {
                        if (rolls.Find(e => e.RollId == item.RollId) == null)
                        {
                            _getWay.SaveObject(item);
                        }
                    }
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
