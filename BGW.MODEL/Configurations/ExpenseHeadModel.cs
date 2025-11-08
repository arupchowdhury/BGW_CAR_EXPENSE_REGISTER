using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Configurations
{
	public class ExpenseHeadModel : BaseClass
	{
		private Int64? _ExpenseCode;
		[DisplayName("Expense Code")]
		public Int64? ExpenseCode
		{
			get { return _ExpenseCode; }
			set { _ExpenseCode = value; }
		}
		private Int64 _RefCTId;
		[DisplayName("Category")]
		[Required]
		public Int64 RefCTId
		{
			get { return _RefCTId; }
			set { _RefCTId = value; }
		}
		private string _ExpenseName;
		[Required]
		[DisplayName("Expense Name")]
		public string ExpenseName
		{
			get { return _ExpenseName; }
			set { _ExpenseName = value; }
		}
		private Int64? _AddedBy;
		public Int64? AddedBy
		{
			get { return _AddedBy; }
			set { _AddedBy = value; }
		}
		private DateTime? _AddedDate;
		public DateTime? AddedDate
		{
			get { return _AddedDate; }
			set { _AddedDate = value; }
		}
		private Int64? _ModifiedBy;
		public Int64? ModifiedBy
		{
			get { return _ModifiedBy; }
			set { _ModifiedBy = value; }
		}
		private DateTime? _ModifiedDate;
		public DateTime? ModifiedDate
		{
			get { return _ModifiedDate; }
			set { _ModifiedDate = value; }
		}

		public override string TableName()
		{
			return TableContext.ExpenseHead;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new ExpenseHeadModel
			{
				_ExpenseCode = reader.GetInt64("ExpenseCode"),
				_RefCTId = reader.GetInt64("RefCTId"),
				_ExpenseName = reader.GetToString("ExpenseName"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
			};
		}
	}
}
