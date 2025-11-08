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
	public class MileageEntryModel : BaseClass
	{
		private Int64? _MTransId;
		public Int64? MTransId
		{
			get { return _MTransId; }
			set { _MTransId = value; }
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
		[DataType(DataType.Date)]
		[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = StaticInfo._DateformatebdProp)]
		public DateTime PostingDate
		{
			get { return _PostingDate; }
			set { _PostingDate = value; }
		}
		private Decimal _Mileage;
		[Required]
		public Decimal Mileage
		{
			get { return _Mileage; }
			set { _Mileage = value; }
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
		private string _Period;
		[Required]
		public string Period
        {
            get { return _Period; }
            set { _Period = value; }
        }
		public string _Remarks;
		public string Remarks
        {
            get { return _Remarks; }
            set { _Remarks = value; }
        }
		public override string TableName()
		{
			return TableContext.MileageEntry;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new MileageEntryModel
			{
				_MTransId = reader.GetInt64("MTransId"),
				_RefCarCode = reader.GetInt64("RefCarCode"),
				_PostingDate = reader.GetDateTime("PostingDate"),
				_Mileage = reader.GetDecimal("Mileage"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
				_Period = reader.GetToString("Period"),
				_Remarks = reader.GetToString("Remarks")
			};
		}
	}
}
