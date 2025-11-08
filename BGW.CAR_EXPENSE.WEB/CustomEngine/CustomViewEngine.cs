using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BGW.CAR_EXPENSE.WEB.CustomEngine
{
    public class CustomViewEngine:RazorViewEngine
    {
        public CustomViewEngine()
        {
            ViewLocationFormats = new[] {
                "~/Views/{1}/{0}.cshtml",
                "~/Views/{1}/{0}.vbhtml",
                "~/Views/Securities/{1}/{0}.cshtml",
                "~/Views/Configurations/{1}/{0}.cshtml",
                "~/Views/MasterData/{1}/{0}.cshtml",
                "~/Views/Transaction/{1}/{0}.cshtml",
                "~/Views/Report/{1}/{0}.cshtml",
                "~/Views/Shared/{0}.cshtml",
                "~/Views/Shared/{0}.vbhtml",
                
            };
        }
    }
}