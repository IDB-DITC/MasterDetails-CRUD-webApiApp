namespace webApiApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class start : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Departments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Employees",
                c => new
                    {
                        EmpId = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 50),
                        JoinDate = c.DateTime(nullable: false),
                        Salary = c.Decimal(nullable: false, storeType: "money"),
                        ImageUrl = c.String(),
                        DeptId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.EmpId)
                .ForeignKey("dbo.Departments", t => t.DeptId, cascadeDelete: true)
                .Index(t => t.DeptId);
            
            CreateTable(
                "dbo.Experiences",
                c => new
                    {
                        ExpId = c.Int(nullable: false, identity: true),
                        Company = c.String(nullable: false, maxLength: 50),
                        Designation = c.String(nullable: false, maxLength: 50),
                        ServicePeriod = c.String(nullable: false, maxLength: 50),
                        EmployeeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ExpId)
                .ForeignKey("dbo.Employees", t => t.EmployeeId, cascadeDelete: true)
                .Index(t => t.EmployeeId);
            
            CreateTable(
                "dbo.AppUsers",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        UserName = c.String(maxLength: 50),
                        Password = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Experiences", "EmployeeId", "dbo.Employees");
            DropForeignKey("dbo.Employees", "DeptId", "dbo.Departments");
            DropIndex("dbo.Experiences", new[] { "EmployeeId" });
            DropIndex("dbo.Employees", new[] { "DeptId" });
            DropTable("dbo.AppUsers");
            DropTable("dbo.Experiences");
            DropTable("dbo.Employees");
            DropTable("dbo.Departments");
        }
    }
}
