using BGW.CAREXPENSE.MODEL.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Configurations.Interface
{
    public interface IEnxpenseHeadManager
    {        
        void InsertExHead(ExpenseHeadModel headModel);
        void UpdateExHead(ExpenseHeadModel headModel);
        void DeleteExHead(Int64? headId);
    }
}
