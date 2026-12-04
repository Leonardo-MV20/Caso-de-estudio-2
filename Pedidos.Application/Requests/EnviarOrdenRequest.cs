
using System;

namespace Pedidos.Application.Requests
{
	public class EnviarOrdenRequest
	{
		public Guid OrdenId { get; set; }

		private string _numeroRastreo;

		public string NumeroRastreo
		{
			get => _numeroRastreo;
			set => _numeroRastreo =
				value?.Trim().ToUpperInvariant();
		}

		public byte[] RowVersion { get; set; }
	}
}
