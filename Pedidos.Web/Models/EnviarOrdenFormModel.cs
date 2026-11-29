using System;
using System.ComponentModel.DataAnnotations;

namespace Pedidos.Web.Models
{
    public class EnviarOrdenFormModel
    {
        [Required] public Guid OrdenId { get; set; }
        [Required(ErrorMessage = "El número de rastreo es requerido.")]
        [StringLength(100)]
        [Display(Name = "Número de rastreo")]
        public string NumeroRastreo { get; set; }
    }
}
