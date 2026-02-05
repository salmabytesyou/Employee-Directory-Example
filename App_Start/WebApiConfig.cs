using System.Web.Http;
using Newtonsoft.Json.Serialization;

namespace EmployeeDirectory
{
    /// <summary>
    /// Configures Web API routing and settings for the REST API.
    /// Demonstrates RESTful API design patterns.
    /// </summary>
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Enable attribute routing for more control
            config.MapHttpAttributeRoutes();

            // Convention-based routing for API endpoints
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // Configure JSON formatting
            var jsonFormatter = config.Formatters.JsonFormatter;
            jsonFormatter.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            jsonFormatter.SerializerSettings.DateFormatString = "yyyy-MM-dd";
            
            // Remove XML formatter - return JSON only
            config.Formatters.Remove(config.Formatters.XmlFormatter);
        }
    }
}
