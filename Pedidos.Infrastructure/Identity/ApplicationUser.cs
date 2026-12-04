
using System.Collections.Generic;
using Microsoft.AspNet.Identity.EntityFramework;
using Pedidos.Domain.Entities;

namespace Pedidos.Infrastructure.Identity
{
	public class ApplicationUser : IdentityUser
	{
		public ApplicationUser()
		{
			Ordenes = new List<Orden>();
		}

		public virtual ICollection<Orden> Ordenes
		{
			get;
			set;
		}
	}
}
