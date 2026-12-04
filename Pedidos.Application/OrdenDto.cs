using System;
using System.Collections.Generic;
using Pedidos.Domain.Enums;

namespace Pedidos.Application
{
	public class OrdenDto
	{
		public Guid Id { get; set; }
		public string ClienteNombre { get; set; }
		public string DireccionEntrega { get; set; }
		public string ApplicationUserId { get; set; }
		public EstadoOrden Estado { get; set; }
		public string NumeroRastreo { get; set; }
		public DateTime FechaCreacion { get; set; }
		public DateTime? FechaEnvio { get; set; }
		public DateTime? FechaEntrega { get; set; }
		public byte[] RowVersion { get; set; }

		public List<DetalleOrdenDto> Detalles { get; set; }
			= new List<DetalleOrdenDto>();
	}
}
