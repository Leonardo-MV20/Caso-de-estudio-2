
using System;
using System.Collections.Generic;
using Pedidos.Application.Comun;
using Pedidos.Application.Requests;

namespace Pedidos.Application.Contractos
{
	public interface IOrdenService
	{
		Resultado<Guid> Crear(
			CrearOrdenRequest request,
			UsuarioActual usuario);

		Resultado<OrdenDto> ObtenerPorId(
			Guid ordenId,
			UsuarioActual usuario);

		IReadOnlyCollection<OrdenDto> ObtenerTodas(
			UsuarioActual usuario);

		Resultado<OrdenDto> ObtenerPorRastreo(
			string numeroRastreo,
			UsuarioActual usuario);

		Resultado CambiarEstado(
			CambiarEstadoOrdenRequest request,
			UsuarioActual usuario);

		Resultado Enviar(
			EnviarOrdenRequest request,
			UsuarioActual usuario);
	}
}
