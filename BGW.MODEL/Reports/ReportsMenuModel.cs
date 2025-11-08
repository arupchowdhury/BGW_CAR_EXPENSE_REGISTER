using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Reports
{
	[Serializable]
	public class ReportsMenuModel : BaseClass
	{
		private Int64? _ReportID;
		public Int64? ReportID
		{
			get { return _ReportID; }
			set { _ReportID = value; }
		}
		private Int64 _ModuleID;
		[Required]
		public Int64 ModuleID
		{
			get { return _ModuleID; }
			set { _ModuleID = value; }
		}
		private Int64 _ParentID;
		[Required]
		public Int64 ParentID
		{
			get { return _ParentID; }
			set { _ParentID = value; }
		}
		private string _MenuName;
		[Required]
		public string MenuName
		{
			get { return _MenuName; }
			set { _MenuName = value; }
		}
		private string _DisplayName;
		[Required]
		public string DisplayName
		{
			get { return _DisplayName; }
			set { _DisplayName = value; }
		}
		private string _ReportPath;
		[Required]
		public string ReportPath
		{
			get { return _ReportPath; }
			set { _ReportPath = value; }
		}
		private bool _IsVisible;
		public bool IsVisible
		{
			get { return _IsVisible; }
			set { _IsVisible = value; }
		}
		private bool _IsParent;
		public bool IsParent
		{
			get { return _IsParent; }
			set { _IsParent = value; }
		}
		private string _EntryType;
		public string EntryType
		{
			get { return _EntryType; }
			set { _EntryType = value; }
		}
		public override string TableName()
		{
			return TableContext.ReportMenu;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new ReportsMenuModel
			{
				_ReportID = reader.GetInt64("ReportID"),
				_ModuleID = reader.GetInt64("ModuleID"),
				_ParentID = reader.GetInt64("ParentID"),
				_MenuName = reader.GetToString("MenuName"),
				_DisplayName = reader.GetToString("DisplayName"),
				_ReportPath = reader.GetToString("ReportPath"),
				_IsVisible = reader.GetBoolean("IsVisible"),
				_IsParent = reader.GetBoolean("IsParent"),
			};
		}
	}
}
