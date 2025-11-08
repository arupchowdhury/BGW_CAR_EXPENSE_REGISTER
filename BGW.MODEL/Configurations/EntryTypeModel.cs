using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Configurations
{
	[Serializable]
	public class EntryTypeModel : BaseClass
	{
		private Int64 _EntryTypeId;
		public Int64 EntryTypeId
		{
			get { return _EntryTypeId; }
			set { _EntryTypeId = value; }
		}
		private string _EntryType;
		public string EntryType
		{
			get { return _EntryType; }
			set { _EntryType = value; }
		}
		private bool _Lock;
		public bool Lock
		{
			get { return _Lock; }
			set { _Lock = value; }
		}
		public override string TableName()
		{
			return TableContext.EntryType;
		}
	}
}
