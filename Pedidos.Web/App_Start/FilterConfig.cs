using System.Web;
using System.Web.Mvc;
using Pedidos.Web.Filters;

namespace Pedidos.Web
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new ManejoGlobalDeExcepcionesAttribute());
        }
    }
}