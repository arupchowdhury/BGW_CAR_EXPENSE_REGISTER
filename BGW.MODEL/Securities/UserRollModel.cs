using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Securities
{
	public class UserRollModel : BaseClass
	{
		private Int64 _RollId;
		public Int64 RollId
		{
			get { return _RollId; }
			set { _RollId = value; }
		}
		private string _RollName;
		public string RollName
		{
			get { return _RollName; }
			set { _RollName = value; }
		}
		public override string TableName()
		{
			return TableContext.UserRoll;
		}
	}
}
