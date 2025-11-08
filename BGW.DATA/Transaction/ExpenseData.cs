using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.CAREXPENSE.MODEL.ViewModel.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Transaction
{
    public class ExpenseData
    {
        public object ExpenseList()
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.GetJsonArray(QueryTransData.Qr_Expense_Doc());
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
        public ExpenseModel ExpenseObj(Int64 expenseTransid)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new ExpenseModel(),$"TransId={expenseTransid}");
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
        public List<Expense1Model> Expense1List(string expenseTransid)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObject(new Expense1Model()).Where(e=>e.RefTransId== expenseTransid.Int64Ext()).ToList();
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
        public ExpenseEntryViewModel ExpenseEntryView(Int64 transId)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.SingleObject(new ExpenseModel(), $"TransId={transId}");
                    var res1 = _getWay.CollectionObjCustomMapp(new Expense1ViwModel(), "MapParameter", QueryTransData.Qr_Expense1View_List(transId: transId));
                    var result = new ExpenseEntryViewModel();
                    result.ExpenseModel = res;
                    result.Expense1ViwModels = res1;
                    _getWay.CloseCon();
                    return result;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }
        public List<Expense1Model>ExpenseListAll()
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var res = _getWay.CollectionObject(new Expense1Model());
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
