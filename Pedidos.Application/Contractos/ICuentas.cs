
using System.Collections.Generic;
using System.Security.Claims;
using Pedidos.Application.Comun;

namespace Pedidos.Application.Contractos
{
	public class CuentaDto
	{
		public string Id { get; set; }

		public string Correo { get; set; }

		public string Rol { get; set; }
	}

	public interface ICuentas
	{
		Resultado Registrar(
			string correo,
			string password);

		Resultado<ClaimsIdentity> Autenticar(
			string correo,
			string password);

		IReadOnlyCollection<CuentaDto> Listar();

		Resultado CambiarRol(
			string id,
			string rol,
			string actor);

		bool Vigente(
			string id,
			string sello);
	}
}
