using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Securities
{
	public class ActionPermissionModel : BaseClass
	{

		private Int64? _SI;
		public Int64? SI
		{
			get { return _SI; }
			set { _SI = value; }
		}
		private Int64 _RefUserCode;
		public Int64 RefUserCode
		{
			get { return _RefUserCode; }
			set { _RefUserCode = value; }
		}
		private Int64 _RefActionCode;
		public Int64 RefActionCode
		{
			get { return _RefActionCode; }
			set { _RefActionCode = value; }
		}
		private bool _IsAuthorize;
		public bool IsAuthorize
		{
			get { return _IsAuthorize; }
			set { _IsAuthorize = value; }
		}
		private Int64? _AddedBy;
		public Int64? AddedBy
		{
			get { return _AddedBy; }
			set { _AddedBy = value; }
		}
		private DateTime? _AddedDate;
		public DateTime? AddedDate
		{
			get { return _AddedDate; }
			set { _AddedDate = value; }
		}
		private Int64? _ModifiedBy;
		public Int64? ModifiedBy
		{
			get { return _ModifiedBy; }
			set { _ModifiedBy = value; }
		}
		private DateTime? _ModifiedDate;
		public DateTime? ModifiedDate
		{
			get { return _ModifiedDate; }
			set { _ModifiedDate = value; }
		}
		public override string TableName()
		{
			return TableContext.ActionPermission;
		}
	}
}
