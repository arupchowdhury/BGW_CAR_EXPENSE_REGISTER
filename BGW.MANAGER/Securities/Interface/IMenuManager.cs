using BGW.CAREXPENSE.MODEL.Securities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Securities.Interface
{
    public interface IMenuManager
    {
        List<ModulesModel> Modules();
        List<MenusModel> Menus(Int64 moduleId);
    }
}
