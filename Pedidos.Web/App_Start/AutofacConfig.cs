using System.Web.Mvc;
using Autofac;
using Autofac.Integration.Mvc;
using Pedidos.Application;
using Pedidos.Application.Contractos;
using Pedidos.Application.Servicios;
using Pedidos.Infrastructure;

namespace Pedidos.Web
{
    public static class AutofacConfig
    {
        public static void RegistrarDependencias()
        {
            var builder = new ContainerBuilder();
            builder.RegisterControllers(typeof(MvcApplication).Assembly);
            builder.RegisterType<PedidosDbContext>().InstancePerRequest();
            builder.RegisterType<OrdenRepository>().As<IOrdenRepository>().InstancePerRequest();
            builder.RegisterType<OrdenServicio>().As<IOrdenService>().InstancePerRequest();
            DependencyResolver.SetResolver(new AutofacDependencyResolver(builder.Build()));
        }
    }
}
