using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Transaction
{
	public class YearlyExpenses2Model : BaseClass
	{
		private Int64 _ExDepId;
		public Int64 ExDepId
		{
			get { return _ExDepId; }
			set { _ExDepId = value; }
		}
		private Int64 _YearlyExId;
		public Int64 YearlyExId
		{
			get { return _YearlyExId; }
			set { _YearlyExId = value; }
		}
		private DateTime _FromDate;
		public DateTime FromDate
		{
			get { return _FromDate; }
			set { _FromDate = value; }
		}
		private DateTime _ToDate;
		public DateTime ToDate
		{
			get { return _ToDate; }
			set { _ToDate = value; }
		}
		private Int32 _TotalDays;
		public Int32 TotalDays
		{
			get { return _TotalDays; }
			set { _TotalDays = value; }
		}
		private Decimal _UnitVal;
		public Decimal UnitVal
		{
			get { return _UnitVal; }
			set { _UnitVal = value; }
		}
		private Decimal _TotalVal;
		public Decimal TotalVal
		{
			get { return _TotalVal; }
			set { _TotalVal = value; }
		}
		private Int32 _MonthNo;
		public Int32 MonthNo
		{
			get { return _MonthNo; }
			set { _MonthNo = value; }
		}
		private Int32 _YearNo;
		public Int32 YearNo
		{
			get { return _YearNo; }
			set { _YearNo = value; }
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
		public override string TableName()
		{
			return TableContext.YearlyExpenses2;
		}
	}
}
