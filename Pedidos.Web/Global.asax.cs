
using System.IO;
using System.Web.Hosting;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Serilog;

namespace Pedidos.Web
{
	public class MvcApplication :
		System.Web.HttpApplication
	{
		protected void Application_Start()
		{
			var ruta = HostingEnvironment.MapPath(
				"~/App_Data/Logs");

			Directory.CreateDirectory(ruta);

			Log.Logger = new LoggerConfiguration()
				.WriteTo.Console()
				.WriteTo.File(
					Path.Combine(ruta, "pedidos-.log"),
					rollingInterval: RollingInterval.Day)
				.CreateLogger();

			AreaRegistration.RegisterAllAreas();

			AutofacConfig.RegistrarDependencias();

			FilterConfig.RegisterGlobalFilters(
				GlobalFilters.Filters);

			RouteConfig.RegisterRoutes(
				RouteTable.Routes);

			BundleConfig.RegisterBundles(
				BundleTable.Bundles);

			System.Web.Helpers.AntiForgeryConfig
				.UniqueClaimTypeIdentifier =
					System.Security.Claims
						.ClaimTypes.NameIdentifier;
		}

		protected void Application_End()
		{
			Log.CloseAndFlush();
		}
	}
}
