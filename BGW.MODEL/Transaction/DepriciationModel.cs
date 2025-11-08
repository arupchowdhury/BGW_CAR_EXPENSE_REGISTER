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
	public class DepriciationModel : BaseClass
	{
		private Int64? _DepId;
		public Int64? DepId
		{
			get { return _DepId; }
			set { _DepId = value; }
		}
		private Int64 _CarCode;
		[Required]
		public Int64 CarCode
		{
			get { return _CarCode; }
			set { _CarCode = value; }
		}
		private Decimal _BaseValue;
		[Required]
		public Decimal BaseValue
		{
			get { return _BaseValue; }
			set { _BaseValue = value; }
		}
		private Decimal _DeductionRate;
		[Required]
		public Decimal DeductionRate
		{
			get { return _DeductionRate; }
			set { _DeductionRate = value; }
		}
		private Int64 _DeductUnit;
		[Required]
		public Int64 DeductUnit
		{
			get { return _DeductUnit; }
			set { _DeductUnit = value; }
		}
		private Decimal _DeductVal;
		[Required]
		public Decimal DeductVal
		{
			get { return _DeductVal; }
			set { _DeductVal = value; }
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
		private Int64? _ModifiyedBy;
		public Int64? ModifiyedBy
		{
			get { return _ModifiyedBy; }
			set { _ModifiyedBy = value; }
		}
		private DateTime _ModifiyedDate;
		public DateTime ModifiyedDate
		{
			get { return _ModifiyedDate; }
			set { _ModifiyedDate = value; }
		}
		public override string TableName()
		{
			return TableContext.Depriciation;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new DepriciationModel
			{
				_DepId = reader.GetInt64("DepId"),
				_CarCode = reader.GetInt64("CarCode"),
				_BaseValue = reader.GetDecimal("BaseValue"),
				_DeductionRate = reader.GetDecimal("DeductionRate"),
				_DeductUnit = reader.GetInt64("DeductUnit"),
				_DeductVal = reader.GetDecimal("DeductVal"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiyedBy = reader.GetInt64("ModifiyedBy"),
				_ModifiyedDate = reader.GetDateTime("ModifiyedDate"),
			};
		}
	}
}
