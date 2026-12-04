
using System;

namespace Pedidos.Application.Comun
{
	public class ConflictoPersistenciaException : Exception
	{
		public ConflictoPersistenciaException(string mensaje)
			: base(mensaje)
		{
		}

		public ConflictoPersistenciaException(
			string mensaje,
			Exception innerException)
			: base(mensaje, innerException)
		{
		}
	}
}
