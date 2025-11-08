using BGW.CAREXPENSE.MANAGER.Securities.Interface;
using BGW.CAREXPENSE.MODEL.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Securities.ImplementedClass
{
    public class MenuManager : IMenuManager
    {
        public List<MenusModel> Menus(long moduleId)
        {
            using (GetWay _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var menulist = _getWay.CollectionObject(new MenusModel()).Where(e => e.Visibility == true && e.RefModuleCone==moduleId).ToList();
                    _getWay.CloseCon();
                    return menulist;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }

        public List<ModulesModel> Modules()
        {
            using (GetWay _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var moduleList = _getWay.CollectionObject(new ModulesModel()).Where(e => e.Visibility == true).ToList();
                    _getWay.CloseCon();
                    return moduleList;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }
    }
}
