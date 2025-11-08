using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Reports
{
	[Serializable]
	public class ReportChildModel : BaseClass
	{
		private Int64? _ParmID;
		public Int64? ParmID
		{
			get { return _ParmID; }
			set { _ParmID = value; }
		}
		private Int64? _ReportID;
		public Int64? ReportID
		{
			get { return _ReportID; }
			set { _ReportID = value; }
		}
		private string _ParmName;
		public string ParmName
		{
			get { return _ParmName; }
			set { _ParmName = value; }
		}
		private string _QueryString;
		public string QueryString
		{
			get { return _QueryString; }
			set { _QueryString = value; }
		}
		private Int64 _ParmType;
		public Int64 ParmType
		{
			get { return _ParmType; }
			set { _ParmType = value; }
		}
		private bool _MultiRowSelect;
		public bool MultiRowSelect
		{
			get { return _MultiRowSelect; }
			set { _MultiRowSelect = value; }
		}
		private bool _IsRequired;
		public bool IsRequired
		{
			get { return _IsRequired; }
			set { _IsRequired = value; }
		}


		public override string TableName()
		{
			return TableContext.ReportChild;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new ReportChildModel
			{
				_ParmID = reader.GetInt64("ParmID"),
				_ReportID = reader.GetInt64("ReportID"),
				_ParmName = reader.GetToString("ParmName"),
				_QueryString = reader.GetToString("QueryString"),
				_ParmType = reader.GetInt64("ParmType"),
				_MultiRowSelect = reader.GetBoolean("MultiRowSelect"),
				_IsRequired = reader.GetBoolean("IsRequired"),

			};
		}
	}
}
