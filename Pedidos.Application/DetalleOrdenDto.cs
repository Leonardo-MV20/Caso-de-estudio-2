
using System;

namespace Pedidos.Application
{
	public class DetalleOrdenDto
	{
		public Guid Id { get; set; }
		public string Producto { get; set; }
		public int Cantidad { get; set; }
	}
}
