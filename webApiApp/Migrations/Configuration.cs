namespace webApiApp.Migrations
{
  using System;
  using System.Data.Entity;
  using System.Data.Entity.Migrations;
  using System.Linq;

  internal sealed class Configuration : DbMigrationsConfiguration<webApiApp.Models.EmployeeDb>
  {
    public Configuration()
    {
      AutomaticMigrationsEnabled = false;
    }

    protected override void Seed(webApiApp.Models.EmployeeDb context)
    {
      //  This method will be called after migrating to the latest version.

      //  You can use the DbSet<T>.AddOrUpdate() helper extension method
      //  to avoid creating duplicate seed data.


      context.Departments.AddOrUpdate(new Models.Department() { Name = "HR" });
      context.Departments.AddOrUpdate(new Models.Department() { Name = "Accounts" });
      context.Departments.AddOrUpdate(new Models.Department() { Name = "Sales" });

      context.Departments.AddOrUpdate(new Models.Department() { Name = "Support" });




      context.Users.AddOrUpdate(new Models.AppUser()
      {
        UserName = "Admin", Password ="Admin@123"
      });
      context.Users.AddOrUpdate(new Models.AppUser()
      {
        UserName = "DITC",
        Password = "ditc@123"
      });
    }
  }
}
