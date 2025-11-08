using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MODEL.ViewModel.Menu
{
    public class MenuViewModel
    {
        public Int64 ModuleCode { get; set; }
        public string ModuleName { get; set; }
        public Int64 MenuCode { get; set; }
        public Int64 ParentCode { get; set; }
        public string MenuName { get; set; }
        public string Authorize { get; set; }
        public string Parent { get; set; }
        public Int64? SI { get; set; }
    }
}
