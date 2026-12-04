using System.Collections.Generic;
namespace Pedidos.Application.Comun
{
	public enum TipoError
	{
		Ninguno = 0,
		Validacion = 1,
		NoEncontrado = 2,
		Conflicto = 3,
		AccesoDenegado = 4
	}

	public class Resultado
	{
		protected Resultado(
			bool esExitoso,
			TipoError tipoError,
			string mensaje)
		{
			EsExitoso = esExitoso;
			TipoError = tipoError;
			Mensaje = mensaje;
		}

		public bool EsExitoso { get; private set; }

		public TipoError TipoError { get; private set; }

		public string Mensaje { get; private set; }

		public IDictionary<string, string[]> Errores
		{
			get;
			protected set;
		} = new Dictionary<string, string[]>();

		public static Resultado Exitoso(string mensaje = null)
		{
			return new Resultado(
				true, TipoError.Ninguno, mensaje);
		}

		public static Resultado Fallido(
			TipoError tipoError,
			string mensaje,
			IDictionary<string, string[]> errores = null)
		{
			return new Resultado(false, tipoError, mensaje)
			{
				Errores = errores ??
					new Dictionary<string, string[]>()
			};
		}
	}

	public sealed class Resultado<T> : Resultado
	{
		private Resultado(
			bool esExitoso,
			TipoError tipoError,
			string mensaje,
			T valor)
			: base(esExitoso, tipoError, mensaje)
		{
			Valor = valor;
		}

		public T Valor { get; private set; }

		public static Resultado<T> Exitoso(
			T valor,
			string mensaje = null)
		{
			return new Resultado<T>(
				true, TipoError.Ninguno, mensaje, valor);
		}

		public new static Resultado<T> Fallido(
			TipoError tipoError,
			string mensaje,
			IDictionary<string, string[]> errores = null)
		{
			return new Resultado<T>(
				false, tipoError, mensaje, default(T))
			{
				Errores = errores ??
					new Dictionary<string, string[]>()
			};
		}
	}
}
