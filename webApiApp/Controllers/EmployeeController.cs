using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using webApiApp.Models;

namespace webApiApp.Controllers
{
  [Authorize]
  public class EmployeeController : ApiController
  {

    private readonly EmployeeDb db = new EmployeeDb();



    public IHttpActionResult GetAllEmployee()
    {
      var data = db.Employees.Include(a => a.Experiences).Include(a=> a.Department);
      return Ok(data);
    }

    public IHttpActionResult GetEmployee(int? id)
    {

      if (id is null)
        return BadRequest("ID is required");


      var data = db.Employees.Include(a => a.Experiences).Include(a => a.Department).FirstOrDefault(d=> d.EmpId == id);
      return Ok(data);
    }


    [HttpPost]
    public IHttpActionResult SaveData(Employee employee)
    {
      if(ModelState.IsValid)
      {
        var emp = db.Employees.OrderByDescending(e => e.EmpId).FirstOrDefault();

        employee.EmpId = emp is null ? 1 : emp.EmpId + 1;

        db.Employees.Add(employee);
        db.SaveChanges();
        return Ok(employee);
      }
      return BadRequest(ModelState);
    }

    //[HttpPut]
    //public IHttpActionResult UpdateData(int? id,Employee employee)
    //{
    //  if(id != employee.EmpId)
    //  {
    //    return BadRequest("ID does not match");
    //  }
    //  if (ModelState.IsValid)
    //  {
    //    var oldExperiences = db.Experiences.Where(e => e.EmployeeId == id).ToList();

    //    var ids = employee.Experiences.Select(e=> e.ExpId).ToList();
    //    var delExperiences = oldExperiences.Where(e=> !ids.Contains( e.ExpId));

    //    db.Experiences.RemoveRange(delExperiences);
    //    db.SaveChanges();        


    //    db.Entry<Employee>(employee).State = EntityState.Modified;

    //    foreach (var exp in employee.Experiences)
    //    {
    //      if(exp.ExpId> 0)
    //      {
    //        db.Entry<Experience>(exp).State = EntityState.Modified;
    //      }
    //      else
    //      {
    //        db.Entry(exp).State = EntityState.Added;
    //        //db.Experiences.Add(exp);
    //      }
    //    }

    //    db.SaveChanges();
    //    return Ok(employee);
    //  }
    //  return BadRequest(ModelState);
    //}

    [HttpPut]
    public IHttpActionResult UpdateData(int? id, Employee employee)
    {
      if (id != employee.EmpId)
      {
        return BadRequest("ID does not match");
      }
      if (ModelState.IsValid)
      {
        //var oldExperiences = db.Experiences.Where(e => e.EmployeeId == id).ToList();
        var oldEmployee = db.Employees.Include(e=> e.Experiences).FirstOrDefault(e => e.EmpId == id);

        db.Experiences.RemoveRange(oldEmployee.Experiences);
        db.Employees.Remove(oldEmployee);

        db.Employees.Add(employee);



        db.SaveChanges();
        return Ok(employee);
      }
      return BadRequest(ModelState);
    }


    public IHttpActionResult Delete(int? id)
    {
      if (id is null)
        return BadRequest("ID is required");

      var oldExperiences = db.Experiences.Where(e => e.EmployeeId == id).ToList();
      var oldEmployee = db.Employees.Find(id);

      db.Experiences.RemoveRange(oldExperiences);
      db.Employees.Remove(oldEmployee);
      db.SaveChanges();
      return Ok(oldEmployee);
    }


    [Route("~/upload"), HttpPost]

    public IHttpActionResult Upload()
    {
      if (HttpContext.Current.Request.Files.Count > 0)
      {
        var file = HttpContext.Current.Request.Files[0];

        string fileName = "/images/" + file.FileName;
        string uploadPath = HttpContext.Current.Server.MapPath(fileName);

        file.SaveAs(uploadPath);

        return Ok(fileName);
      }
      return BadRequest("No file uploaded");
    }
    [Route("~/multiupload"), HttpPost]

    public IHttpActionResult UploadFiles()
    {
      List<string> filePaths = new List<string>();
      foreach (string key in HttpContext.Current.Request.Files.AllKeys)
      {
        var file = HttpContext.Current.Request.Files[key];
        string fileName = $"/images/{key}-" + file.FileName;
        string uploadPath = HttpContext.Current.Server.MapPath(fileName);

        file.SaveAs(uploadPath);

        filePaths.Add(fileName);
      }

      return Ok(filePaths.ToArray());
    }
  }
}
