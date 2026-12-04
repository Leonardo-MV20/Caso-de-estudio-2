using System.Collections.Generic;

namespace Pedidos.Web.Models
{
	public class CrearOrdenFormModel
	{
		public string ClienteNombre { get; set; }

		public string DireccionEntrega { get; set; }

		public List<CrearDetalleOrdenFormModel> Detalles
		{
			get;
			set;
		} = new List<CrearDetalleOrdenFormModel>
		{
			new CrearDetalleOrdenFormModel
			{
				Cantidad = 1
			}
		};
	}

	public class CrearDetalleOrdenFormModel
	{
		public string Producto { get; set; }

		public int Cantidad { get; set; }
	}
}