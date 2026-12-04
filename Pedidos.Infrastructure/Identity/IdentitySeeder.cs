
using System;
using System.Linq;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace Pedidos.Infrastructure.Identity
{
	public static class IdentitySeeder
	{
		public static void Seed(PedidosDbContext context)
		{
			var roleManager =
				ApplicationRoleManager.Create(context);

			var userManager =
				ApplicationUserManager.Create(context);

			CrearRol(roleManager, "Administrador");
			CrearRol(roleManager, "Operador");
			CrearRol(roleManager, "Cliente");

			CrearUsuario(
				userManager,
				Environment.GetEnvironmentVariable(
					"PEDIDOS_ADMIN_EMAIL"),
				Environment.GetEnvironmentVariable(
					"PEDIDOS_ADMIN_PASSWORD"),
				"Administrador");

			CrearUsuario(
				userManager,
				Environment.GetEnvironmentVariable(
					"PEDIDOS_OPERADOR_EMAIL"),
				Environment.GetEnvironmentVariable(
					"PEDIDOS_OPERADOR_PASSWORD"),
				"Operador");
		}

		private static void CrearRol(
			ApplicationRoleManager roleManager,
			string nombreRol)
		{
			if (!roleManager.RoleExists(nombreRol))
			{
				var resultado = roleManager.Create(
					new IdentityRole(nombreRol));

				ValidarResultado(resultado);
			}
		}

		private static void CrearUsuario(
			ApplicationUserManager userManager,
			string correo,
			string password,
			string rol)
		{
			if (string.IsNullOrWhiteSpace(correo) ||
				string.IsNullOrWhiteSpace(password))
			{
				return;
			}

			correo = correo.Trim();

			var usuario =
				userManager.FindByEmail(correo);

			if (usuario == null)
			{
				usuario = new ApplicationUser
				{
					UserName = correo,
					Email = correo,
					EmailConfirmed = true,
					LockoutEnabled = true
				};

				var resultado = userManager.Create(
					usuario,
					password);

				ValidarResultado(resultado);

				var resultadoRol = userManager.AddToRole(
					usuario.Id,
					rol);

				ValidarResultado(resultadoRol);
			}
			else if (!userManager.IsInRole(usuario.Id, rol))
			{
				throw new InvalidOperationException(
					"La cuenta de semilla ya existe con " +
					"una asignación de rol diferente.");
			}
		}

		private static void ValidarResultado(
			IdentityResult resultado)
		{
			if (!resultado.Succeeded)
			{
				throw new InvalidOperationException(
					"No fue posible completar la configuración " +
					"inicial de Identity. " +
					string.Join("; ", resultado.Errors));
			}
		}
	}
}
