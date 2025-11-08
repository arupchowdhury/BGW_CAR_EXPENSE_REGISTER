using BGW.CAREXPENSE.DATA.Securities;
using BGW.CAREXPENSE.MANAGER.Securities.Interface;
using BGW.CAREXPENSE.MODEL.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Securities.ImplementedClass
{
    public class SignetureTableManager : ISignetureTableManager
    {
        public void UpdateSignetureTable(List<SignetureTableModel> models)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    var newSignetures = new tblSignetureData().SignetureTableList();
                    _getWay.BeginTran();
                    foreach(var item in models)
                    {
                        if (newSignetures.Find(e => e.SignetureID == item.SignetureID) == null)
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
