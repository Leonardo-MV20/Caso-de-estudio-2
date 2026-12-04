
using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Pedidos.Application.Comun;
using Pedidos.Application.Contractos;
using Pedidos.Application.Requests;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Enums;

namespace Pedidos.Application.Servicios
{
	public class OrdenServicio : IOrdenService
	{
		private readonly IOrdenRepository _ordenRepository;
		private readonly IMapper _mapper;

		private readonly IValidator<CrearOrdenRequest>
			_crearValidator;

		private readonly IValidator<EnviarOrdenRequest>
			_enviarValidator;

		private readonly IValidator<CambiarEstadoOrdenRequest>
			_cambiarEstadoValidator;

		public OrdenServicio(
			IOrdenRepository ordenRepository,
			IMapper mapper,
			IValidator<CrearOrdenRequest> crearValidator,
			IValidator<EnviarOrdenRequest> enviarValidator,
			IValidator<CambiarEstadoOrdenRequest> cambiarEstadoValidator)
		{
			_ordenRepository = ordenRepository ??
				throw new ArgumentNullException(nameof(ordenRepository));

			_mapper = mapper ??
				throw new ArgumentNullException(nameof(mapper));

			_crearValidator = crearValidator ??
				throw new ArgumentNullException(nameof(crearValidator));

			_enviarValidator = enviarValidator ??
				throw new ArgumentNullException(nameof(enviarValidator));

			_cambiarEstadoValidator = cambiarEstadoValidator ??
				throw new ArgumentNullException(
					nameof(cambiarEstadoValidator));
		}

		// CREAR ORDEN

		public Resultado<Guid> Crear(
			CrearOrdenRequest request,
			UsuarioActual usuario)
		{
			if (usuario == null || !usuario.TieneAcceso)
			{
				return Resultado<Guid>.Fallido(
					TipoError.AccesoDenegado,
					"Debe iniciar sesión para crear una orden.");
			}

			if (request == null)
			{
				return Resultado<Guid>.Fallido(
					TipoError.Validacion,
					"Los datos de la orden son obligatorios.");
			}

			var validacion = _crearValidator.Validate(request);

			if (!validacion.IsValid)
			{
				return Resultado<Guid>.Fallido(
					TipoError.Validacion,
					"Revise los datos ingresados.",
					ObtenerErrores(validacion));
			}

			var orden = new Orden(
				request.ClienteNombre,
				request.DireccionEntrega,
				usuario.Id);

			foreach (var detalle in request.Detalles)
			{
				orden.AgregarDetalle(
					detalle.Producto,
					detalle.Cantidad);
			}

			_ordenRepository.Agregar(orden);

			try
			{
				_ordenRepository.GuardarCambios();

				return Resultado<Guid>.Exitoso(
					orden.Id,
					"La orden fue creada correctamente.");
			}
			catch (ConflictoPersistenciaException)
			{
				return Resultado<Guid>.Fallido(
					TipoError.Conflicto,
					"No fue posible guardar la orden. Intente nuevamente.");
			}
		}

		// CONSULTAR TODAS LAS ORDENES

		public IReadOnlyCollection<OrdenDto> ObtenerTodas(
			UsuarioActual usuario)
		{
			if (usuario == null || !usuario.TieneAcceso)
				return new List<OrdenDto>();

			IReadOnlyCollection<Orden> ordenes;

			if (usuario.PuedeVerTodasLasOrdenes)
			{
				ordenes = _ordenRepository.ObtenerTodas();
			}
			else
			{
				ordenes = _ordenRepository.ObtenerPorPropietario(
					usuario.Id);
			}

			return _mapper.Map<List<OrdenDto>>(ordenes);
		}

		// CONSULTAR POR IDENTIFICADOR

		public Resultado<OrdenDto> ObtenerPorId(
			Guid ordenId,
			UsuarioActual usuario)
		{
			if (usuario == null || !usuario.TieneAcceso)
			{
				return Resultado<OrdenDto>.Fallido(
					TipoError.AccesoDenegado,
					"No tiene permisos para realizar esta consulta.");
			}

			if (ordenId == Guid.Empty)
			{
				return Resultado<OrdenDto>.Fallido(
					TipoError.Validacion,
					"El identificador de la orden no es válido.");
			}

			var orden = _ordenRepository.ObtenerPorId(ordenId);

			return ConstruirResultadoConsulta(orden, usuario);
		}

		// CONSULTAR POR NUMERO DE RASTREO

		public Resultado<OrdenDto> ObtenerPorRastreo(
			string numeroRastreo,
			UsuarioActual usuario)
		{
			if (usuario == null || !usuario.TieneAcceso)
			{
				return Resultado<OrdenDto>.Fallido(
					TipoError.AccesoDenegado,
					"No tiene permisos para realizar esta consulta.");
			}

			numeroRastreo =
				numeroRastreo?.Trim().ToUpperInvariant();

			if (string.IsNullOrWhiteSpace(numeroRastreo) ||
				numeroRastreo.Length < 6 ||
				numeroRastreo.Length > 50)
			{
				return Resultado<OrdenDto>.Fallido(
					TipoError.Validacion,
					"Ingrese un número de rastreo válido.");
			}

			var orden = _ordenRepository.ObtenerPorRastreo(
				numeroRastreo);

			return ConstruirResultadoConsulta(orden, usuario);
		}

		// CAMBIAR ESTADO

