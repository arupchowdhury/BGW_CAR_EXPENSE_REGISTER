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
    public class EntryTypeManager : IEntryTypeManager
    {
        public void Inert_EntryType_System(List<EntryTypeModel> entryTypes)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    var entrylist = new EntryTypeData().EntryTypes();
                    _getWay.BeginTran();
                    foreach(var model in entryTypes)
                    {
                        var obj = entrylist.FirstOrDefault(e => e.EntryTypeId == model.EntryTypeId);
                        if (obj == null)
                        {
                            _getWay.SaveObject(model);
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
