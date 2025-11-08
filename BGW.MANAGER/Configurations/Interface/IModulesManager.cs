using BGW.CAREXPENSE.MODEL.Securities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Configurations.Interface
{
    public interface IModulesManager
    {
        void UpdateModules(List<ModulesModel> modules);
    }
}
