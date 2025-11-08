using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.MasterData
{
	[Serializable]
	public class CarUsersModel : BaseClass
	{
		private Int64? _UserCode;
		public Int64? UserCode
		{
			get { return _UserCode; }
			set { _UserCode = value; }
		}
		private string _CUserName;
		public string CUserName
		{
			get { return _CUserName; }
			set { _CUserName = value; }
		}
		private string _Designation;
		public string Designation
		{
			get { return _Designation; }
			set { _Designation = value; }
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
		private Int64 _Division;
		public Int64 Division
        {
            get { return _Division; }
            set { _Division = value; }
        }
		public override string TableName()
		{
			return TableContext.CarUsers;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new CarUsersModel
			{
				_UserCode = reader.GetInt64("UserCode"),
				_CUserName = reader.GetToString("CUserName"),
				_Designation = reader.GetToString("Designation"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
			};
		}
	}
}
