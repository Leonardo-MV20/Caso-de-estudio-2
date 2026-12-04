using System;
using System.Diagnostics;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Pedidos.Application.Comun;
using Pedidos.Application.Contractos;
using Serilog;

namespace Pedidos.Web.Filters
{
	public class AutorizarRolAttribute : AuthorizeAttribute
	{
		protected override void HandleUnauthorizedRequest(
			AuthorizationContext contexto)
		{
			if (contexto.HttpContext.User.Identity.IsAuthenticated)
			{
				contexto.HttpContext.Response
					.SuppressFormsAuthenticationRedirect = true;

				contexto.Result =
					new HttpStatusCodeResult(403);
			}
			else
			{
				base.HandleUnauthorizedRequest(contexto);
			}
		}
	}

	public class RegistrarAuditoriaAttribute
		: ActionFilterAttribute
	{
		private const string Key = "PedidosAuditStart";

		public override void OnActionExecuting(
			ActionExecutingContext contexto)
		{
			contexto.HttpContext.Items[Key] =
				Stopwatch.StartNew();
		}

		public override void OnActionExecuted(
			ActionExecutedContext contexto)
		{
			var cronometro =
				contexto.HttpContext.Items[Key] as Stopwatch;

			var codigo = contexto.Exception != null
				? 500
				: contexto.Result is RedirectToRouteResult ||
				  contexto.Result is RedirectResult
					? 302
					: contexto.HttpContext.Response.StatusCode;

			Log.Information(
				"Auditoria UTC {Fecha} Usuario {Usuario} " +
				"Controlador {Controlador} Accion {Accion} " +
				"Resultado {Resultado} DuracionMs {Duracion}",
				DateTime.UtcNow,
				contexto.HttpContext.User.Identity.GetUserId(),
				contexto.ActionDescriptor
					.ControllerDescriptor.ControllerName,
				contexto.ActionDescriptor.ActionName,
				codigo,
				cronometro?.ElapsedMilliseconds ?? 0);
		}
	}

	public class ManejarExcepcionAttribute
		: FilterAttribute, IExceptionFilter
	{
		public void OnException(ExceptionContext contexto)
		{
			if (contexto.ExceptionHandled)
				return;

			if (contexto.Exception is HttpAntiForgeryException)
			{
				contexto.ExceptionHandled = true;

				contexto.HttpContext.Response.StatusCode = 400;

				contexto.HttpContext.Response
					.TrySkipIisCustomErrors = true;

				contexto.Result = new ViewResult
				{
					ViewName = "Aviso",
					ViewData = new ViewDataDictionary(
						"Solicitud inválida. Recargue la página.")
				};

				return;
			}

			Log.Error(
				"Excepcion inesperada {Tipo} " +
				"Controlador {Controlador}",
				contexto.Exception.GetType().Name,
				contexto.RouteData.Values["controller"]);

			contexto.ExceptionHandled = true;

			contexto.HttpContext.Response.StatusCode = 500;

			contexto.HttpContext.Response
				.TrySkipIisCustomErrors = true;

			contexto.Result = new ViewResult
			{
				ViewName = "Error"
			};
		}
	}

	public class RequiereOrdenPropiaAttribute
		: FilterAttribute, IAuthorizationFilter
	{
		public void OnAuthorization(
			AuthorizationContext contexto)
		{
			if (contexto.Result != null)
				return;

			var usuario = contexto.HttpContext.User;

			if (!usuario.Identity.IsAuthenticated)
			{
				contexto.Result =
					new HttpUnauthorizedResult();

				return;
			}

			if (usuario.IsInRole("Administrador") ||
				usuario.IsInRole("Operador"))
			{
				return;
			}

			if (!usuario.IsInRole("Cliente"))
			{
				contexto.Result =
					new HttpStatusCodeResult(403);

				return;
			}

			Guid id;

			var valor = Convert.ToString(
				contexto.RouteData.Values["id"] ??
				contexto.HttpContext.Request.QueryString["id"]);

			if (!Guid.TryParse(valor, out id))
			{
				contexto.Result =
					new HttpStatusCodeResult(400);

				return;
			}

			var servicio = DependencyResolver.Current
				.GetService<IOrdenService>();

			var actor = new UsuarioActual(
				usuario.Identity.GetUserId(),
				new[] { "Cliente" });

			var resultado = servicio.ObtenerPorId(id, actor);

			if (!resultado.EsExitoso)
			{
				contexto.Result =
					new HttpNotFoundResult();
			}
		}
	}
}