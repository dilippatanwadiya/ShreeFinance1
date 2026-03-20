using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Text;

namespace LoanMangement
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Set default encoding to UTF-8
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_BeginRequest()
        {
            // Ensure UTF-8 encoding for all requests
            Response.ContentEncoding = Encoding.UTF8;
            Response.HeaderEncoding = Encoding.UTF8;
        }
    }
}
