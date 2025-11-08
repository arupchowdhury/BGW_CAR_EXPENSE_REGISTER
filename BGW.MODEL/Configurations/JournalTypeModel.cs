using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Configurations
{
	public class JournalTypeModel : BaseClass
	{

		private Int64 _JtypeCode;
		public Int64 JtypeCode
		{
			get { return _JtypeCode; }
			set { _JtypeCode = value; }
		}
		private string _JtypeName;
		public string JtypeName
		{
			get { return _JtypeName; }
			set { _JtypeName = value; }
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

		public override string TableName()
		{
			return TableContext.JournalType;
		}

		public override object MapParameter(IDataReader reader)
		{
			return new JournalTypeModel
			{
				_JtypeCode = reader.GetInt64("JtypeCode"),
				_JtypeName = reader.GetToString("JtypeName"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
			};
		}
	}
}
