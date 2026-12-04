
using System.Web.Mvc;
using Pedidos.Web.Filters;

namespace Pedidos.Web
{
	public class FilterConfig
	{
		public static void RegisterGlobalFilters(
			GlobalFilterCollection filters)
		{
			filters.Add(new AutorizarRolAttribute
			{
				Roles = "Administrador,Operador,Cliente"
			});

			filters.Add(new ManejarExcepcionAttribute());

			filters.Add(new RegistrarAuditoriaAttribute());
		}
	}
}
