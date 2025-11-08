using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MANAGER.Transaction.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.ImplementedClass
{
    public class MileageEntryManager : IMileageEntryManager
    {
        public void DeleteMileageLogs(long mtransId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var mileageobj = new MileageEntryData().MileageObj(mtransId);
                    if (mileageobj == null)
                    {
                        throw new Exception("This does not exist in database.");
                    }                    
                    _getWay.BeginTran();
                    _getWay.DeleteObject(mileageobj, $"MTransId={mtransId}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void InsertMileageLogs(MileageEntryModel mileageEntry)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    mileageEntry.MTransId = _getWay.PrimaryKey("Mileage").Int64Ext();
                    _getWay.SaveObject(mileageEntry);
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void UpdateMileageLogs(MileageEntryModel mileageEntry)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var mileageobj = new MileageEntryData().MileageObj((Int64)mileageEntry.MTransId);
                    if (mileageobj == null)
                    {
                        throw new Exception("This does not exist in database.");
                    }
                    mileageEntry.AddedBy = mileageobj.AddedBy;
                    mileageEntry.AddedDate = mileageobj.AddedDate;
                    _getWay.BeginTran();                    
                    _getWay.UpdateObject(mileageEntry,$"MTransId={mileageEntry.MTransId}");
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