		public Resultado CambiarEstado(
			CambiarEstadoOrdenRequest request,
			UsuarioActual usuario)
		{
			if (usuario == null ||
				!usuario.PuedeGestionarOrdenes)
			{
				return Resultado.Fallido(
					TipoError.AccesoDenegado,
					"No tiene permisos para modificar órdenes.");
			}

			if (request == null)
			{
				return Resultado.Fallido(
					TipoError.Validacion,
					"La solicitud no es válida.");
			}

			var validacion =
				_cambiarEstadoValidator.Validate(request);

			if (!validacion.IsValid)
			{
				return Resultado.Fallido(
					TipoError.Validacion,
					"Revise los datos ingresados.",
					ObtenerErrores(validacion));
			}

			if (request.Estado == EstadoOrden.Cancelada &&
				!usuario.PuedeCancelar)
			{
				return Resultado.Fallido(
					TipoError.AccesoDenegado,
					"Solo el administrador puede cancelar órdenes.");
			}

			var orden = _ordenRepository.ObtenerPorId(
				request.OrdenId);

			if (orden == null)
			{
				return Resultado.Fallido(
					TipoError.NoEncontrado,
					"La orden no existe.");
			}

			if (!VersionCoincide(orden, request.RowVersion))
			{
				return Resultado.Fallido(
					TipoError.Conflicto,
					"La orden fue modificada. Vuelva a cargarla.");
			}

			try
			{
				switch (request.Estado)
				{
					case EstadoOrden.Confirmada:
						orden.Confirmar();
						break;

					case EstadoOrden.EnPreparacion:
						orden.IniciarPreparacion();
						break;

					case EstadoOrden.Entregada:
						orden.Entregar();
						break;

					case EstadoOrden.Cancelada:
						orden.Cancelar();
						break;

					case EstadoOrden.Enviada:
						return Resultado.Fallido(
							TipoError.Validacion,
							"Debe indicar un número de rastreo para enviar.");

					default:
						return Resultado.Fallido(
							TipoError.Conflicto,
							"La transición solicitada no está permitida.");
				}
			}
			catch (InvalidOperationException ex)
			{
				// Mensaje generado por las reglas de Domain.
				return Resultado.Fallido(
					TipoError.Conflicto,
					ex.Message);
			}

			return GuardarModificacion(
				orden,
				request.RowVersion,
				"El estado de la orden fue actualizado.");
		}

		// ENVIAR ORDEN

		public Resultado Enviar(
			EnviarOrdenRequest request,
			UsuarioActual usuario)
		{
			if (usuario == null ||
				!usuario.PuedeGestionarOrdenes)
			{
				return Resultado.Fallido(
					TipoError.AccesoDenegado,
					"No tiene permisos para enviar órdenes.");
			}

			if (request == null)
			{
				return Resultado.Fallido(
					TipoError.Validacion,
					"La solicitud no es válida.");
			}

			var validacion = _enviarValidator.Validate(request);

			if (!validacion.IsValid)
			{
				return Resultado.Fallido(
					TipoError.Validacion,
					"Revise los datos ingresados.",
					ObtenerErrores(validacion));
			}

			var orden = _ordenRepository.ObtenerPorId(
				request.OrdenId);

			if (orden == null)
			{
				return Resultado.Fallido(
					TipoError.NoEncontrado,
					"La orden no existe.");
			}

			if (!VersionCoincide(orden, request.RowVersion))
			{
				return Resultado.Fallido(
					TipoError.Conflicto,
					"La orden fue modificada. Vuelva a cargarla.");
			}

			if (orden.Estado != EstadoOrden.EnPreparacion)
			{
				return Resultado.Fallido(
					TipoError.Conflicto,
					"La orden debe estar en preparación para enviarse.");
			}

			if (_ordenRepository.ExisteNumeroRastreo(
				request.NumeroRastreo,
				request.OrdenId))
			{
				return Resultado.Fallido(
					TipoError.Conflicto,
					"El número de rastreo ya está registrado.");
			}

			try
			{
				orden.Enviar(request.NumeroRastreo);
			}
			catch (InvalidOperationException ex)
			{
				return Resultado.Fallido(
					TipoError.Conflicto,
					ex.Message);
			}

			return GuardarModificacion(
				orden,
				request.RowVersion,
				"La orden fue enviada y puede rastrearse.");
		}

		// METODOS PRIVADOS

		private Resultado<OrdenDto> ConstruirResultadoConsulta(
			Orden orden,
			UsuarioActual usuario)
		{
			if (orden == null)
			{
				return Resultado<OrdenDto>.Fallido(
					TipoError.NoEncontrado,
					"La orden no existe.");
			}

			if (!usuario.PuedeConsultarOrden(
				orden.ApplicationUserId))
			{
				return Resultado<OrdenDto>.Fallido(
					TipoError.NoEncontrado,
					"La orden no existe.");
			}

			return Resultado<OrdenDto>.Exitoso(
				_mapper.Map<OrdenDto>(orden));
		}

		private Resultado GuardarModificacion(
			Orden orden,
			byte[] rowVersion,
			string mensaje)
		{
			try
			{
				_ordenRepository.EstablecerVersionOriginal(
					orden,
					rowVersion);

				_ordenRepository.GuardarCambios();

				return Resultado.Exitoso(mensaje);
			}
			catch (ConflictoPersistenciaException)
			{
				return Resultado.Fallido(
					TipoError.Conflicto,
					"La orden presenta un conflicto de actualización " +
					"o de rastreo. Vuelva a cargarla.");
			}
		}

		private static bool VersionCoincide(
			Orden orden,
			byte[] version)
		{
			return orden.RowVersion != null &&
				version != null &&
				orden.RowVersion.SequenceEqual(version);
		}

		private static IDictionary<string, string[]> ObtenerErrores(
			ValidationResult validacion)
		{
			return validacion.Errors
				.GroupBy(error => error.PropertyName)
				.ToDictionary(
					grupo => grupo.Key,
					grupo => grupo
						.Select(error => error.ErrorMessage)
						.Distinct()
						.ToArray());
		}
	}
}
