using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Pedidos.Application;
using Pedidos.Domain.Enums;

namespace Pedidos.Web.Models
{
	public class OrdenListadoItemViewModel
	{
		public Guid Id { get; set; }

		public string ClienteNombre { get; set; }

		public EstadoOrden Estado { get; set; }

		public string NumeroRastreo { get; set; }
	}

	public class OrdenDetalleViewModel
		: OrdenListadoItemViewModel
	{
		public string DireccionEntrega { get; set; }

		public DateTime FechaCreacion { get; set; }

		public DateTime? FechaEnvio { get; set; }

		public DateTime? FechaEntrega { get; set; }

		public byte[] RowVersion { get; set; }

		public List<DetalleOrdenDto> Detalles
		{
			get;
			set;
		}
	}

	public class CuentaFormModel
	{
		[Required(ErrorMessage = "El correo es obligatorio.")]
		[EmailAddress(ErrorMessage = "Correo inválido.")]
		[Display(Name = "Correo electrónico")]
		public string Correo { get; set; }

		[Required(ErrorMessage = "La contraseña es obligatoria.")]
		[DataType(DataType.Password)]
		[Display(Name = "Contraseña")]
		public string Password { get; set; }
	}

	public class RolFormModel
	{
		[Required]
		public string Id { get; set; }

		[Required]
		public string Rol { get; set; }
	}
}