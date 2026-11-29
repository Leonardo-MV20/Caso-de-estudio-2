using Pedidos.Application.Comun;
using System;
using System.Collections.Generic;

namespace Pedidos.Application.Contractos
{
    public interface IOrdenService
    {
        Resultado<Guid> Crear(string clienteNombre);
        Resultado<OrdenDto> ObtenerPorId(Guid ordenId);
        IReadOnlyCollection<OrdenDto> ObtenerTodas();
        Resultado Confirmar(Guid id);
        Resultado IniciarPreparacion(Guid id);
        Resultado Enviar(Guid id, string rastreo);
        Resultado ConfirmarEntrega(Guid id);
    }
}
