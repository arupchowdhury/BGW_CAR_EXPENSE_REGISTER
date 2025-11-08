using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Securities
{
	public class SignetureTableModel : BaseClass
	{
		private Int32 _SignetureID;
		public Int32 SignetureID
		{
			get { return _SignetureID; }
			set { _SignetureID = value; }
		}
		private string _TabName;
		public string TabName
		{
			get { return _TabName; }
			set { _TabName = value; }
		}
		private Int32? _PrefixID;
		public Int32? PrefixID
		{
			get { return _PrefixID; }
			set { _PrefixID = value; }
		}
		private Int32 _LastNumber;
		public Int32 LastNumber
		{
			get { return _LastNumber; }
			set { _LastNumber = value; }
		}
        public override string TableName()
        {
            return TableContext.tblSigneture;
        }
    }	
}
