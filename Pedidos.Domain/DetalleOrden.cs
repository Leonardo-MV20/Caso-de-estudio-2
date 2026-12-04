
using System;

namespace Pedidos.Domain.Entities
{
	public class DetalleOrden
	{
		// Constructor requerido por Entity Framework.
		protected DetalleOrden() { }

		public DetalleOrden(Guid ordenId, string producto, int cantidad)
		{
			if (ordenId == Guid.Empty)
				throw new ArgumentException(
					"El identificador de la orden es obligatorio.",
					nameof(ordenId));

			if (string.IsNullOrWhiteSpace(producto))
				throw new ArgumentException(
					"El nombre del producto es obligatorio.",
					nameof(producto));

			if (cantidad < 1 || cantidad > 99)
				throw new ArgumentOutOfRangeException(
					nameof(cantidad),
					"La cantidad debe estar entre 1 y 99.");

			Id = Guid.NewGuid();
			OrdenId = ordenId;
			Producto = producto.Trim();
			Cantidad = cantidad;
		}

		public Guid Id { get; private set; }

		public Guid OrdenId { get; private set; }

		public string Producto { get; private set; }

		public int Cantidad { get; private set; }

		public virtual Orden Orden { get; private set; }
	}
}
