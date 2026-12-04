
using AutoMapper;
using Pedidos.Domain.Entities;

namespace Pedidos.Application.Mappings
{
	public class OrdenMappingProfile : Profile
	{
		public OrdenMappingProfile()
		{
			CreateMap<DetalleOrden, DetalleOrdenDto>();

			CreateMap<Orden, OrdenDto>();
		}
	}
}
