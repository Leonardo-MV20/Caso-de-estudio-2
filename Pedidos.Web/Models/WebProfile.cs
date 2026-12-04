using System;
using AutoMapper;
using Pedidos.Application;
using Pedidos.Application.Requests;

namespace Pedidos.Web.Models
{
	public class WebProfile : Profile
	{
		public WebProfile()
		{
			CreateMap<
				CrearDetalleOrdenFormModel,
				CrearDetalleOrdenRequest>();

			CreateMap<
				CrearOrdenFormModel,
				CrearOrdenRequest>();

			CreateMap<
				OrdenDto,
				OrdenListadoItemViewModel>();

			CreateMap<
				OrdenDto,
				OrdenDetalleViewModel>();

			CreateMap<
				EnviarOrdenFormModel,
				EnviarOrdenRequest>()
				.ForMember(
					destino => destino.RowVersion,
					opcion => opcion.MapFrom(
						origen => Decodificar(origen.Version)));

			CreateMap<
				CambiarEstadoFormModel,
				CambiarEstadoOrdenRequest>()
				.ForMember(
					destino => destino.RowVersion,
					opcion => opcion.MapFrom(
						origen => Decodificar(origen.Version)));
		}

		private static byte[] Decodificar(string version)
		{
			try
			{
				return Convert.FromBase64String(version ?? "");
			}
			catch (FormatException)
			{
				return null;
			}
		}
	}
}