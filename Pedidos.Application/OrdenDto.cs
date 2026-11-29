using System;
using Pedidos.Domain;
using Pedidos.Domain.Enums;

namespace Pedidos.Application
{
    public class OrdenDto
    {
        public Guid Id { get; set; }
        public string ClienteNombre { get; set; }
        public EstadoOrden Estado { get; set; }
        public string NumeroRastreo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaEnvio { get; set; }
        public DateTime? FechaEntrega { get; set; }
    }
}
