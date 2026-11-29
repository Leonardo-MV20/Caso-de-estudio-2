using Pedidos.Application.Comun;
using Pedidos.Application.Contractos;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Application.Servicios
{
    public class OrdenServicio : IOrdenService
    {
        private readonly IOrdenRepository _ordenRepository;

        public OrdenServicio(IOrdenRepository ordenRepository)
        {
            _ordenRepository = ordenRepository ?? throw new ArgumentNullException(nameof(ordenRepository));
        }

        public Resultado<Guid> Crear(string clienteNombre)
        {
            if (string.IsNullOrWhiteSpace(clienteNombre))
            {
                return Resultado<Guid>
                        .Fallido(TipoError.Validacion, "El nombre del cliente no puede estar vacío.");
            }

            var orden = new Orden(clienteNombre);
            _ordenRepository.Agregar(orden);
            _ordenRepository.GuardarCambios();

            return Resultado<Guid>.Exitoso(orden.Id, "La orden fue creada correctamente.");
        }

        public Resultado<OrdenDto> ObtenerPorId(Guid ordenId)
        {
            var orden = _ordenRepository.ObtenerPorId(ordenId);
            if (orden == null)
            {
                return Resultado<OrdenDto>.Fallido(TipoError.NoEncontrado, "La orden no existe.");
            }
            
            return Resultado<OrdenDto>.Exitoso(new OrdenDto
            {
                Id = orden.Id,
                ClienteNombre = orden.ClienteNombre,
                Estado = orden.Estado,
                FechaCreacion = orden.FechaCreacion,
                FechaEnvio = orden.FechaEnvio,
                FechaEntrega = orden.FechaEntrega,
                NumeroRastreo = orden.NumeroRastreo
            });
        }

        public IReadOnlyCollection<OrdenDto> ObtenerTodas()
        {
            return _ordenRepository
                    .ObtenerTodas()
                    .Select(s => new OrdenDto
                    {
                        Id = s.Id,
                        ClienteNombre = s.ClienteNombre,
                        Estado = s.Estado,
                        FechaCreacion = s.FechaCreacion,
                        FechaEnvio = s.FechaEnvio,
                        FechaEntrega = s.FechaEntrega,
                        NumeroRastreo = s.NumeroRastreo
                    }).ToList();
        }

        public Resultado Confirmar(Guid id)
        {
            var resultado = ObtenerOrdenEnEstado(id, EstadoOrden.Creada);
            if (!resultado.EsExitoso)
            {
                return resultado;
            }

            var orden = resultado.Valor;
            orden.Confirmar();
            _ordenRepository.GuardarCambios();

            return Resultado.Exitoso("La orden fue confirmada.");
        }

        public Resultado IniciarPreparacion(Guid id)
        {
            var resultado = ObtenerOrdenEnEstado(id, EstadoOrden.Confirmada);
            if (!resultado.EsExitoso)
            {
                return resultado;
            }

            var orden = resultado.Valor;
            orden.IniciarPreparacion();
            _ordenRepository.GuardarCambios();

            return Resultado.Exitoso("La orden está en preparación.");
        }

        public Resultado Enviar(Guid id, string rastreo)
        {
            if (string.IsNullOrWhiteSpace(rastreo))
            {
                return Resultado.Fallido(
                    TipoError.Validacion,
                    "El número de rastreo es requerido.");
            }

            var resultado = ObtenerOrdenEnEstado(id, EstadoOrden.EnPreparacion);
            if (!resultado.EsExitoso)
            {
                return resultado;
            }

            var orden = resultado.Valor;
            orden.Enviar(rastreo);
            _ordenRepository.GuardarCambios();

            return Resultado.Exitoso("La orden fue enviada y puede rastrearse.");
        }

        public Resultado ConfirmarEntrega(Guid id)
        {
            var resultado = ObtenerOrdenEnEstado(id, EstadoOrden.Enviada);
            if (!resultado.EsExitoso)
            {
                return resultado;
            }

            var orden = resultado.Valor;
            orden.Entregar();
            _ordenRepository.GuardarCambios();

            return Resultado.Exitoso("La entrega fue confirmada.");
        }

        private Resultado<Orden> ObtenerOrdenEnEstado(Guid ordenId, EstadoOrden estadoEsperado)
        {
            var orden = _ordenRepository.ObtenerPorId(ordenId);
            if (orden == null)
            {
                return Resultado<Orden>.Fallido(TipoError.NoEncontrado, "La orden no existe.");
            }

            if (orden.Estado != estadoEsperado)
            {
                return Resultado<Orden>
                        .Fallido(TipoError.Conflicto, $"La orden debe estar en estado {estadoEsperado} para esta operación.");
            }

            return Resultado<Orden>.Exitoso(orden);
        }
    }
}
