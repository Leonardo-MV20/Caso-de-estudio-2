
using System;
using System.Linq;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNet.Identity;
using Pedidos.Application.Contractos;
using Pedidos.Application.Comun;
using Pedidos.Infrastructure.Identity;

namespace Pedidos.Infrastructure
{
	public class Cuentas : ICuentas, IDisposable
	{
		private readonly PedidosDbContext _db;
		private readonly ApplicationUserManager _users;

		public Cuentas(PedidosDbContext db)
		{
			_db = db;
			_users = ApplicationUserManager.Create(db);
		}

		public Resultado Registrar(
			string correo, string password)
		{
			using (var tx = _db.Database.BeginTransaction())
			{
				var usuario = new ApplicationUser
				{
					UserName = correo.Trim(),
					Email = correo.Trim(),
					LockoutEnabled = true
				};

				var resultado = _users.Create(
					usuario, password);

				if (!resultado.Succeeded)
				{
					return Resultado.Fallido(
						TipoError.Validacion,
						"No se pudo registrar. Revise el correo " +
						"y los requisitos de contraseña.");
				}

				var rol = _users.AddToRole(
					usuario.Id, "Cliente");

				if (!rol.Succeeded)
				{
					return Resultado.Fallido(
						TipoError.Validacion,
						"No se pudo asignar el rol.");
				}

				tx.Commit();

				return Resultado.Exitoso(
					"Usuario registrado correctamente.");
			}
		}

		public Resultado<ClaimsIdentity> Autenticar(
			string correo, string password)
		{
			var usuario = _users.FindByEmail(correo.Trim());

			if (usuario != null &&
				!_users.IsLockedOut(usuario.Id))
			{
				if (_users.CheckPassword(usuario, password))
				{
					_users.ResetAccessFailedCount(usuario.Id);

					var identidad = _users.CreateIdentity(
						usuario,
						DefaultAuthenticationTypes.ApplicationCookie);

					return Resultado<ClaimsIdentity>
						.Exitoso(identidad);
				}

				_users.AccessFailed(usuario.Id);
			}

			return Resultado<ClaimsIdentity>.Fallido(
				TipoError.Validacion,
				"Credenciales inválidas o cuenta bloqueada.");
		}

		public IReadOnlyCollection<CuentaDto> Listar()
		{
			return _users.Users.ToList()
				.Select(usuario => new CuentaDto
				{
					Id = usuario.Id,
					Correo = usuario.Email,
					Rol = string.Join(
						", ", _users.GetRoles(usuario.Id))
				})
				.ToList();
		}

		public Resultado CambiarRol(
			string id, string rol, string actor)
		{
			if (!_users.IsInRole(actor, "Administrador"))
			{
				return Resultado.Fallido(
					TipoError.AccesoDenegado,
					"No tiene permisos.");
			}

			var rolesPermitidos = new[]
			{
				"Administrador",
				"Operador",
				"Cliente"
			};

			if (id == actor ||
				!rolesPermitidos.Contains(rol))
			{
				return Resultado.Fallido(
					TipoError.Validacion,
					"Rol o cuenta inválida.");
			}

			var usuario = _users.FindById(id);

			if (usuario == null)
			{
				return Resultado.Fallido(
					TipoError.NoEncontrado,
					"La cuenta no existe.");
			}

			using (var tx = _db.Database.BeginTransaction())
			{
				var actuales = _users.GetRoles(id).ToArray();

				if (!actuales.Contains(rol))
				{
					var agregado = _users.AddToRole(id, rol);

					if (!agregado.Succeeded)
					{
						return Resultado.Fallido(
							TipoError.Conflicto,
							"No se pudo agregar el rol.");
					}
				}

				foreach (var anterior in actuales
					.Where(x => x != rol))
				{
					var eliminado =
						_users.RemoveFromRole(id, anterior);

					if (!eliminado.Succeeded)
					{
						return Resultado.Fallido(
							TipoError.Conflicto,
							"No se pudo actualizar el rol.");
					}
				}

				var sello = _users.UpdateSecurityStamp(id);

				if (!sello.Succeeded)
				{
					return Resultado.Fallido(
						TipoError.Conflicto,
						"No se pudo actualizar la sesión.");
				}

				tx.Commit();

				return Resultado.Exitoso(
					"Rol actualizado correctamente.");
			}
		}

		public bool Vigente(string id, string sello)
		{
			var usuario = _users.FindById(id);

			return usuario != null &&
				!string.IsNullOrEmpty(sello) &&
				usuario.SecurityStamp == sello;
		}

		public void Dispose()
		{
			_users.Dispose();
		}
	}
}
