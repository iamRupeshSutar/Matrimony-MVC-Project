using System;
using System.IO;
using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace AnshVivah
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Base path of the project
            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            // Your service account file name
            string jsonKeyFileName = "ansh-vivah-a84413a3eb25.json";

            // Full absolute path to the file
            string fullPathToKey = Path.Combine(basePath, jsonKeyFileName);

            // Set the environment variable for Google credentials
            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", fullPathToKey);

            // Register routes
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}
