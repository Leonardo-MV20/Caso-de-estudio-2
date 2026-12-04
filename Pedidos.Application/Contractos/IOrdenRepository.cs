
using Pedidos.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Pedidos.Application.Contractos
{
	public interface IOrdenRepository
	{
		Orden ObtenerPorId(Guid id);

		IReadOnlyCollection<Orden> ObtenerTodas();

		IReadOnlyCollection<Orden> ObtenerPorPropietario(
			string applicationUserId);

		Orden ObtenerPorRastreo(string numeroRastreo);

		bool ExisteNumeroRastreo(
			string numeroRastreo,
			Guid ordenId);

		void Agregar(Orden orden);

		void EstablecerVersionOriginal(
			Orden orden,
			byte[] rowVersion);

		void GuardarCambios();
	}
}
