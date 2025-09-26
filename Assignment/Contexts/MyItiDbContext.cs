using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Assignment.Models;

namespace Assignment.Contexts
{
    internal class MyItiDbContext : DbContext
    {
        public MyItiDbContext() : base()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-R9G3NE4;Database=MyItiDb03;Trusted_Connection=True;TrustServerCertificate=True")
                .UseLazyLoadingProxies();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region tud_Course (many-to-many)
            modelBuilder.Entity<Stud_Course>()
               .HasKey(sc => new { sc.stud_ID, sc.Course_ID });

            modelBuilder.Entity<Stud_Course>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.Stud_Courses)
                .HasForeignKey(sc => sc.stud_ID);

            modelBuilder.Entity<Stud_Course>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.Stud_Courses)
                .HasForeignKey(sc => sc.Course_ID);
            #endregion

            #region Course_Inst (many-to-many)
            modelBuilder.Entity<Course_Inst>()
                    .HasKey(ci => new { ci.inst_ID, ci.Course_ID });

            modelBuilder.Entity<Course_Inst>()
                        .HasOne(ci => ci.Instructor)
                        .WithMany(i => i.Course_Instructors)
                        .HasForeignKey(ci => ci.inst_ID);

            modelBuilder.Entity<Course_Inst>()
                        .HasOne(ci => ci.Course)
                        .WithMany(c => c.Course_Instructors)
                        .HasForeignKey(ci => ci.Course_ID);
            #endregion

            modelBuilder.Entity<Instructor>()
                        .HasOne(i => i.Department)
                        .WithMany()
                        .HasForeignKey(i => i.Dep_Id)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Department>()
                        .HasOne(d => d.Instructor)
                        .WithMany()
                        .HasForeignKey(d => d.Ins_ID)
                        .OnDelete(DeleteBehavior.Restrict);


        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Stud_Course> Stud_Courses { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Course_Inst> Course_Insts { get; set; }
        public DbSet<Instructor> Instructors { get; set; }


    }
}
