
using System.Data.Entity;
using Microsoft.AspNet.Identity.EntityFramework;
using Pedidos.Domain.Entities;
using Pedidos.Infrastructure.Identity;

namespace Pedidos.Infrastructure
{
	public class PedidosDbContext
		: IdentityDbContext<ApplicationUser>
	{
		public PedidosDbContext()
			: base("PedidosConnection")
		{
		}

		public DbSet<Orden> Ordenes { get; set; }

		public DbSet<DetalleOrden> DetallesOrden
		{
			get;
			set;
		}

		protected override void OnModelCreating(
			DbModelBuilder builder)
		{
			base.OnModelCreating(builder);

			// CONFIGURACION DE ORDENES

			builder.Entity<Orden>()
				.ToTable("Ordenes")
				.HasKey(x => x.Id);

			builder.Entity<Orden>()
				.Property(x => x.ClienteNombre)
				.IsRequired()
				.HasMaxLength(120);

			builder.Entity<Orden>()
				.Property(x => x.DireccionEntrega)
				.IsRequired()
				.HasMaxLength(250);

			builder.Entity<Orden>()
				.Property(x => x.NumeroRastreo)
				.IsOptional()
				.HasMaxLength(50);

			builder.Entity<Orden>()
				.Property(x => x.ApplicationUserId)
				.IsRequired()
				.HasMaxLength(128);

			builder.Entity<Orden>()
				.Property(x => x.RowVersion)
				.IsRowVersion()
				.IsConcurrencyToken();

			// CONFIGURACION DE DETALLES

			builder.Entity<DetalleOrden>()
				.ToTable("DetallesOrden")
				.HasKey(x => x.Id);

			builder.Entity<DetalleOrden>()
				.Property(x => x.Producto)
				.IsRequired();

			builder.Entity<DetalleOrden>()
				.Property(x => x.Cantidad)
				.IsRequired();

			// RELACION ORDEN - DETALLES

			builder.Entity<Orden>()
				.HasMany(x => x.Detalles)
				.WithRequired(x => x.Orden)
				.HasForeignKey(x => x.OrdenId)
				.WillCascadeOnDelete(true);

			// RELACION USUARIO - ORDENES

			builder.Entity<ApplicationUser>()
				.HasMany(x => x.Ordenes)
				.WithRequired()
				.HasForeignKey(x => x.ApplicationUserId)
				.WillCascadeOnDelete(false);
		}
	}
}
