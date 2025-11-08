using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Configurations
{
	[Serializable]
	public class PeriodSettingsModel : BaseClass
	{
		private Int64? _Id;
		public Int64? Id
		{
			get { return _Id; }
			set { _Id = value; }
		}
		
		private string _PeriodCode;
		[Required]
		[DisplayName("Period Code")]
		public string PeriodCode
		{
			get { return _PeriodCode; }
			set { _PeriodCode = value; }
		}
		private string _PeriodName;
		[Required]
		[DisplayName("Period Name")]
		public string PeriodName
		{
			get { return _PeriodName; }
			set { _PeriodName = value; }
		}
		private DateTime _FromDate;
		[Required]
		[DisplayName("Period From")]
		public DateTime FromDate
		{
			get { return _FromDate; }
			set { _FromDate = value; }
		}
		private DateTime _ToDate;
		[Required]
		[DisplayName("Period To")]
		public DateTime ToDate
		{
			get { return _ToDate; }
			set { _ToDate = value; }
		}
		private bool _Lock;
		public bool Lock
		{
			get { return _Lock; }
			set { _Lock = value; }
		}
		private Int64 _AddedBy;
		public Int64 AddedBy
		{
			get { return _AddedBy; }
			set { _AddedBy = value; }
		}
		private DateTime _AddedDate;
		public DateTime AddedDate
		{
			get { return _AddedDate; }
			set { _AddedDate = value; }
		}
		private Int64 _ModifiedBy;
		public Int64 ModifiedBy
		{
			get { return _ModifiedBy; }
			set { _ModifiedBy = value; }
		}
		private DateTime _ModifiedDate;
		public DateTime ModifiedDate
		{
			get { return _ModifiedDate; }
			set { _ModifiedDate = value; }
		}
		public override string TableName()
		{
			return TableContext.PeriodSettings;
		}
		
	}
}
