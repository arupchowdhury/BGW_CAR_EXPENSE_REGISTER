using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Transaction
{
	[Serializable]
	public class YearlyExpensesModel : BaseClass
	{
		private Int64? _TransId;
		public Int64? TransId
		{
			get { return _TransId; }
			set { _TransId = value; }
		}
		private DateTime _PostingDate;
		[Required]
		public DateTime PostingDate
		{
			get { return _PostingDate; }
			set { _PostingDate = value; }
		}
		private string _JournalRef;
		[Required]
		public string JournalRef
		{
			get { return _JournalRef; }
			set { _JournalRef = value; }
		}
		private string _Remarks;
		public string Remarks
		{
			get { return _Remarks; }
			set { _Remarks = value; }
		}
		private Decimal _TotalExpense;
		[Required]
		public Decimal TotalExpense
		{
			get { return _TotalExpense; }
			set { _TotalExpense = value; }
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
		private Int64 _JournalType;
		[Required]
		public Int64 JournalType
		{
			get { return _JournalType; }
			set { _JournalType = value; }
		}
		private string _Period;
		public string Period
		{
			get { return _Period; }
			set { _Period = value; }
		}
		private DateTime _EndDate;
		[Required]
		public DateTime EndDate
		{
			get { return _EndDate; }
			set { _EndDate = value; }
		}
		private Int32 _TotalDays;
		[Required]
		public Int32 TotalDays
		{
			get { return _TotalDays; }
			set { _TotalDays = value; }
		}

		public override string TableName()
		{
			return TableContext.YearlyExpenses;
		}
	}
}
