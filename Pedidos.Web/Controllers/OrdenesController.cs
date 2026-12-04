using System;
using System.Linq;
using System.Collections.Generic;
using System.Web.Mvc;
using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNet.Identity;
using Pedidos.Application.Comun;
using Pedidos.Application.Contractos;
using Pedidos.Application.Requests;
using Pedidos.Web.Models;
using Pedidos.Web.Filters;
using Serilog;

namespace Pedidos.Web.Controllers
{
	[Authorize]
	public class OrdenesController : Controller
	{
		private readonly IOrdenService _service;
		private readonly IMapper _mapper;

		private readonly IValidator<CrearOrdenRequest>
			_crear;

		private readonly IValidator<EnviarOrdenRequest>
			_enviar;

		private readonly IValidator<CambiarEstadoOrdenRequest>
			_cambiar;

		public OrdenesController(
			IOrdenService service,
			IMapper mapper,
			IValidator<CrearOrdenRequest> crear,
			IValidator<EnviarOrdenRequest> enviar,
			IValidator<CambiarEstadoOrdenRequest> cambiar)
		{
			_service = service;
			_mapper = mapper;
			_crear = crear;
			_enviar = enviar;
			_cambiar = cambiar;
		}

		// LISTADO DE ORDENES

		[HttpGet]
		public ActionResult Index()
		{
			var ordenes = _service.ObtenerTodas(
				ActorActual());

			var modelo = _mapper.Map<
				List<OrdenListadoItemViewModel>>(ordenes);

			return View(modelo);
		}

		// CREAR ORDEN

