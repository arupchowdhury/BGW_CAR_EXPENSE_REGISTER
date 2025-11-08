using BGW.CAREXPENSE.DATA.Configurations;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.CAREXPENSE.MODEL.ViewModel.UtilityCl;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Transaction
{
    public class YearlyExpenseData
    {
        public object YearlyExpenseList()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(QueryTransData.Qr_Yearly_Expense_Doc());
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

        public YearlyExpensesModel YearlyExpenseObj(Int64 expenseTransid)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new YearlyExpensesModel(), $"TransId={expenseTransid}");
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
        public List<YearlyExpenses1Model> YearlyExpense1List(string expenseTransid)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObject(new YearlyExpenses1Model()).Where(e => e.RefTransId == expenseTransid.Int64Ext()).ToList();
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
        public List<YearlyExpenses2Model> YearlyExpenses2List(string rowId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObject(new YearlyExpenses2Model()).Where(e => e.YearlyExId == rowId.Int64Ext()).ToList();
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
