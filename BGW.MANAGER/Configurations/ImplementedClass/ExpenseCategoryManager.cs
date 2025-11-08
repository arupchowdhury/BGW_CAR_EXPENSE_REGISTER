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
    public class ExpenseCategoryManager : IExpenseCategoryManager
    {
        public void DeleteCT(ExpenseCategoryModel expenseCategory)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    var exctObj = new ExpenseCategoryData().ExCategoryObj(expenseCategory.CTId);
                    if (exctObj == null)
                    {
                        throw new Exception("This record does exists");
                    }
                    _getWay.BeginTran();
                    _getWay.DeleteObject(new ExpenseCategoryModel(), $"CTId={expenseCategory.CTId}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }       

        public void InsertCT(ExpenseCategoryModel expenseCategory)
        {
            using(var _getWay=new GetWay())
            {
                try
                {                    
                    _getWay.BeginTran();                    
                    _getWay.SaveObject(expenseCategory);
                    _getWay.CommitTran();                    
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void UpdateCT(ExpenseCategoryModel expenseCategory)
        {

            using (var _getWay = new GetWay())
            {
                try
                {                    
                    if (expenseCategory.CTId == null)
                    {
                        throw new Exception("This recod is not exists.");
                    }
                    var exctObj = new ExpenseCategoryData().ExCategoryObj(expenseCategory.CTId);
                    if (exctObj == null)
                    {
                        throw new Exception("This recod does not exists in database");
                    }
                    expenseCategory.AddedBy = exctObj.AddedBy;
                    expenseCategory.AddedDate = exctObj.AddedDate;
                    _getWay.BeginTran();                    
                    _getWay.UpdateObject(expenseCategory, $"CTId={expenseCategory.CTId}");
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
