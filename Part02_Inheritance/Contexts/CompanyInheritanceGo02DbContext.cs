using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Part02_Inheritance.Models;

namespace Part02_Inheritance.Contexts
{
    internal class CompanyInheritanceGo02DbContext : DbContext
    {
        public CompanyInheritanceGo02DbContext() : base()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-R9G3NE4;Database=CompanyInheritance;Trusted_Connection=True;TrustServerCertificate=True");
            //optionsBuilder.UseLazyLoadingProxies();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<FullTimeEmployee02>().HasBaseType<Employee02>();
            //modelBuilder.Entity<PartTimeEmployee02>().HasBaseType<Employee02>();

            modelBuilder.Entity<Employee02>().HasDiscriminator<string>("EmployeeType")
                .HasValue<FullTimeEmployee02>("FTE")
                .HasValue<PartTimeEmployee02>("PTE");

            modelBuilder.Entity<FullTimeEmployee03>().ToTable("FullTimeEmployees03");
            modelBuilder.Entity<PartTimeEmployee03>().ToTable("PartTimeEmployees03");
        }

        //public DbSet<Employee> Employees { get; set; }
        public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }
        public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }

        public DbSet<Employee02> Employees02 {   get; set; }

        public DbSet<Employees03> Employees03 { get; set; }
        public DbSet<FullTimeEmployee03> FullTimeEmployees03 { get; set; }
        public DbSet<PartTimeEmployee03> PartTimeEmployees03 { get; set; }
    }
}
