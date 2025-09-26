using Assignment.Contexts;
using Assignment.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var dbContext = new MyItiDbContext();

            #region CRUD

            #region ADD

            #region Topic

            //var topics = new List<Topic>
            //{
            //    new Topic { Name = "Programming" },
            //    new Topic { Name = "Databases" },
            //    new Topic { Name = "Networking" }
            //};
            //dbContext.Topics.AddRange(topics);
            //dbContext.SaveChanges();

            #endregion


            #region Department


            //var departments = new List<Department>
            //{
            //    new Department { Name = "Computer Science", HiringDate = DateTime.Now },
            //    new Department { Name = "Information Technology", HiringDate = DateTime.Now},
            //    new Department { Name = "Software Engineering", HiringDate = DateTime.Now}
            //};

            //dbContext.Departments.AddRange(departments);
            //dbContext.SaveChanges();


            #endregion

            #region Instructor


            //var instructors = new List<Instructor>
            //{
            //    new Instructor { Name = "Ali Ahmed", Bouns = 500, Salary = 8000, Adress = "Benghazi",
            //        HourRate = 200, Dep_Id = 1 },
            //    new Instructor { Name = "Sara Mohamed", Bouns = 400, Salary = 7500, Adress = "Tripoli",
            //        HourRate = 180, Dep_Id = 2 },
            //    new Instructor { Name = "Omar Khaled", Bouns = 600, Salary = 9000, Adress = "Misrata",
            //        HourRate = 220, Dep_Id = 3 }
            //};
            //dbContext.Instructors.AddRange(instructors);
            //dbContext.SaveChanges();





            #endregion


            #region Course

            //var courses = new List<Course>
            //{
            //    new Course { Name = "C# Basics", Duration = 50, Description = "Introductory C# Course", Top_ID = 1 },
            //    new Course { Name = "SQL Server", Duration = 40, Description = "Database Course", Top_ID = 4 },
            //    new Course { Name = "Networking Fundamentals", Duration = 45, Description = "Networking Course", Top_ID = 3 }
            //};
            //dbContext.Courses.AddRange(courses);
            //dbContext.SaveChanges();

            #endregion

            #region Student

            //var students = new List<Student>
            //{
            //    new Student { FName = "Noor", LName = "Mukhtar", Address = "Tripoli", Age = 23, Dep_Id = 1 },
            //    new Student { FName = "Ahmed", LName = "Ali", Address = "Benghazi", Age = 25, Dep_Id = 2 },
            //    new Student { FName = "Sara", LName = "Mohamed", Address = "Misrata", Age = 22, Dep_Id = 3 }
            //};
            //dbContext.Students.AddRange(students);
            //dbContext.SaveChanges();

            #endregion

            #region Stud_Course (Many-to-Many)

            //var studCourses = new List<Stud_Course>
            //{
            //    new Stud_Course { stud_ID = 1, Course_ID = 7, Grade = 95 },
            //    new Stud_Course { stud_ID = 2, Course_ID = 8, Grade = 88 },
            //    new Stud_Course { stud_ID = 3, Course_ID = 9, Grade = 92 }
            //};
            //dbContext.Stud_Courses.AddRange(studCourses);
            //dbContext.SaveChanges();

            #endregion

            #region Course_Inst (Many-to-Many)

            //var courseInsts = new List<Course_Inst>
            //{
            //    new Course_Inst { inst_ID = 1, Course_ID = 7, evaluate = "Excellent" },
            //    new Course_Inst { inst_ID = 2, Course_ID = 8, evaluate = "Very Good" },
            //    new Course_Inst { inst_ID = 3, Course_ID = 9, evaluate = "Good" }
            //};
            //dbContext.Course_Insts.AddRange(courseInsts);
            //dbContext.SaveChanges();

            #endregion

            #endregion

            #region Update

            #region Department

            //var department1 = dbContext.Departments.FirstOrDefault(d => d.ID == 1);
            //if (department1 != null)
            //{
            //    department1.Ins_ID = 1; 
            //    dbContext.SaveChanges();
            //}
            //var department2 = dbContext.Departments.FirstOrDefault(d => d.ID == 2);
            //if (department2 != null)
            //{
            //    department2.Ins_ID = 2; 
            //    dbContext.SaveChanges();
            //}
            //var department3 = dbContext.Departments.FirstOrDefault(d => d.ID == 3);
            //if (department3 != null)
            //{
            //    department3.Ins_ID = 3; 
            //    dbContext.SaveChanges();
            //}

            #endregion

            #endregion

            #region Select

            #region Topics
            //var topics = dbContext.Topics.ToList();
            //foreach (var t in topics)
            //    Console.WriteLine($"Topic: {t.ID} - {t.Name}");
            #endregion
            #region Instructors
            //var instructor = dbContext.Instructors.Find(1);
            //if (instructor != null)
            //{
            //    Console.WriteLine($"Instructor ID: {instructor.ID}");
            //    Console.WriteLine($"Name: {instructor.Name}");
            //    Console.WriteLine($"Salary: {instructor.Salary}");
            //    Console.WriteLine($"Bonus: {instructor.Bouns}");
            //    Console.WriteLine($"Address: {instructor.Adress}");
            //    Console.WriteLine($"HourRate: {instructor.HourRate}");
            //    Console.WriteLine($"Department ID: {instructor.Dep_Id}");
            //}
            //else
            //{
            //    Console.WriteLine("Instructor not found.");
            //}
            #endregion

            #endregion

            #region Delete

            #region Student

            //var studentToDelete = dbContext.Students.Find(4); 
            //if (studentToDelete != null)
            //{
            //    dbContext.Students.Remove(studentToDelete);
            //    dbContext.SaveChanges();
            //    Console.WriteLine("Student deleted successfully");
            //}
            //else
            //    Console.WriteLine(" Student not found");

            #endregion

            #endregion


            #endregion


            #region eager loading
            //var studentsWithDetails = dbContext.Students
            //                        .Include(s => s.Department)             
            //                        .Include(s => s.Stud_Courses)           
            //                            .ThenInclude(sc => sc.Course)       
            //                        .ToList();

            //foreach (var student in studentsWithDetails)
            //{
            //    Console.WriteLine($"Student: {student.FName} {student.LName}, Department: {student.Department.Name}");
            //    foreach (var sc in student.Stud_Courses)
            //    {
            //        Console.WriteLine($"Course: {sc.Course.Name}, Grade: {sc.Grade}");
            //        Console.WriteLine("=========================================");
            //    }
            //}
            #endregion

            #region Lazy Loading

            var student = dbContext.Students.FirstOrDefault(s => s.ID == 1);

            Console.WriteLine($"Student: {student?.FName} {student?.LName}");
            foreach (var sc in student.Stud_Courses)
                Console.WriteLine($"Course: {sc.Course.Name}, Grade: {sc.Grade}");
            Console.WriteLine("================");
            var instructor = dbContext.Instructors.FirstOrDefault(i => i.ID == 1);
            if (instructor != null)
            {
                Console.WriteLine($"Instructor: {instructor.Name}");
                foreach (var ci in instructor.Course_Instructors)
                    Console.WriteLine($"Course: {ci.Course.Name}, Evaluation: {ci.evaluate}");
            }

            #endregion


        }
    }
}