		[HttpGet]
		public ActionResult Crear()
		{
			return View(new CrearOrdenFormModel());
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Crear(CrearOrdenFormModel model)
		{
			var request = _mapper.Map<
				CrearOrdenRequest>(model);

			AgregarErrores(_crear.Validate(request));

			if (!ModelState.IsValid)
			{
				Response.StatusCode = 400;
				Response.TrySkipIisCustomErrors = true;

				return View(model);
			}

			var resultado = _service.Crear(
				request,
				ActorActual());

			if (!resultado.EsExitoso)
			{
				if (resultado.TipoError != TipoError.Validacion)
					return Fallo(resultado);

				foreach (var error in resultado.Errores)
				{
					foreach (var mensaje in error.Value)
					{
						ModelState.AddModelError(
							error.Key, mensaje);
					}
				}

				ModelState.AddModelError(
					"", resultado.Mensaje);

				Response.StatusCode = 400;

				Response.TrySkipIisCustomErrors = true;

				return View(model);
			}

			TempData["Exito"] =
				"Orden creada correctamente.";

			Log.Information(
				"Orden {OrdenId} creada por {Usuario}",
				resultado.Valor,
				User.Identity.GetUserId());

			return RedirectToAction(
				"Detalle",
				new { id = resultado.Valor });
		}

		// DETALLE DE ORDEN

		[HttpGet]
		[RequiereOrdenPropia]
		public ActionResult Detalle(Guid id)
		{
			var resultado = _service.ObtenerPorId(
				id, ActorActual());

			if (!resultado.EsExitoso)
				return Fallo(resultado);

			var modelo = _mapper.Map<
				OrdenDetalleViewModel>(resultado.Valor);

			return View(modelo);
		}

		// CONSULTAR RASTREO

		[HttpGet]
		public ActionResult Rastreo(string numero)
		{
			if (string.IsNullOrWhiteSpace(numero))
				return View();

			Guid id;

			var resultado = Guid.TryParse(numero, out id)
				? _service.ObtenerPorId(
					id, ActorActual())
				: _service.ObtenerPorRastreo(
					numero, ActorActual());

			if (!resultado.EsExitoso)
				return Fallo(resultado);

			var modelo = _mapper.Map<
				OrdenDetalleViewModel>(resultado.Valor);

			return View("Detalle", modelo);
		}

		// ENVIAR ORDEN

		[HttpGet]
		[AutorizarRol(Roles = "Administrador,Operador")]
		public ActionResult Enviar(Guid id)
		{
			var resultado = _service.ObtenerPorId(
				id, ActorActual());

			if (!resultado.EsExitoso)
				return Fallo(resultado);

			return View(new EnviarOrdenFormModel
			{
				OrdenId = id,

				Version = Convert.ToBase64String(
					resultado.Valor.RowVersion)
			});
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[AutorizarRol(Roles = "Administrador,Operador")]
		public ActionResult Enviar(EnviarOrdenFormModel model)
		{
			var request = _mapper.Map<
				EnviarOrdenRequest>(model);

			AgregarErrores(_enviar.Validate(request));

			if (!ModelState.IsValid)
			{
				Response.StatusCode = 400;

				Response.TrySkipIisCustomErrors = true;

				return View(model);
			}

			var resultado = _service.Enviar(
				request, ActorActual());

			if (resultado.TipoError == TipoError.Validacion)
			{
				foreach (var error in resultado.Errores)
				{
					foreach (var mensaje in error.Value)
					{
						ModelState.AddModelError(
							error.Key == "RowVersion"
								? "Version"
								: error.Key,
							mensaje);
					}
				}

				ModelState.AddModelError(
					"", resultado.Mensaje);

				Response.StatusCode = 400;

				Response.TrySkipIisCustomErrors = true;

				return View(model);
			}

			return Transicion(
				resultado, request.OrdenId);
		}

		// CAMBIAR ESTADO

		[HttpPost]
		[ValidateAntiForgeryToken]
		[AutorizarRol(Roles = "Administrador,Operador")]
		public ActionResult Cambiar(
			CambiarEstadoFormModel model)
		{
			var request = _mapper.Map<
				CambiarEstadoOrdenRequest>(model);

			AgregarErrores(_cambiar.Validate(request));

			if (!ModelState.IsValid)
			{
				return Fallo(Resultado.Fallido(
					TipoError.Validacion,
					"La solicitud no es válida."));
			}

			var resultado = _service.CambiarEstado(
				request, ActorActual());

			return Transicion(
				resultado, request.OrdenId);
		}

		// METODOS PRIVADOS

		private UsuarioActual ActorActual()
		{
			var roles = new[]
			{
				"Administrador",
				"Operador",
				"Cliente"
			};

			return new UsuarioActual(
				User.Identity.GetUserId(),
				roles.Where(User.IsInRole));
		}

		private void AgregarErrores(
			ValidationResult resultado)
		{
			foreach (var error in resultado.Errors)
			{
				var propiedad =
					error.PropertyName == "RowVersion"
					? "Version"
					: error.PropertyName;

				ModelState.AddModelError(
					propiedad,
					error.ErrorMessage);
			}
		}

		private ActionResult Transicion(
			Resultado resultado, Guid id)
		{
			if (!resultado.EsExitoso)
				return Fallo(resultado);

			Log.Information(
				"Estado actualizado de orden {OrdenId} " +
				"por usuario {Usuario}",
				id,
				User.Identity.GetUserId());

			TempData["Exito"] =
				"Estado actualizado correctamente.";

			return RedirectToAction(
				"Detalle",
				new { id });
		}

		private ActionResult Fallo(Resultado resultado)
		{
			switch (resultado.TipoError)
			{
				case TipoError.NoEncontrado:
					Response.StatusCode = 404;
					break;

				case TipoError.AccesoDenegado:
					Response.StatusCode = 403;
					break;

				case TipoError.Conflicto:
					Response.StatusCode = 409;
					break;

				default:
					Response.StatusCode = 400;
					break;
			}

			Response.TrySkipIisCustomErrors = true;

			Response.SuppressFormsAuthenticationRedirect =
				true;

			return View(
				"Aviso",
				(object)resultado.Mensaje);
		}
	}
}