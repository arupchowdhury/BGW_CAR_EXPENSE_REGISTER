using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Securities
{
	[Serializable]
	public class UsersModel : BaseClass
	{
		private Int64? _UserCode;
		public Int64? UserCode
		{
			get { return _UserCode; }
			set { _UserCode = value; }
		}
		private string _FullName;
		[Required]
		public string FullName
		{
			get { return _FullName; }
			set { _FullName = value; }
		}
		private string _UserName;
		[Required]
		public string UserName
		{
			get { return _UserName; }
			set { _UserName = value; }
		}
		private string _Password;
		[Required]
		public string Password
		{
			get { return _Password; }
			set { _Password = value; }
		}
		private string _ConfirmPassword;
		[Required]
		public string ConfirmPassword
		{
			get { return _ConfirmPassword; }
			set { _ConfirmPassword = value; }
		}
		private Int64 _RefRollId;
		[Required]
		public Int64 RefRollId
		{
			get { return _RefRollId; }
			set { _RefRollId = value; }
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
			return TableContext.Users;
		}	

		public override object MapParameter(IDataReader reader)
		{
			return new UsersModel
			{
				_UserCode = reader.GetInt64("UserCode"),
				_FullName = reader.GetToString("FullName"),
				_UserName = reader.GetToString("UserName"),
				_Password = reader.GetToString("Password"),
				_ConfirmPassword = reader.GetToString("ConfirmPassword"),
				_RefRollId = reader.GetInt64("RefRollId"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
			};
		}
	}
}
