namespace Pedidos.Infrastructure.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgregarIdentityYPropietarioOrden : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DetallesOrden",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        OrdenId = c.Guid(nullable: false),
                        Producto = c.String(nullable: false),
                        Cantidad = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Ordenes", t => t.OrdenId, cascadeDelete: true)
                .Index(t => t.OrdenId);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            AddColumn("dbo.Ordenes", "DireccionEntrega", c => c.String(nullable: false, maxLength: 250));
            AddColumn("dbo.Ordenes", "ApplicationUserId", c => c.String(nullable: false, maxLength: 128));
            AddColumn("dbo.Ordenes", "RowVersion", c => c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"));
            AlterColumn("dbo.Ordenes", "ClienteNombre", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Ordenes", "NumeroRastreo", c => c.String(maxLength: 50));
            CreateIndex("dbo.Ordenes", "ApplicationUserId");
            AddForeignKey("dbo.Ordenes", "ApplicationUserId", "dbo.AspNetUsers", "Id");

			Sql(@"
    CREATE UNIQUE INDEX UX_Ordenes_NumeroRastreo
    ON dbo.Ordenes (NumeroRastreo)
    WHERE NumeroRastreo IS NOT NULL;
");

		}

		public override void Down()
		{
			Sql(@"
        DROP INDEX UX_Ordenes_NumeroRastreo
        ON dbo.Ordenes;
    ");

			DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
			DropForeignKey("dbo.Ordenes", "ApplicationUserId", "dbo.AspNetUsers");
			DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
			DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
			DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
			DropForeignKey("dbo.DetallesOrden", "OrdenId", "dbo.Ordenes");

			DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
			DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
			DropIndex("dbo.AspNetUsers", "UserNameIndex");
			DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
			DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
			DropIndex("dbo.AspNetRoles", "RoleNameIndex");
			DropIndex("dbo.Ordenes", new[] { "ApplicationUserId" });
			DropIndex("dbo.DetallesOrden", new[] { "OrdenId" });

			AlterColumn("dbo.Ordenes", "NumeroRastreo",
				c => c.String(maxLength: 100));

			AlterColumn("dbo.Ordenes", "ClienteNombre",
				c => c.String(nullable: false, maxLength: 150));

			DropColumn("dbo.Ordenes", "RowVersion");
			DropColumn("dbo.Ordenes", "ApplicationUserId");
			DropColumn("dbo.Ordenes", "DireccionEntrega");

			DropTable("dbo.AspNetUserLogins");
			DropTable("dbo.AspNetUserClaims");
			DropTable("dbo.AspNetUsers");
			DropTable("dbo.AspNetUserRoles");
			DropTable("dbo.AspNetRoles");
			DropTable("dbo.DetallesOrden");
		}
	}
}
