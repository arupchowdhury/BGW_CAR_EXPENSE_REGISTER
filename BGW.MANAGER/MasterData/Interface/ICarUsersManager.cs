using BGW.CAREXPENSE.MODEL.MasterData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.MasterData.Interface
{
    public interface ICarUsersManager
    {        
        void InsertCUser(CarUsersModel carUsers);
        void UpdateCUser(CarUsersModel carUsers);
        void DeleteCUser(Int64? userCode);
    }
}
