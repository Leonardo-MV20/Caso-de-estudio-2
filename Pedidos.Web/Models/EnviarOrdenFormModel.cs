using System;
using Pedidos.Domain.Enums;

namespace Pedidos.Web.Models
{
	public class EnviarOrdenFormModel
	{
		public Guid OrdenId { get; set; }

		public string NumeroRastreo { get; set; }

		public string Version { get; set; }
	}

	public class CambiarEstadoFormModel
	{
		public Guid OrdenId { get; set; }

		public EstadoOrden Estado { get; set; }

		public string Version { get; set; }
	}
}