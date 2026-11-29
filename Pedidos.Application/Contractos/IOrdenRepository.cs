using Pedidos.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Pedidos.Application.Contractos
{
    public interface IOrdenRepository
    {
        Orden ObtenerPorId(Guid id);
        IReadOnlyCollection<Orden> ObtenerTodas();
        void Agregar(Orden orden);
        void GuardarCambios();
    }
}
