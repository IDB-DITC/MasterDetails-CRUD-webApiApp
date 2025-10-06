using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using webApiApp.Models;

namespace webApiApp.Controllers
{
  public class AccountController : ApiController
  {
    private EmployeeDb db = new EmployeeDb();

    // GET: api/Account
    public IQueryable<AppUser> GetUsers()
    {
      return db.Users;
    }

    // GET: api/Account/5
    [ResponseType(typeof(AppUser))]
    public async Task<IHttpActionResult> GetAppUser(int id)
    {
      AppUser appUser = await db.Users.FindAsync(id);
      if (appUser == null)
      {
        return NotFound();
      }

      return Ok(appUser);
    }

    // PUT: api/Account/5
    [ResponseType(typeof(void))]
    public async Task<IHttpActionResult> PutAppUser(int id, AppUser appUser)
    {
      if (db.Users.Any(a => a.UserName == appUser.UserName))
      {
        ModelState.AddModelError("user exists", "try another name");
      }
      if (!ModelState.IsValid)
      {
        return BadRequest(ModelState);
      }

      if (id != appUser.UserId)
      {
        return BadRequest();
      }

      db.Entry(appUser).State = EntityState.Modified;

      try
      {
        await db.SaveChangesAsync();
      }
      catch (DbUpdateConcurrencyException)
      {
        if (!AppUserExists(id))
        {
          return NotFound();
        }
        else
        {
          throw;
        }
      }

      return StatusCode(HttpStatusCode.NoContent);
    }

    // POST: api/Account
    [ResponseType(typeof(AppUser))]
    [AllowAnonymous]
    public async Task<IHttpActionResult> PostAppUser(AppUser appUser)
    {
      if (db.Users.Any(a => a.UserName == appUser.UserName))
      {
        ModelState.AddModelError("user exists", "try another name");
      }

      if (!ModelState.IsValid)
      {
        return BadRequest(ModelState);
      }

      db.Users.Add(appUser);
      await db.SaveChangesAsync();

      return CreatedAtRoute("DefaultApi", new { id = appUser.UserId }, appUser);
    }

    // DELETE: api/Account/5
    [ResponseType(typeof(AppUser))]
    public async Task<IHttpActionResult> DeleteAppUser(int id)
    {
      AppUser appUser = await db.Users.FindAsync(id);
      if (appUser == null)
      {
        return NotFound();
      }

      db.Users.Remove(appUser);
      await db.SaveChangesAsync();

      return Ok(appUser);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        db.Dispose();
      }
      base.Dispose(disposing);
    }

    private bool AppUserExists(int id)
    {
      return db.Users.Count(e => e.UserId == id) > 0;
    }
  }
}