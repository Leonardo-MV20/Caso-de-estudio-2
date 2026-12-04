using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Pedidos.Domain.Enums;

namespace Pedidos.Domain.Entities
{
	public class Orden
	{
		protected Orden()
		{
			Detalles = new List<DetalleOrden>();
		}

		public Orden(
			string clienteNombre,
			string direccionEntrega,
			string applicationUserId) : this()
		{
			if (string.IsNullOrWhiteSpace(clienteNombre))
				throw new ArgumentException(
					"El nombre del cliente es obligatorio.");

			clienteNombre = clienteNombre.Trim();

			if (clienteNombre.Length < 3 || clienteNombre.Length > 120)
				throw new ArgumentException(
					"El nombre debe tener entre 3 y 120 caracteres.");

			if (string.IsNullOrWhiteSpace(direccionEntrega))
				throw new ArgumentException(
					"La dirección de entrega es obligatoria.");

			direccionEntrega = direccionEntrega.Trim();

			if (direccionEntrega.Length < 10 ||
				direccionEntrega.Length > 250)
				throw new ArgumentException(
					"La dirección debe tener entre 10 y 250 caracteres.");

			if (string.IsNullOrWhiteSpace(applicationUserId))
				throw new ArgumentException(
					"La orden debe tener un usuario propietario.");

			Id = Guid.NewGuid();
			ClienteNombre = clienteNombre;
			DireccionEntrega = direccionEntrega;
			ApplicationUserId = applicationUserId;
			Estado = EstadoOrden.Creada;
			FechaCreacion = DateTime.UtcNow;
		}

		public Guid Id { get; private set; }

		public string ClienteNombre { get; private set; }

		public string DireccionEntrega { get; private set; }

		public string ApplicationUserId { get; private set; }

		public EstadoOrden Estado { get; private set; }

		public string NumeroRastreo { get; private set; }

		public DateTime FechaCreacion { get; private set; }

		public DateTime? FechaEnvio { get; private set; }

		public DateTime? FechaEntrega { get; private set; }

		[Timestamp]
		public byte[] RowVersion { get; private set; }

		public virtual ICollection<DetalleOrden> Detalles
		{
			get;
			private set;
		}

		public void AgregarDetalle(string producto, int cantidad)
		{
			ValidarEstado(EstadoOrden.Creada);

			var detalle = new DetalleOrden(Id, producto, cantidad);

			Detalles.Add(detalle);
		}

		public void Confirmar()
		{
			ValidarEstado(EstadoOrden.Creada);

			if (Detalles.Count == 0)
				throw new InvalidOperationException(
					"La orden debe contener al menos un producto.");

			Estado = EstadoOrden.Confirmada;
		}

		public void IniciarPreparacion()
		{
			ValidarEstado(EstadoOrden.Confirmada);

			Estado = EstadoOrden.EnPreparacion;
		}

		public void Enviar(string rastreo)
		{
			ValidarEstado(EstadoOrden.EnPreparacion);

			if (string.IsNullOrWhiteSpace(rastreo))
				throw new ArgumentException(
					"El número de rastreo es obligatorio.");

			rastreo = rastreo.Trim().ToUpperInvariant();

			if (rastreo.Length < 6 || rastreo.Length > 50)
				throw new ArgumentException(
					"El número de rastreo debe tener entre 6 y 50 caracteres.");

			NumeroRastreo = rastreo;
			Estado = EstadoOrden.Enviada;
			FechaEnvio = DateTime.UtcNow;
		}

		public void Entregar()
		{
			ValidarEstado(EstadoOrden.Enviada);

			Estado = EstadoOrden.Entregada;
			FechaEntrega = DateTime.UtcNow;
		}

		public void Cancelar()
		{
			if (Estado != EstadoOrden.Creada &&
				Estado != EstadoOrden.Confirmada &&
				Estado != EstadoOrden.EnPreparacion)
			{
				throw new InvalidOperationException(
					"No se puede cancelar una orden en su estado actual.");
			}

			Estado = EstadoOrden.Cancelada;
		}

		private void ValidarEstado(EstadoOrden estadoEsperado)
		{
			if (Estado != estadoEsperado)
			{
				throw new InvalidOperationException(
					$"La orden debe estar en estado {estadoEsperado} " +
					"para realizar esta operación.");
			}
		}
	}
}
