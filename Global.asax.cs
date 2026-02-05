using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;

namespace EmployeeDirectory
{
    /// <summary>
    /// Application entry point - configures MVC and Web API routes.
    /// </summary>
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            // Register Web API routes first (order matters!)
            GlobalConfiguration.Configure(WebApiConfig.Register);
            
            // Register MVC routes
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}
