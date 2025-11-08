using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.ViewModel.Transaction
{
    public class Expense1ViwModel
    {
		public Int64 RowId { get; set; }
		public string ExpenseName { get; set; }
		public string CarName { get; set; }
		public string VendorName { get; set; }
		public Decimal Amount { get; set; }
		public string RowRemark { get; set; }

		public object MapParameter(IDataReader reader)
		{
			return new Expense1ViwModel
			{
				RowId = reader.GetInt64("RowId"),				
				ExpenseName = reader.GetToString("ExpenseName"),
				CarName = reader.GetToString("CarName"),
				VendorName = reader.GetToString("VendorName"),
				Amount = reader.GetDecimal("Amount"),
				RowRemark = reader.GetToString("RowRemark"),

			};
		}
	}
}
