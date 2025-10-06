using Microsoft.Owin.Security.OAuth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using webApiApp.Models;

namespace webApiApp.Services
{
  public class AuthProvider:OAuthAuthorizationServerProvider
  {

    public override async  Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
    {
       context.Validated();
    }

    public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
    {
      EmployeeDb db = new EmployeeDb();

      var user  = db.Users.SingleOrDefault(u => u.UserName == context.UserName && u.Password == context.Password);

      if(user is null)
      {
        context.SetError("Invalid credentials");  
      }
      else
      {
        var identity = new ClaimsIdentity(context.Options.AuthenticationType);

        identity.AddClaim(new Claim(ClaimTypes.Name, user.UserName));
        //identity.AddClaim(new Claim(ClaimTypes.Role, "user"));
        //identity.AddClaim(new Claim(ClaimTypes.Email, user.UserName));
        identity.AddClaim(new Claim(ClaimTypes.Sid, Guid.NewGuid().ToString()));

        context.Validated(identity);
      }

    }

  }
}