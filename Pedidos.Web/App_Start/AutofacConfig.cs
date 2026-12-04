
using System.Web.Mvc;
using Autofac;
using Autofac.Integration.Mvc;
using AutoMapper;
using FluentValidation;
using Pedidos.Application.Requests;
using Pedidos.Application.Validadores;
using Pedidos.Application.Mappings;
using Pedidos.Application.Contractos;
using Pedidos.Application.Servicios;
using Pedidos.Infrastructure;
using Pedidos.Web.Models;

namespace Pedidos.Web
{
	public static class AutofacConfig
	{
		private static IContainer _container;

		public static void RegistrarDependencias()
		{
			System.Data.Entity.Database
				.SetInitializer<PedidosDbContext>(null);

			var builder = new ContainerBuilder();

			builder.RegisterControllers(
				typeof(MvcApplication).Assembly);

			builder.RegisterType<PedidosDbContext>()
				.InstancePerLifetimeScope();

			builder.RegisterType<OrdenRepository>()
				.As<IOrdenRepository>()
				.InstancePerRequest();

			builder.RegisterType<OrdenServicio>()
				.As<IOrdenService>()
				.InstancePerRequest();

			builder.RegisterType<Cuentas>()
				.As<ICuentas>()
				.InstancePerLifetimeScope();

			builder.RegisterType<CrearOrdenRequestValidator>()
				.As<IValidator<CrearOrdenRequest>>();

			builder.RegisterType<EnviarOrdenRequestValidator>()
				.As<IValidator<EnviarOrdenRequest>>();

			builder.RegisterType<CambiarEstadoOrdenRequestValidator>()
				.As<IValidator<CambiarEstadoOrdenRequest>>();

			var configuracion = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile<OrdenMappingProfile>();
				cfg.AddProfile<WebProfile>();
			});

			configuracion.AssertConfigurationIsValid();

			builder.RegisterInstance(
				configuracion.CreateMapper())
				.As<IMapper>();

			_container = builder.Build();

			DependencyResolver.SetResolver(
				new AutofacDependencyResolver(_container));
		}

		public static bool ValidarSesion(
			string id, string sello)
		{
			using (var scope = _container.BeginLifetimeScope())
			{
				return scope.Resolve<ICuentas>()
					.Vigente(id, sello);
			}
		}
	}
}
