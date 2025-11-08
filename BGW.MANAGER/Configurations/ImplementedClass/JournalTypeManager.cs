using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.MANAGER.Configurations.Interface;
using BGW.CAREXPENSE.MODEL.Configurations;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Configurations.ImplementedClass
{
    public class JournalTypeManager : IJournalTypeManager
    {
        public void System_Initialize_JournalType(List<JournalTypeModel> journalTypes)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    var newjTypes = new JournalTypeData().JournalTypes();
                    _getWay.BeginTran();
                    foreach(var item in journalTypes)
                    {
                        if (newjTypes.Find(e => e.JtypeCode == item.JtypeCode) == null)
                        {
                            _getWay.SaveObject(item);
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
