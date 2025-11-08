using BGW.DAL;
using BGW.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.Configurations
{
	[Serializable]
	public class ExpenseCategoryModel : BaseClass
	{
		private Int64 _CTId;
		[DisplayName("Category Id")]
		public Int64 CTId
		{
			get { return _CTId; }
			set { _CTId = value; }
		}
		private string _CategoryName;
		[DisplayName("Category Name")]
		[Required]
		public string CategoryName
		{
			get { return _CategoryName; }
			set { _CategoryName = value; }
		}
		private Int64 _AddedBy;
		public Int64 AddedBy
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
		private Int64 _ModifiedBy;
		public Int64 ModifiedBy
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
			return TableContext.ExpenseCategory;
		}

		public override object MapParameter(IDataReader reader)
		{
			return new ExpenseCategoryModel
			{
				_CTId = reader.GetInt64("CTId"),
				_CategoryName = reader.GetToString("CategoryName"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
			};
		}
	}
}
