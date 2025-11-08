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
	public class YearlyDepriciationModel : BaseClass
	{
		private Int64? _YdepId;
		public Int64? YdepId
		{
			get { return _YdepId; }
			set { _YdepId = value; }
		}
		private DateTime _PostingDate;
		[Required]
		public DateTime PostingDate
		{
			get { return _PostingDate; }
			set { _PostingDate = value; }
		}
		private string _PeriodCode;
		[Required]
		public string PeriodCode
		{
			get { return _PeriodCode; }
			set { _PeriodCode = value; }
		}
		private Int64 _CarCode;
		[Required]
		public Int64 CarCode
		{
			get { return _CarCode; }
			set { _CarCode = value; }
		}
		private Decimal _OpeningVal;
		public Decimal OpeningVal
        {
			get { return _OpeningVal; }
			set { _OpeningVal = value; }
		}
		private Decimal _OpeningDep;
		public Decimal OpeningDep
		{
			get { return _OpeningDep; }
			set { _OpeningDep = value; }
		}
		private Decimal _CurrDep;
		[Required]
		public Decimal CurrDep
		{
			get { return _CurrDep; }
			set { _CurrDep = value; }
		}
		private Decimal _ClosingDep;
		[Required]
		public Decimal ClosingDep
		{
			get { return _ClosingDep; }
			set { _ClosingDep = value; }
		}
		private Decimal _DepRate;
		[Required]
		public Decimal DepRate
		{
			get { return _DepRate; }
			set { _DepRate = value; }
		}
		private Int64 _DepMasterId;
		[Required]
		public Int64 DepMasterId
		{
			get { return _DepMasterId; }
			set { _DepMasterId = value; }
		}
		private Int64 _DepUnit;
		[Required]
		public Int64 DepUnit
		{
			get { return _DepUnit; }
			set { _DepUnit = value; }
		}
		private Decimal _UnitDep;
		[Required]
		public Decimal UnitDep
		{
			get { return _UnitDep; }
			set { _UnitDep = value; }
		}
		private Int64? _AddedBy;
		public Int64? AddedBy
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
		private Int64? _ModifiedBy;
		public Int64? ModifiedBy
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
		private string _Remarks;
		public string Remarks
		{
			get { return _Remarks; }
			set { _Remarks = value; }
		}
		private Int64 _EntryType;
		public Int64 EntryType
		{
			get { return _EntryType; }
			set { _EntryType = value; }
		}


		public override string TableName()
		{
			return TableContext.YearlyDepriciation;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new YearlyDepriciationModel
			{
				_YdepId = reader.GetInt64("YdepId"),
				_PostingDate = reader.GetDateTime("PostingDate"),
				_PeriodCode = reader.GetToString("PeriodCode"),
				_CarCode = reader.GetInt64("CarCode"),
				_OpeningDep = reader.GetDecimal("OpeningDep"),
				_CurrDep = reader.GetDecimal("CurrDep"),
				_ClosingDep = reader.GetDecimal("ClosingDep"),
				_DepRate = reader.GetDecimal("DepRate"),
				_DepMasterId = reader.GetInt64("DepMasterId"),
				_DepUnit = reader.GetInt64("DepUnit"),
				_UnitDep = reader.GetDecimal("UnitDep"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
			};
		}
	}
}
