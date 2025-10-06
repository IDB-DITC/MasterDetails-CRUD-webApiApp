using Microsoft.Owin;
using Microsoft.Owin.Cors;
using Microsoft.Owin.Security.OAuth;
using Owin;
using System;
using System.Threading.Tasks;
using System.Web.Http;
using webApiApp.Services;

[assembly: OwinStartup(typeof(webApiApp.AppStartup))]

namespace webApiApp
{
  public class AppStartup
  {
    public void Configuration(IAppBuilder app)
    {
      app.UseCors(CorsOptions.AllowAll);

      OAuthAuthorizationServerOptions options = new OAuthAuthorizationServerOptions()
      {
        AllowInsecureHttp = true,
        TokenEndpointPath = new PathString("/jwt"),
        AccessTokenExpireTimeSpan = TimeSpan.FromDays(7),
        Provider = new AuthProvider()
      };

      app.UseOAuthAuthorizationServer(options);
      app.UseOAuthBearerAuthentication(new OAuthBearerAuthenticationOptions());

      var config = new HttpConfiguration();
      WebApiConfig.Register(config);
    }
  }
}
