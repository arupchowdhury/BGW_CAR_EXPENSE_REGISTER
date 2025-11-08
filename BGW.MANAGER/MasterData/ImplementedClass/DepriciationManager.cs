using BGW.CAREXPENSE.DATA.MasterData;
using BGW.CAREXPENSE.MANAGER.MasterData.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.MasterData.ImplementedClass
{
    public class DepriciationManager : IDepriciationManager
    {
        public void DeleteDepriciation(long depId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var depobj = new DepriciationData().DepriciationObj(depId: depId);
                    if (depobj == null)
                    {
                        throw new Exception("This data does not exist in database.");
                    }
                    _getWay.BeginTran();
                    _getWay.DeleteObject(depobj, $"DepId={depId}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void InsertDepriciation(DepriciationModel depriciation)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    depriciation.DepId = _getWay.PrimaryKey("Depriciation").Int64Ext();
                    _getWay.SaveObject(depriciation);
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void UpdateDepriciation(DepriciationModel depriciation)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var depobj = new DepriciationData().DepriciationObj(depId: (Int64)depriciation.DepId);
                    if (depobj == null)
                    {
                        throw new Exception("This data does not exist in database.");
                    }
                    depriciation.AddedBy = depobj.AddedBy;
                    depriciation.AddedDate = depobj.AddedDate;
                    _getWay.BeginTran();
                    _getWay.UpdateObject(depriciation,$"DepId={depriciation.DepId}");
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
