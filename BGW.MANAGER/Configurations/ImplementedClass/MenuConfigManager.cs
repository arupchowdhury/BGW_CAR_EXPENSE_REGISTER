using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.MANAGER.Configurations.Interface;
using BGW.CAREXPENSE.MODEL.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Configurations.ImplementedClass
{
    public class MenuConfigManager : IModulesManager, IMenusManager
    {
        public void UpdateMenus(List<MenusModel> menus)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    var newmenus = new MenuConfigData().Menus();
                    _getWay.BeginTran();
                    foreach(var item in menus)
                    {
                        var menusobj = newmenus.Find(e => e.MenuCode == item.MenuCode);
                        if (menusobj == null)
                        {
                            _getWay.SaveObject(item);
                        }
                        else
                        {
                            menusobj.MenuName = item.MenuName;
                            menusobj.DisplayName = item.DisplayName;
                            menusobj.ParentCode = item.ParentCode;
                            menusobj.RefModuleCone = item.RefModuleCone;
                            menusobj.InActive = item.InActive;
                            menusobj.Visibility = item.Visibility;
                            menusobj.Action = item.Action;
                            menusobj.Controller = item.Controller;
                            _getWay.UpdateObject(menusobj, $"MenuCode={menusobj.MenuCode}");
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
        public void UpdateModules(List<ModulesModel> modules)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    var newmodules = new MenuConfigData().Moduels();
                    _getWay.BeginTran();
                    foreach(var item in modules)
                    {
                        if (newmodules.Find(e => e.ModuleCode == item.ModuleCode) == null)
                        {
                            _getWay.SaveObject(item);
                        }
                        else
                        {                            
                            _getWay.UpdateObject(item, $"ModuleCode={item.ModuleCode}");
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
