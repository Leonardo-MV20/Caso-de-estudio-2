
using System;
using Pedidos.Domain.Enums;

namespace Pedidos.Application.Requests
{
	public class CambiarEstadoOrdenRequest
	{
		public Guid OrdenId { get; set; }

		public EstadoOrden Estado { get; set; }

		public byte[] RowVersion { get; set; }
	}
}
