using BGW.CAREXPENSE.MODEL.MasterData;
using BGW.CAREXPENSE.MODEL.Securities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Securities.Interface
{
    public interface IUsersManager
    {
        void InsertUser(UsersModel user);
        void UpdateUser(UsersModel user);
        void DeleteUser(Int64 userCode);
    }
}
