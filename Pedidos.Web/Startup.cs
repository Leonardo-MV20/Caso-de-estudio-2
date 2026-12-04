
using System;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Owin;

[assembly: OwinStartup(typeof(Pedidos.Web.Startup))]

namespace Pedidos.Web
{
	public class Startup
	{
		public void Configuration(IAppBuilder app)
		{
			app.UseCookieAuthentication(
				new CookieAuthenticationOptions
				{
					AuthenticationType =
						DefaultAuthenticationTypes.ApplicationCookie,

					LoginPath = new PathString("/Cuenta/Login"),

					CookieHttpOnly = true,

					CookieSecure =
						CookieSecureOption.SameAsRequest,

					ExpireTimeSpan = TimeSpan.FromHours(2),

					SlidingExpiration = true,

					Provider = new CookieAuthenticationProvider
					{
						OnValidateIdentity = contexto =>
						{
							var id =
								contexto.Identity.GetUserId();

							var sello = contexto.Identity
								.FindFirst(
									"AspNet.Identity.SecurityStamp")
								?.Value;

							if (!AutofacConfig.ValidarSesion(
								id, sello))
							{
								contexto.RejectIdentity();

								contexto.OwinContext.Authentication
									.SignOut(
										DefaultAuthenticationTypes
											.ApplicationCookie);
							}

							return Task.FromResult(0);
						}
					}
				});
		}
	}
}
