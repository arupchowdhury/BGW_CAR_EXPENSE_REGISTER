using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.DATA.Transaction;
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
    public class EnxpenseHeadManager : IEnxpenseHeadManager
    {
        public void DeleteExHead(long? headId)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    var expenseTrans = new ExpenseData().ExpenseListAll().FindAll(e=>e.RefExpenseCode==headId);
                    if (expenseTrans.Count > 0)
                    {
                        throw new Exception("This expense cannot be deleted. Transaction exists for this head.");
                    }
                    var exheadObj = new EnxpenseHeadData().ExHeadObj(headId);
                    if (exheadObj == null)
                    {
                        throw new Exception("This record doesn't exists");
                    }
                    _getWay.BeginTran();
                    _getWay.DeleteObject(new ExpenseHeadModel(), $"ExpenseCode={headId}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void InsertExHead(ExpenseHeadModel headModel)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    
                    if (headModel.ExpenseCode != null)
                    {
                        throw new Exception("You are trying to do unethical operation.");
                    }                    
                    _getWay.BeginTran();
                    var hcode = _getWay.CollectionObject(new ExpenseHeadModel()).Where(e => e.RefCTId == headModel.RefCTId).Count();
                    headModel.ExpenseCode =(hcode==0)? (headModel.RefCTId.ToString() + "1").Int64Ext():(headModel.RefCTId.ToString() + (1+hcode).ToString()).Int64Ext();
                    _getWay.SaveObject(headModel);
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void UpdateExHead(ExpenseHeadModel headModel)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var exheadObj = new EnxpenseHeadData().ExHeadObj(headModel.ExpenseCode);
                    if (exheadObj == null)
                    {
                        throw new Exception("This record doesn't exists");
                    }
                    headModel.AddedBy = exheadObj.AddedBy;
                    headModel.AddedDate = exheadObj.AddedDate;
                    _getWay.BeginTran();                    
                    _getWay.UpdateObject(headModel, $"ExpenseCode={headModel.ExpenseCode}");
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
