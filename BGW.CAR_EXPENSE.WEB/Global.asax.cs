using BGW.CAR_EXPENSE.WEB.CustomEngine;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using BGW.CAR_EXPENSE.WEB.SystemData;

namespace BGW.CAR_EXPENSE.WEB
{
    public class MvcApplication : System.Web.HttpApplication
    {
        SystemDataClass sysobject = new SystemDataClass();
        protected void Application_Start()
        {
            string lan = "en-GB";
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);

            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new CustomViewEngine());

            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = new System.Globalization.CultureInfo(lan);
            sysobject.InitialzeSignetureTable();
            sysobject.InitializeUserRoll();
            sysobject.InitializeAdminUser();
            sysobject.InitializeReportModule();
            sysobject.InitializeReportMenu();
            sysobject.InitializeRptParmType();
            sysobject.InitializeDepUnit();
            sysobject.InitializeEntryType();
            sysobject.InitializeModule();
            sysobject.InitializeMenus();
            sysobject.InitializeJournalType();           
        }
        

    }
}
