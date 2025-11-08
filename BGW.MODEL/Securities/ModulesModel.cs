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
	public class ModulesModel : BaseClass
	{
		private Int64 _ModuleCode;
		public Int64 ModuleCode
		{
			get { return _ModuleCode; }
			set { _ModuleCode = value; }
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
		private string _Icon;
		public string Icon
		{
			get { return _Icon; }
			set { _Icon = value; }
		}
		private bool _Visibility;
		public bool Visibility
		{
			get { return _Visibility; }
			set { _Visibility = value; }
		}
		public override string TableName()
		{
			return TableContext.Modules;
		}		

		public override object MapParameter(IDataReader reader)
		{
			return new ModulesModel
			{
				_ModuleCode = reader.GetInt64("ModuleCode"),
				_ModuleName = reader.GetToString("ModuleName"),
				_DisplayName = reader.GetToString("DisplayName"),
				_Icon = reader.GetToString("Icon"),
				_Visibility = reader.GetBoolean("Visibility"),
			};
		}
	}
}
