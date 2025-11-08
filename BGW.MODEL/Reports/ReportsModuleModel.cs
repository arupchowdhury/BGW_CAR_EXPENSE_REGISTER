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
	public class ReportsModuleModel : BaseClass
	{
		private Int64 _ModuleID;
		public Int64 ModuleID
		{
			get { return _ModuleID; }
			set { _ModuleID = value; }
		}
		private string _ModuleName;
		public string ModuleName
		{
			get { return _ModuleName; }
			set { _ModuleName = value; }
		}
		private string _DisplayName;
		public string DisplayName
		{
			get { return _DisplayName; }
			set { _DisplayName = value; }
		}
		private bool _IsVisible;
		public bool IsVisible
		{
			get { return _IsVisible; }
			set { _IsVisible = value; }
		}
		private string _EntryType;
		public string EntryType
        {
            get { return _EntryType; }
            set { _EntryType = value; }
        }
		public override string TableName()
		{
			return TableContext.ReportModule;
		}

		public override object MapParameter(IDataReader reader)
		{
			return new ReportsModuleModel
			{
				_ModuleID = reader.GetInt64("ModuleID"),
				_ModuleName = reader.GetToString("ModuleName"),
				_DisplayName = reader.GetToString("DisplayName"),
				_IsVisible = reader.GetBoolean("IsVisible"),
			};
		}
	}
}
