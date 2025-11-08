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
	public class DepUnitsModel : BaseClass
	{
		private Int64? _UnitID;
		public Int64? UnitID
		{
			get { return _UnitID; }
			set { _UnitID = value; }
		}
		private string _UnitName;
		public string UnitName
		{
			get { return _UnitName; }
			set { _UnitName = value; }
		}
		private Decimal _UnitVal;
		public Decimal UnitVal
		{
			get { return _UnitVal; }
			set { _UnitVal = value; }
		}

		public override string TableName()
		{
			return TableContext.DepUnits;
		}
	}
}
