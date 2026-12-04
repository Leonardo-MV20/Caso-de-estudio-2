
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pedidos.Application.Comun
{
	public class UsuarioActual
	{
		private readonly HashSet<string> _roles;

		public UsuarioActual(
			string id,
			IEnumerable<string> roles)
		{
			Id = id;

			_roles = new HashSet<string>(
				roles ?? Enumerable.Empty<string>(),
				StringComparer.OrdinalIgnoreCase);
		}

		public string Id { get; private set; }

		public bool EstaAutenticado =>
			!string.IsNullOrWhiteSpace(Id);

		public bool EsAdministrador =>
			_roles.Contains("Administrador");

		public bool EsOperador =>
			_roles.Contains("Operador");

		public bool EsCliente =>
			_roles.Contains("Cliente");

		public bool TieneAcceso =>
			EstaAutenticado &&
			(EsAdministrador || EsOperador || EsCliente);

		public bool PuedeVerTodasLasOrdenes =>
			EstaAutenticado &&
			(EsAdministrador || EsOperador);

		public bool PuedeGestionarOrdenes =>
			EstaAutenticado &&
			(EsAdministrador || EsOperador);

		public bool PuedeCancelar =>
			EstaAutenticado && EsAdministrador;

		public bool PuedeConsultarOrden(string propietarioId)
		{
			if (!TieneAcceso)
				return false;

			if (PuedeVerTodasLasOrdenes)
				return true;

			return EsCliente &&
				string.Equals(
					Id,
					propietarioId,
					StringComparison.Ordinal);
		}
	}
}
