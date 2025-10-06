using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace webApiApp.Models
{
  public class Employee
  {

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int EmpId { get; set; }


    [Required]
    [HttpBindRequired]
    [StringLength(50)]
    public string Name { get; set; }


    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime JoinDate { get; set; } = DateTime.Today;

    [Column(TypeName ="money")]
    public decimal Salary { get; set; }
    //[HttpBindNever]

    public string ImageUrl { get; set; }


    [ForeignKey("Department")]
    public int DeptId { get; set; }

    public Department Department { get; set; }

    public List<Experience> Experiences { get; set; } = new List<Experience>();

    //public Employee()
    //{
    //  Experiences = new List<Experience>();
    //}



  }




  public class Department
  {
    public int Id { get; set; }
    public string Name { get; set; }

    public List<Employee> Employees { get; set; }
  }

  public class Experience
  {
    [Key]
    public int ExpId { get; set; }

    [Required,StringLength(50)]
    public string Company { get; set; }

    [Required, StringLength(50)]
    public string Designation { get; set; }

    [Required, StringLength(50)]
    public string ServicePeriod { get; set; }
    [ForeignKey("Employee")]
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; }
  }

  public class AppUser
  {
    [Key]
    public int UserId { get; set; }
    [StringLength(50, MinimumLength = 4), HttpBindRequired]
    public string UserName { get; set; }
    [StringLength(50, MinimumLength = 4), DataType(DataType.Password), HttpBindRequired]
    public string Password { get; set; }
  }




  public class EmployeeDb:DbContext
  {
    public DbSet<Department> Departments { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Experience> Experiences { get; set; }
    public DbSet<AppUser> Users { get; set; }
  }

}