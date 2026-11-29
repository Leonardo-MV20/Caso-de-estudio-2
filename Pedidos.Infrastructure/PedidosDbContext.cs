using System.Data.Entity;
using Pedidos.Domain.Entities;

namespace Pedidos.Infrastructure
{
    public class PedidosDbContext : DbContext
    {
        public PedidosDbContext() : base("PedidosConnection") { }
        public DbSet<Orden> Ordenes { get; set; }
        protected override void OnModelCreating(DbModelBuilder builder)
        {
            builder.Entity<Orden>().ToTable("Ordenes").HasKey(x => x.Id);
            builder.Entity<Orden>().Property(x => x.ClienteNombre).IsRequired().HasMaxLength(150);
            builder.Entity<Orden>().Property(x => x.NumeroRastreo).HasMaxLength(100);
            base.OnModelCreating(builder);
        }
    }
}
