using BGW.CAREXPENSE.MODEL.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.MasterData.Interface
{
    public interface IDepriciationManager
    {
        void InsertDepriciation(DepriciationModel depriciation);
        void UpdateDepriciation(DepriciationModel depriciation);
        void DeleteDepriciation(Int64 depId);
    }
}
