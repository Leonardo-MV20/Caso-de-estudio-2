using System;
using System.Web.Mvc;
using Pedidos.Application.Comun;
using Pedidos.Application.Contractos;
using Pedidos.Web.Models;

namespace Pedidos.Web.Controllers
{
    public class OrdenesController : Controller
    {
        private readonly IOrdenService _service;
        
        public OrdenesController(IOrdenService service) 
        { 
            _service = service; 
        }

        public ActionResult Index() 
        { 
            return View(_service.ObtenerTodas()); 
        }

        [HttpGet] 
        public ActionResult Crear() 
        { 
            return View(new CrearOrdenFormModel()); 
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Crear(CrearOrdenFormModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var resultado = _service.Crear(model.ClienteNombre);

            if (!resultado.EsExitoso) 
            { 
                ModelState.AddModelError("", resultado.Mensaje); 
                return View(model); 
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Detalle), new { id = resultado.Valor });
        }

        public ActionResult Detalle(Guid? id)
        {
            if (!id.HasValue || id.Value == Guid.Empty)
            {
                return new HttpStatusCodeResult(400, "Identificador de orden inválido.");
            }

            var resultado = _service.ObtenerPorId(id.Value);

            if (!resultado.EsExitoso)
            {
                return HttpNotFound();
            }

            ViewBag.TituloPagina = "Detalle de orden";

            ViewData["AyudaRastreo"] =
                "El número lo proporciona la empresa de transporte.";

            return View(resultado.Valor);
        }

        [HttpPost, ValidateAntiForgeryToken] 
        public ActionResult Confirmar(Guid id) 
        { 
            return Transicion(_service.Confirmar(id), id); 
        }

        [HttpPost, ValidateAntiForgeryToken] 
        public ActionResult IniciarPreparacion(Guid id) 
        { 
            return Transicion(_service.IniciarPreparacion(id), id); 
        }

        [HttpGet] 
        public ActionResult Enviar(Guid id) 
        { 
            return View(new EnviarOrdenFormModel { OrdenId = id }); 
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Enviar(EnviarOrdenFormModel model)
        {
            if (!ModelState.IsValid) return View(model);
            return Transicion(_service.Enviar(model.OrdenId, model.NumeroRastreo), model.OrdenId);
        }

        [HttpPost, ValidateAntiForgeryToken] 
        public ActionResult ConfirmarEntrega(Guid id) 
        { 
            return Transicion(_service.ConfirmarEntrega(id), id); 
        }

        private ActionResult Transicion(Resultado resultado, Guid id)
        {
            if (resultado.TipoError == TipoError.NoEncontrado)
            {
                return HttpNotFound();
            }

            TempData[resultado.EsExitoso ? "Exito" : "Error"] = resultado.Mensaje;
            return RedirectToAction(nameof(Detalle), new { id });
        }
    }
}
