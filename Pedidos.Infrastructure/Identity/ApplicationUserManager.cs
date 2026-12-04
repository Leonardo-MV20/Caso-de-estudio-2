
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace Pedidos.Infrastructure.Identity
{
	public class ApplicationUserManager
		: UserManager<ApplicationUser>
	{
		public ApplicationUserManager(
			IUserStore<ApplicationUser> store)
			: base(store)
		{
			UserValidator =
				new UserValidator<ApplicationUser>(this)
				{
					AllowOnlyAlphanumericUserNames = false,
					RequireUniqueEmail = true
				};

			PasswordValidator = new PasswordValidator
			{
				RequiredLength = 8,
				RequireNonLetterOrDigit = true,
				RequireDigit = true,
				RequireLowercase = true,
				RequireUppercase = true
			};

			UserLockoutEnabledByDefault = true;

			DefaultAccountLockoutTimeSpan =
				System.TimeSpan.FromMinutes(10);

			MaxFailedAccessAttemptsBeforeLockout = 5;
		}

		public static ApplicationUserManager Create(
			PedidosDbContext context)
		{
			return new ApplicationUserManager(
				new UserStore<ApplicationUser>(context));
		}
	}
}
