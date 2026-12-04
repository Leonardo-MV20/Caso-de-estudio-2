
using System.Data.Entity.Migrations;
using Pedidos.Infrastructure.Identity;

namespace Pedidos.Infrastructure.Migrations
{
	internal sealed class Configuration
		: DbMigrationsConfiguration<PedidosDbContext>
	{
		public Configuration()
		{
			AutomaticMigrationsEnabled = false;
			AutomaticMigrationDataLossAllowed = false;
		}

		protected override void Seed(PedidosDbContext context)
		{
			IdentitySeeder.Seed(context);
		}
	}
}
