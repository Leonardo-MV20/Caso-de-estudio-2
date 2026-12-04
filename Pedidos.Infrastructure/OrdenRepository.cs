
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using Pedidos.Domain.Entities;
using Pedidos.Application.Contractos;
using Pedidos.Application.Comun;

namespace Pedidos.Infrastructure
{
	public sealed class OrdenRepository
		: IOrdenRepository
	{
		private readonly PedidosDbContext _context;

		public OrdenRepository(PedidosDbContext context)
		{
			_context = context ??
				throw new ArgumentNullException(nameof(context));
		}

		// OBTENER ORDEN POR ID

		public Orden ObtenerPorId(Guid id)
		{
			return _context.Ordenes
				.Include(x => x.Detalles)
				.SingleOrDefault(x => x.Id == id);
		}

		// OBTENER TODAS LAS ORDENES

		public IReadOnlyCollection<Orden> ObtenerTodas()
		{
			return _context.Ordenes
				.AsNoTracking()
				.Include(x => x.Detalles)
				.OrderByDescending(x => x.FechaCreacion)
				.ToList()
				.AsReadOnly();
		}

		// OBTENER ORDENES DEL USUARIO

		public IReadOnlyCollection<Orden> ObtenerPorPropietario(
			string applicationUserId)
		{
			if (string.IsNullOrWhiteSpace(applicationUserId))
			{
				return new List<Orden>().AsReadOnly();
			}

			return _context.Ordenes
				.AsNoTracking()
				.Include(x => x.Detalles)
				.Where(x =>
					x.ApplicationUserId == applicationUserId)
				.OrderByDescending(x => x.FechaCreacion)
				.ToList()
				.AsReadOnly();
		}

		// BUSCAR POR NUMERO DE RASTREO

		public Orden ObtenerPorRastreo(
			string numeroRastreo)
		{
			if (string.IsNullOrWhiteSpace(numeroRastreo))
				return null;

			numeroRastreo =
				numeroRastreo.Trim().ToUpperInvariant();

			return _context.Ordenes
				.AsNoTracking()
				.Include(x => x.Detalles)
				.SingleOrDefault(x =>
					x.NumeroRastreo == numeroRastreo);
		}

		// VALIDAR RASTREO DUPLICADO

		public bool ExisteNumeroRastreo(
			string numeroRastreo,
			Guid ordenId)
		{
			if (string.IsNullOrWhiteSpace(numeroRastreo))
				return false;

			numeroRastreo =
				numeroRastreo.Trim().ToUpperInvariant();

			return _context.Ordenes.Any(x =>
				x.NumeroRastreo == numeroRastreo &&
				x.Id != ordenId);
		}

		// AGREGAR ORDEN

		public void Agregar(Orden orden)
		{
			if (orden == null)
				throw new ArgumentNullException(nameof(orden));

			_context.Ordenes.Add(orden);
		}

		// CONTROL DE CONCURRENCIA

		public void EstablecerVersionOriginal(
			Orden orden,
			byte[] rowVersion)
		{
			if (orden == null)
				throw new ArgumentNullException(nameof(orden));

			if (rowVersion == null || rowVersion.Length != 8)
			{
				throw new ArgumentException(
					"La versión de la orden no es válida.",
					nameof(rowVersion));
			}

			_context.Entry(orden)
				.Property(x => x.RowVersion)
				.OriginalValue = rowVersion;
		}

		// GUARDAR CAMBIOS

		public void GuardarCambios()
		{
			try
			{
				_context.SaveChanges();
			}
			catch (DbUpdateConcurrencyException ex)
			{
				throw new ConflictoPersistenciaException(
					"La orden fue modificada por otro usuario. " +
					"Vuelva a cargar la información.",
					ex);
			}
			catch (DbUpdateException ex)
			{
				var sqlException =
					BuscarExcepcionSql(ex);

				if (sqlException != null &&
					(sqlException.Number == 2601 ||
					 sqlException.Number == 2627))
				{
					throw new ConflictoPersistenciaException(
						"Existe un registro duplicado.",
						ex);
				}

				throw;
			}
		}

		private static SqlException BuscarExcepcionSql(
			Exception excepcion)
		{
			while (excepcion != null)
			{
				var sqlException =
					excepcion as SqlException;

				if (sqlException != null)
					return sqlException;

				excepcion = excepcion.InnerException;
			}

			return null;
		}
	}
}
