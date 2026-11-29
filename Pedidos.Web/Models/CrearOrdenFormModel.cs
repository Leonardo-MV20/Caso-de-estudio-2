using System.ComponentModel.DataAnnotations;

namespace Pedidos.Web.Models
{
    public class CrearOrdenFormModel
    {
        [Required(ErrorMessage = "El nombre del cliente es requerido.")]
        [StringLength(150)]
        [Display(Name = "Cliente")]
        public string ClienteNombre { get; set; }
    }
}
