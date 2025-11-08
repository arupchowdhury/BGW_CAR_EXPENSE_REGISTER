using BGW.CAREXPENSE.MODEL.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Configurations.Interface
{
    public interface IJournalTypeManager
    {
        void System_Initialize_JournalType(List<JournalTypeModel> journalTypes);
    }
}
