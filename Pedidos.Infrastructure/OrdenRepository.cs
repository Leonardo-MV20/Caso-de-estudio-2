using System;
using System.Collections.Generic;
using System.Linq;
using Pedidos.Domain.Entities;
using Pedidos.Application.Contractos;

namespace Pedidos.Infrastructure
{
    public sealed class OrdenRepository : IOrdenRepository
    {
        private readonly PedidosDbContext _context;
        
        public OrdenRepository(PedidosDbContext context) 
        { 
            _context = context ?? throw new ArgumentNullException("context"); 
        }

        public Orden ObtenerPorId(Guid id)
        {
            return _context.Ordenes.Find(id);
        }

        public IReadOnlyCollection<Orden> ObtenerTodas() 
        { 
            return _context.Ordenes
                    .AsNoTracking()
                    .OrderByDescending(x => x.FechaCreacion)
                    .ToList()
                    .AsReadOnly(); 
        }

        public void Agregar(Orden orden) 
        { 
            _context.Ordenes.Add(orden); 
        }

        public void GuardarCambios() 
        { 
            _context.SaveChanges(); 
        }
    }
}
