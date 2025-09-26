using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Demo.Models;
namespace Demo.Contexts
{
    //Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 9.0.9

    internal class MyCompanyG02DbContext : DbContext
    {
        public MyCompanyG02DbContext() : base()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-R9G3NE4;Database=MyCompanyG02Db03;Trusted_Connection=True;TrustServerCertificate=True")
                          .UseLazyLoadingProxies();
            //optionsBuilder.UseLazyLoadingProxies();
        }
       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyCompanyG02DbContext).Assembly);

            modelBuilder.Entity<Employee>()
                .HasOne(E => E.DepartmentEmployee).WithOne(D => D.Manger)
                .HasForeignKey<Department>(D => D.MangerEmpId)
                .OnDelete(DeleteBehavior.NoAction);




            modelBuilder.Entity<CourseStudent>()
           .HasKey(cs => new { cs.CourseId, cs.StudentId });


            #region Using Migration  Data Seeding 

            //modelBuilder.Entity<Department>().HasData(
            //    new Department() { DeptId = 40, DeptName = "Design", DateOfCreation = new DateOnly(2023, 12, 22) },
            //    new Department() { DeptId = 50, DeptName = "Sooftware", DateOfCreation = new DateOnly(2024, 11, 23) }
            //    );

            #endregion


        }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

        public DbSet<Floor> floors { get; set; }



        }

}
