using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Transaction
{
	[Serializable]
	public class ExpenseModel : BaseClass
	{
		private Int64? _TransId;
		public Int64? TransId
		{
			get { return _TransId; }
			set { _TransId = value; }
		}
		private DateTime _PostingDate;
		[DataType(DataType.Date)]
		[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = StaticInfo._DateformatebdProp)]
		public DateTime PostingDate
		{
			get { return _PostingDate; }
			set { _PostingDate = value; }
		}
		private string _JournalRef;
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
		private Decimal? _TotalExpense;
		public Decimal? TotalExpense
		{
			get {
                if (_TotalExpense == 0)
                {
					return null;
                }
                else
                {
					return _TotalExpense;
				}
				
			}
			set { _TotalExpense = value; }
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
		private Int64? _JournalType;
		public Int64? JournalType
        {
			get { return _JournalType; }
			set { _JournalType = value; }
		}
		public string _Period;
		public string Period
        {
            get { return _Period; }
            set { _Period = value; }
        }
		public override string TableName()
		{
			return TableContext.Expense;
		}

		public override object MapParameter(IDataReader reader)
		{
			return new ExpenseModel
			{
				_TransId = reader.GetInt64("TransId"),
				_PostingDate = reader.GetDateTime("PostingDate"),
				_JournalRef = reader.GetToString("JournalRef"),
				_Remarks = reader.GetToString("Remarks"),
				_TotalExpense = reader.GetDecimal("TotalExpense"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
				_JournalType = reader.GetInt64("JournalType"),
				_Period=reader.GetToString("Period")
			};
		}
	}
}
