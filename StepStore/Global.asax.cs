using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Data.Entity;
using StepStore.Models;

namespace StepStore
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Inicializar base de datos con datos semilla
            Database.SetInitializer(new StepStoreDbInitializer());
            using (var context = new ApplicationDbContext())
            {
                context.Database.Initialize(false);
            }
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            Server.ClearError();
            var routeData = new System.Web.Routing.RouteData();
            routeData.Values["controller"] = "Home";
            routeData.Values["action"] = "Error";
            routeData.Values["exception"] = exception;
            Response.StatusCode = 500;
            IController errorsController = new Controllers.HomeController();
            var rc = new RequestContext(new HttpContextWrapper(Context), routeData);
            errorsController.Execute(rc);
        }
    }
}
