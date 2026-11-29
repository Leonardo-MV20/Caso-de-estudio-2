using System;
using Pedidos.Domain.Enums;

namespace Pedidos.Domain.Entities
{
    public class Orden
    {
        protected Orden() { }

        public Orden(string clienteNombre) { 
            Id = Guid.NewGuid(); 
            ClienteNombre = clienteNombre; 
            Estado = EstadoOrden.Creada; 
            FechaCreacion = DateTime.UtcNow; 
        }

        public Guid Id { get; private set; }
        public string ClienteNombre { get; private set; }
        public EstadoOrden Estado { get; private set; }
        public string NumeroRastreo { get; private set; }
        public DateTime FechaCreacion { get; private set; }
        public DateTime? FechaEnvio { get; private set; }
        public DateTime? FechaEntrega { get; private set; }
        
        public void Confirmar() 
        { 
            Estado = EstadoOrden.Confirmada; 
        }

        public void IniciarPreparacion() 
        { 
            Estado = EstadoOrden.EnPreparacion; 
        }

        public void Enviar(string rastreo) 
        { 
            Estado = EstadoOrden.Enviada; 
            NumeroRastreo = rastreo; 
            FechaEnvio = DateTime.UtcNow; 
        }

        public void Entregar() 
        { 
            Estado = EstadoOrden.Entregada; 
            FechaEntrega = DateTime.UtcNow; 
        }
    }
}
