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

namespace BGW.CAREXPENSE.MODEL.MasterData
{
	[Serializable]
	public class CarsInformationModel : BaseClass
	{
		private Int64? _CarCode;
		public Int64? CarCode
		{
			get { return _CarCode; }
			set { _CarCode = value; }
		}
		private string _DisplayCode;
		public string DisplayCode
		{
			get { return _DisplayCode; }
			set { _DisplayCode = value; }
		}
		private string _CarName;
		public string CarName
		{
			get { return _CarName; }
			set { _CarName = value; }
		}
		private string _ModelNo;
		public string ModelNo
		{
			get { return _ModelNo; }
			set { _ModelNo = value; }
		}
		private string _RegNo;
		public string RegNo
		{
			get { return _RegNo; }
			set { _RegNo = value; }
		}
		private string _EngineNo;
		public string EngineNo
		{
			get { return _EngineNo; }
			set { _EngineNo = value; }
		}
		private string _ChessiesNo;
		public string ChessiesNo
		{
			get { return _ChessiesNo; }
			set { _ChessiesNo = value; }
		}
		private string _YearOfMenufecture;
		public string YearOfMenufecture
		{
			get { return _YearOfMenufecture; }
			set { _YearOfMenufecture = value; }
		}
		private string _RegYear;
		public string RegYear
		{
			get { return _RegYear; }
			set { _RegYear = value; }
		}
		private DateTime _PurchaseDate;
		[DisplayName("Purchase Date")]
		[DataType(DataType.Date)]
		[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = StaticInfo._DateformatebdProp)]
		public DateTime PurchaseDate
		{
			get { return _PurchaseDate; }
			set { _PurchaseDate = value; }
		}
		private Int64 _RefCUserCode;
		public Int64 RefCUserCode
		{
			get { return _RefCUserCode; }
			set { _RefCUserCode = value; }
		}
		private Decimal _PurchasePrice;
		public Decimal PurchasePrice
		{
			get { return _PurchasePrice; }
			set { _PurchasePrice = value; }
		}
		private bool _ServiceStatus;
		public bool ServiceStatus
		{
			get { return _ServiceStatus; }
			set { _ServiceStatus = value; }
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
		private Int32? _ReportGroup;
		public Int32? ReportGroup
        {
            get { return _ReportGroup; }
            set { _ReportGroup = value; }
        }
		public override string TableName()
		{
			return TableContext.CarInformation;
		}		
		public override object MapParameter(IDataReader reader)
		{
			return new CarsInformationModel
			{
				_CarCode = reader.GetInt64("CarCode"),
				_DisplayCode = reader.GetToString("DisplayCode"),
				_CarName = reader.GetToString("CarName"),
				_ModelNo = reader.GetToString("ModelNo"),
				_RegNo = reader.GetToString("RegNo"),
				_EngineNo = reader.GetToString("EngineNo"),
				_ChessiesNo = reader.GetToString("ChessiesNo"),
				_YearOfMenufecture = reader.GetToString("YearOfMenufecture"),
				_RegYear = reader.GetToString("RegYear"),
				_PurchaseDate = reader.GetDateTime("PurchaseDate"),
				_RefCUserCode = reader.GetInt64("RefCUserCode"),
				_PurchasePrice = reader.GetDecimal("PurchasePrice"),
				_ServiceStatus = reader.GetBoolean("ServiceStatus"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
				_ReportGroup=reader.GetInt32("ReportGroup")
			};
		}
	}
}
