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
	[Serializable]
	public class ReportParmTypeModel : BaseClass
	{
		private Int64 _ParmTypeId;
		public Int64 ParmTypeId
		{
			get { return _ParmTypeId; }
			set { _ParmTypeId = value; }
		}
		private string _ParmTypeName;
		public string ParmTypeName
		{
			get { return _ParmTypeName; }
			set { _ParmTypeName = value; }
		}
		private string _EntryType;
		public string EntryType
		{
			get { return _EntryType; }
			set { _EntryType = value; }
		}
		public override string TableName()
		{
			return TableContext.ReportParmType;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new ReportParmTypeModel
			{
				_ParmTypeId = reader.GetInt64("ParmTypeId"),
				_ParmTypeName = reader.GetToString("ParmTypeName"),
				_EntryType = reader.GetToString("EntryType"),
			};
		}
	}
}

