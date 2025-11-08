using BGW.CAREXPENSE.MODEL.Configurations;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Configurations
{
    public class ExpenseCategoryData
    {
        public List<ExpenseCategoryModel> ExCategoryList()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObject(new ExpenseCategoryModel());
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }
        public ExpenseCategoryModel ExCategoryObj(long? ctId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new ExpenseCategoryModel(),$"CTId={ctId}");
                    _getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }
        public object cboExCategory()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.PopulateComboBox("SELECT CTId,CategoryName FROM Configs.ExpenseCategory", "CTId", "CategoryName", "--select category--");
                    _getWay.CloseCon();
                    return res;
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
