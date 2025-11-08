using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Transaction
{
	[Serializable]
	public class YearlyExpenses1Model : BaseClass
	{
		private Int64? _RowId;
		public Int64? RowId
		{
			get { return _RowId; }
			set { _RowId = value; }
		}
		private Int64 _RefCarCode;
		[Required]
		public Int64 RefCarCode
		{
			get { return _RefCarCode; }
			set { _RefCarCode = value; }
		}
		private Int64 _RefExpenseCode;
		[Required]
		public Int64 RefExpenseCode
		{
			get { return _RefExpenseCode; }
			set { _RefExpenseCode = value; }
		}
		private string _VendorName;
		public string VendorName
		{
			get { return _VendorName; }
			set { _VendorName = value; }
		}
		private Decimal _Amount;
		[Required]
		public Decimal Amount
		{
			get { return _Amount; }
			set { _Amount = value; }
		}
		private Int64? _RefTransId;
		public Int64? RefTransId
		{
			get { return _RefTransId; }
			set { _RefTransId = value; }
		}
		private string _RowRemark;
		public string RowRemark
		{
			get { return _RowRemark; }
			set { _RowRemark = value; }
		}
		private Int64 _AddedBy;
		public Int64 AddedBy
		{
			get { return _AddedBy; }
			set { _AddedBy = value; }
		}
		private DateTime _AddedDate;
		public DateTime AddedDate
		{
			get { return _AddedDate; }
			set { _AddedDate = value; }
		}
		private Int64 _ModifiedBy;
		public Int64 ModifiedBy
		{
			get { return _ModifiedBy; }
			set { _ModifiedBy = value; }
		}
		private DateTime _ModifiedDate;
		public DateTime ModifiedDate
		{
			get { return _ModifiedDate; }
			set { _ModifiedDate = value; }
		}
		private DateTime? _RefPostingDate;
		[DataType(DataType.DateTime)]
		[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy hh:mm:ss}")]
		public DateTime? RefPostingDate
		{
			get { return _RefPostingDate; }
			set { _RefPostingDate = value; }
		}
		private DateTime _EndDate;	
		[Browsable(true)]
		[DataType(DataType.DateTime)]
		[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy hh:mm:ss}")]
		public DateTime REndDate
		{
			get { return _EndDate; }
			set { _EndDate = value; }
		}
		private Decimal? _UnitAmt;		
		public Decimal? UnitAmt
		{
			get { return _UnitAmt; }
			set { _UnitAmt = value; }
		}
		private Int32? _TotalDays;		
		public Int32? TotalDays
		{
			get { return _TotalDays; }
			set { _TotalDays = value; }
		}

		public override string TableName()
		{
			return TableContext.YearlyExpenses1;
		}		
	}
}
