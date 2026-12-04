using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using Pedidos.Application.Contractos;
using Pedidos.Application.Comun;
using Pedidos.Web.Filters;
using Pedidos.Web.Models;

namespace Pedidos.Web.Controllers
{
	public class CuentaController : Controller
	{
		private readonly ICuentas _cuentas;

		public CuentaController(ICuentas cuentas)
		{
			_cuentas = cuentas;
		}

		[AllowAnonymous]
		[HttpGet]
		public ActionResult Login()
		{
			return View(new CuentaFormModel());
		}

		[AllowAnonymous]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Login(CuentaFormModel model)
		{
			if (!ModelState.IsValid)
				return View(model);

			var resultado = _cuentas.Autenticar(
				model.Correo,
				model.Password);

			if (!resultado.EsExitoso)
			{
				ModelState.AddModelError(
					"", resultado.Mensaje);

				return View(model);
			}

			HttpContext.GetOwinContext()
				.Authentication.SignIn(
					new AuthenticationProperties
					{
						IsPersistent = false
					},
					resultado.Valor);

			TempData["Exito"] = "Sesión iniciada correctamente.";

			return RedirectToAction(
				"Index", "Ordenes");
		}

		[AllowAnonymous]
		[HttpGet]
		public ActionResult Registro()
		{
			return View(new CuentaFormModel());
		}

		[AllowAnonymous]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Registro(CuentaFormModel model)
		{
			if (!ModelState.IsValid)
				return View(model);

			var resultado = _cuentas.Registrar(
				model.Correo,
				model.Password);

			if (!resultado.EsExitoso)
			{
				ModelState.AddModelError(
					"", resultado.Mensaje);

				return View(model);
			}

			TempData["Exito"] =
				"Cuenta creada. Inicie sesión.";

			return RedirectToAction("Login");
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Logout()
		{
			HttpContext.GetOwinContext()
				.Authentication.SignOut(
					DefaultAuthenticationTypes
						.ApplicationCookie);

			TempData["Exito"] = "Sesión cerrada.";

			return RedirectToAction("Login");
		}

		[AutorizarRol(Roles = "Administrador")]
		[HttpGet]
		public ActionResult Usuarios()
		{
			return View(_cuentas.Listar());
		}

		[AutorizarRol(Roles = "Administrador")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Rol(RolFormModel model)
		{
			if (!ModelState.IsValid)
				return new HttpStatusCodeResult(400);

			var resultado = _cuentas.CambiarRol(
				model.Id,
				model.Rol,
				User.Identity.GetUserId());

			if (!resultado.EsExitoso)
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

				ModelState.AddModelError(
					"", resultado.Mensaje);

				return View(
					"Usuarios", _cuentas.Listar());
			}

			TempData["Exito"] =
				"Rol actualizado correctamente.";

			return RedirectToAction("Usuarios");
		}
	}
}