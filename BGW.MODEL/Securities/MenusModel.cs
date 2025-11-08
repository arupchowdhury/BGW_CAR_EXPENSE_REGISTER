using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Securities
{
	[Serializable]
	public class MenusModel : BaseClass
	{
		private Int64 _MenuCode;
		public Int64 MenuCode
		{
			get { return _MenuCode; }
			set { _MenuCode = value; }
		}
		private Int64 _RefModuleCone;
		public Int64 RefModuleCone
		{
			get { return _RefModuleCone; }
			set { _RefModuleCone = value; }
		}
		private Int64 _ParentCode;
		public Int64 ParentCode
		{
			get { return _ParentCode; }
			set { _ParentCode = value; }
		}
		private string _MenuName;
		public string MenuName
		{
			get { return _MenuName; }
			set { _MenuName = value; }
		}
		private string _DisplayName;
		public string DisplayName
		{
			get { return _DisplayName; }
			set { _DisplayName = value; }
		}
		private string _Action;
		public string Action
		{
			get { return _Action; }
			set { _Action = value; }
		}
		private string _Controller;
		public string Controller
		{
			get { return _Controller; }
			set { _Controller = value; }
		}
		private bool _Visibility;
		public bool Visibility
		{
			get { return _Visibility; }
			set { _Visibility = value; }
		}
		private string _RouteName;
		public string RouteName
		{
			get { return _RouteName; }
			set { _RouteName = value; }
		}
		private string _Icon;
		public string Icon
		{
			get { return _Icon; }
			set { _Icon = value; }
		}
		private bool _InActive;
		public bool InActive
		{
			get { return _InActive; }
			set { _InActive = value; }
		}

		public override string TableName()
		{
			return TableContext.Menus;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new MenusModel
			{
				_MenuCode = reader.GetInt64("MenuCode"),
				_RefModuleCone = reader.GetInt64("RefModuleCone"),
				_ParentCode = reader.GetInt64("ParentCode"),
				_MenuName = reader.GetToString("MenuName"),
				_DisplayName = reader.GetToString("DisplayName"),
				_Action = reader.GetToString("Action"),
				_Controller = reader.GetToString("Controller"),
				_Visibility = reader.GetBoolean("Visibility"),
				_RouteName = reader.GetToString("RouteName"),
				_Icon = reader.GetToString("Icon"),
				_InActive = reader.GetBoolean("InActive"),
			};
		}
	}
}
