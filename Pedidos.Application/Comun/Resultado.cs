using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Application.Comun
{
    public enum TipoError
    {
        Validacion = 1,
        NoEncontrado = 2,
        Conflicto = 3,
    }

    public class Resultado
    {
        protected Resultado(bool esExitoso, TipoError tipoError, string mensaje)
        {
            EsExitoso = esExitoso;
            TipoError = tipoError;
            Mensaje = mensaje;
        }

        public bool EsExitoso { get; private set; }
        public TipoError TipoError { get; private set; }
        public string Mensaje { get; private set; }

        public static Resultado Exitoso(string mensaje = null)
        {
            return new Resultado(true, default, mensaje);
        }

        public static Resultado Fallido(TipoError tipoError, string mensaje)
        {
            return new Resultado(false, tipoError, mensaje);
        }
    }

    public sealed class Resultado<T> : Resultado
    {
        private Resultado(bool esExitoso, TipoError tipoError, string mensaje, T valor)
            : base(esExitoso, tipoError, mensaje)
        {
            Valor = valor;
        }

        public T Valor { get; private set; }

        public static Resultado<T> Exitoso(T valor, string mensaje = null)
        {
            return new Resultado<T>(true, default, mensaje, valor);
        }

        public static Resultado<T> Fallido(TipoError tipoError, string mensaje)
        {
            return new Resultado<T>(false, tipoError, mensaje, default);
        }
    }
}
