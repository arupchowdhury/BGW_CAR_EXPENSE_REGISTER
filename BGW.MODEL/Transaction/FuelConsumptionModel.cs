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
	public class FuelConsumptionModel : BaseClass
	{
		private Int64? _FtransId;
		public Int64? FtransId
		{
			get { return _FtransId; }
			set { _FtransId = value; }
		}
		private Int64 _RefCarCode;
		[Required]
		public Int64 RefCarCode
		{
			get { return _RefCarCode; }
			set { _RefCarCode = value; }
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
		private Decimal _Quantity;
		[Required]
		public Decimal Quantity
		{
			get { return _Quantity; }
			set { _Quantity = value; }
		}
		private Int64 _VendorCode;
		public Int64 VendorCode
		{
			get { return _VendorCode; }
			set { _VendorCode = value; }
		}
		private string _Remarks;
		public string Remarks
		{
			get { return _Remarks; }
			set { _Remarks = value; }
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
			return TableContext.FuelConsumption;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new FuelConsumptionModel
			{
				_FtransId = reader.GetInt64("FtransId"),
				_RefCarCode = reader.GetInt64("RefCarCode"),
				_PostingDate = reader.GetDateTime("PostingDate"),
				_PeriodCode = reader.GetToString("PeriodCode"),
				_Quantity = reader.GetDecimal("Quantity"),
				_VendorCode = reader.GetInt64("VendorCode"),
				_Remarks = reader.GetToString("Remarks"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
			};
		}
	}
}
