
using System.Collections.Generic;

namespace Pedidos.Application.Requests
{
	public class CrearOrdenRequest
	{
		public string ClienteNombre { get; set; }

		public string DireccionEntrega { get; set; }

		public List<CrearDetalleOrdenRequest> Detalles { get; set; }
			= new List<CrearDetalleOrdenRequest>();
	}
}
