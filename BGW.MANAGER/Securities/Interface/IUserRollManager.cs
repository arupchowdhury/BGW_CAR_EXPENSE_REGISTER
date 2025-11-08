using BGW.CAREXPENSE.MODEL.Securities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Securities.Interface
{
    public interface IUserRollManager
    {
        void InsertRollData(List<UserRollModel> userRolls);
    }
}
