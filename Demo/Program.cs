using Demo.Contexts;
using Demo.Data;
using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using MyCompanyG02DbContext dbContext = new MyCompanyG02DbContext(); //


            #region CRUD

            #region Add
            //Employee employee = new Employee()
            //{
            //    EmpName = "Ahmed Omar",
            //    Email = "Ahmed@gmail.com",
            //    Salary = 5000,
            //    Age = 25,
            //    PhoneNumber = "01111111111",
            //    Password = "0000"
            //};
            //  Console.WriteLine(dbContext.Entry<Employee>(employee).State);

            //   dbContext.Employees.Add(employee);
            //   dbContext.Add(employee);

            //Console.WriteLine(dbContext.Entry<Employee>(employee).State);

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry<Employee>(employee).State);
            #endregion

            #region Select
            //var Emp = dbContext.Employees.Where(E => E.Id == 1).FirstOrDefault();
            //var Emp = dbContext.Employees.FirstOrDefault(E => E.Id == 1);
            //if (Emp != null)
            //{
            //    Console.WriteLine($"ID: {Emp.Id}, Name: {Emp.EmpName}, Salary: {Emp.Salary}, Age: {Emp.Age}, Email: {Emp.Email}, Phone: {Emp.PhoneNumber}");
            //    Console.WriteLine(dbContext.Entry<Employee>(employee).State);
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}


            #endregion

            #region Update
            //var Emp = dbContext.Employees.FirstOrDefault(E => E.Id == 1);
            //if (Emp != null)
            //{
            //    Emp.EmpName = "Ali Ahmed";
            //    Emp.Salary = 7000;
            //    Console.WriteLine(dbContext.Entry<Employee>(Emp).State); // Modified
            //    dbContext.SaveChanges();
            //    Console.WriteLine(dbContext.Entry<Employee>(Emp).State); // Unchanged
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}


            #endregion

            #region Remove
            //var Emp = dbContext.Employees.FirstOrDefault(E => E.Id == 1);
            //if (Emp != null)
            //{
            //    dbContext.Employees.Remove(Emp);
            //    Console.WriteLine(dbContext.Entry<Employee>(Emp).State); 
            //    dbContext.SaveChanges();
            //    Console.WriteLine(dbContext.Entry<Employee>(Emp).State); 
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}

            #endregion

            #endregion





            #region Manual Data Seeding 

            //Department department1 = new Department()
            //{
            //    DeptName = "HR",
            //    DateOfCreation = new DateOnly(2025, 07, 04),

            //};

            //dbContext.Departments.Add(department1);
            //dbContext.SaveChanges();

            //List<Department> departments = new List<Department>()
            //{
            //   new Department()
            //    {
            //        DeptName = "IT",
            //        DateOfCreation = new DateOnly(2024, 5, 22),
            //    },
            //    new Department()
            //    {
            //        DeptName = "Development",
            //        DateOfCreation = new DateOnly(2022, 8, 20),
            //    },

            //};

            //dbContext.Set<Department>().AddRange(departments);
            //dbContext.SaveChanges();

            #endregion

            #region Dynamic Data Seeding 

            //bool flag = MyCompanyG02DbContextSeed.DataSeeding(dbContext);
            //if (flag)
            //{
            //    Console.WriteLine("✅ Data Seeded Successfully");
            //}
            //else
            //{
            //    Console.WriteLine("❌ Data Seeding Failed");
            //}


            #endregion

            #region Loading Related Data

            //var Emp01 = dbContext.Employees.FirstOrDefault(E => E.EmpId == 6);
            //if (Emp01 is not null)
            //{

            //    Console.WriteLine($"Employee Name : {Emp01.EmpName}");
            //    Console.WriteLine($"Department Id : {Emp01.DepartmentId}");
            //    Console.WriteLine($"Department Name : {Emp01.EmployeeDepartment?.DeptName}");

            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}

            #region Eager Loading

            //var Emp01 = dbContext.Employees
            //    .Include(E => E.EmployeeDepartment)
            //    .Include(E => E.DepartmentEmployee)
            //    .ThenInclude(D => D.Floor)
            //    .FirstOrDefault(E => E.EmpId == 6);
            //if (Emp01 is not null)
            //{

            //    Console.WriteLine($"Employee Name : {Emp01.EmpName}");
            //    Console.WriteLine($"Department Id : {Emp01.DepartmentId}");
            //    Console.WriteLine($"Department Name : {Emp01.EmployeeDepartment?.DeptName}");
            //    Console.WriteLine($"Managed Department Name : {Emp01.DepartmentEmployee?.DeptName}");
            //    Console.WriteLine($"Managed Department Floor Name : {Emp01.DepartmentEmployee?.Floor?.Name}");

            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}
            //var employees = dbContext.Employees
            //   .Include(E => E.EmployeeDepartment)
            //   .Include(E => E.DepartmentEmployee)
            //   .ThenInclude(D => D.Floor)
            //   .Where(E => E.EmployeeDepartment.DeptName == "HR")
            //   .Select(E => new
            //   {
            //       EmployeeName = E.EmpName,
            //       DepartmentName = E.EmployeeDepartment.DeptName,

            //   });
            //if (employees is not null)
            //{

            //    foreach (var emp in employees)
            //    {
            //        Console.WriteLine($"Employee Name : {emp.EmployeeName}");
            //        Console.WriteLine($"Department Name : {emp.DepartmentName}");
            //        Console.WriteLine("===================================");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}

            #endregion

            #region Explicit Loading 

            #region EX1 [ONE]
            //var Emp01 = dbContext.Employees
            //   .FirstOrDefault(E => E.EmpId == 6);

            //if (Emp01 is not null)
            //{

            //    Console.WriteLine($"Employee Name : {Emp01.EmpName}");
            //    Console.WriteLine($"Department Id : {Emp01.DepartmentId}");
            //    // Explicit Loading
            //    dbContext.Entry(Emp01).Reference(E => E.EmployeeDepartment).Load();
            //    Console.WriteLine($"Department Name : {Emp01.EmployeeDepartment?.DeptName}");
            //    //Console.WriteLine($"Managed Department Name : {Emp01.DepartmentEmployee?.DeptName}");
            //    //Console.WriteLine($"Managed Department Floor Name : {Emp01.DepartmentEmployee?.Floor?.Name}");

            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}
            #endregion

            #region EX02 [MANY]
            //var Department = dbContext.Departments
            //   .FirstOrDefault(D => D.DeptId == 10);
            //if (Department is not null)
            //{
            //    Console.WriteLine($"Department Name : {Department.DeptName}");
            //    // Explicit Loading
            //    dbContext.Entry(Department).Collection(D => D.Employees).Query().Where(E =>E.Age > 23).Load();
            //    foreach (var emp in Department.Employees)
            //        Console.WriteLine($"Employee Name : {emp.EmpName}");
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}
            #endregion

            #endregion

            #region Lazy Loading

            //var Emp01 = dbContext.Employees
            //   .FirstOrDefault(E => E.EmpId == 6);

            //if (Emp01 is not null)
            //{

            //    Console.WriteLine($"Employee Name : {Emp01.EmpName}");
            //    Console.WriteLine($"Department Id : {Emp01.DepartmentId}");
            //    Console.WriteLine($"Department Name : {Emp01.EmployeeDepartment?.DeptName}");
            //    Console.WriteLine($"Managed Department Name : {Emp01.DepartmentEmployee?.DeptName}");
            //    Console.WriteLine($"Managed Department Floor Name : {Emp01.DepartmentEmployee?.Floor?.Name}");

            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}

            #endregion

            #endregion

            #region Joins Category 
            #region Inner Join

            #region Department Has Employees
            // FLUENT SYNTAX
            //var Result = dbContext.Set<Department>()
            //    .Join(dbContext.Employees,
            //          D => D.DeptId,
            //          E => E.DepartmentId,
            //          (D, E) => new
            //          {
            //              EmployeeId= E.EmpId,
            //              EmployeeName = E.EmpName,
            //              DepartmentId = D.DeptId,  
            //              DepartmentName = D.DeptName
            //          });
            //foreach (var item in Result)
            //    Console.WriteLine(item);
            //Console.ReadLine();
            //// QUERY SYNTAX
            // Result = from D in dbContext.Set<Department>()
            //             join E in dbContext.Employees
            //             on D.DeptId equals E.DepartmentId
            //             select new
            //             {
            //                 EmployeeId = E.EmpId,
            //                 EmployeeName = E.EmpName,
            //                 DepartmentId = D.DeptId,
            //                 DepartmentName = D.DeptName
            //             };
            //foreach (var item in Result)
            //    Console.WriteLine(item);
            //Console.ReadLine();

            #endregion

            #region Department Manager
            //// FLUENT SYNTAX
            //var Result = dbContext.Set<Department>()
            //    .Join(dbContext.Employees,
            //          D => D.MangerEmpId,
            //          E => E.EmpId,
            //          (D, E) => new
            //          {
            //              EmployeeId = E.EmpId,
            //              EmployeeName = E.EmpName,
            //              DepartmentId = D.DeptId,
            //              DepartmentName = D.DeptName
            //          });
            //foreach (var item in Result)
            //    Console.WriteLine(item);
            //Console.ReadLine();
            //// QUERY SYNTAX
            //Result = from D in dbContext.Set<Department>()
            //             join E in dbContext.Employees
            //             on D.MangerEmpId equals E.EmpId
            //             select new
            //             {
            //                 EmployeeId = E.EmpId,
            //                 EmployeeName = E.EmpName,
            //                 DepartmentId = D.DeptId,
            //                 DepartmentName = D.DeptName
            //             };
            #endregion

            #endregion

            #region  Group Join
            #region  Group Join Left Join
            // FLUENT SYNTAX
            //var Result = dbContext.Set<Department>()
            //    .GroupJoin(dbContext.Employees,
            //          D => D.DeptId,
            //          E => E.DepartmentId,
            //          (D, Emps) => new
            //          {
            //              DepartmentId = D.DeptId,
            //              DepartmentName = D.DeptName,
            //              Employees = Emps
            //          });

            //// QUERY SYNTAX
            //Result = from D in dbContext.Set<Department>()
            //            join E in dbContext.Employees
            //            on D.DeptId equals E.DepartmentId into Emps
            //            select new
            //            {
            //                DepartmentId = D.DeptId,
            //                DepartmentName = D.DeptName,
            //                Employees = Emps
            //            };

            //foreach (var item in Result)
            //    {
            //    Console.WriteLine($"Department Id : {item.DepartmentId}");
            //    Console.WriteLine($"Department Name : {item.DepartmentName}");
            //    foreach (var emp in item.Employees)
            //        Console.WriteLine($"\t Employee Name : {emp.EmpName}");
            //    Console.WriteLine("===================================");
            //}

            //Console.ReadLine();

            #endregion

            #region Left Join 
            // FLUENT SYNTAX
            //var Result = dbContext.Set<Department>()
            //    .LeftJoin(dbContext.Employees,
            //          D => D.DeptId,
            //          E => E.DepartmentId,
            //          (D, E) => new
            //          {
            //             Dept = D,
            //             Employees = E
            //          });

            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Department Id : {item.Dept.DeptId}");
            //    Console.WriteLine($"Department Name : {item.Dept.DeptName}");

            //}
            /// انه ليست موجودة في الفريم ورك 
            /// 

            // Fluent Syntax
            //var Result = dbContext.Set<Department>()
            //    .GroupJoin(dbContext.Employees,
            //          D => D.DeptId,
            //          E => E.DepartmentId,
            //          (D, Emps) => new
            //          {
            //              Dept = D,
            //              Employees = Emps
            //          })
            //    .SelectMany(
            //        de => de.Employees.DefaultIfEmpty(),
            //        (de, e) => new
            //        {
            //            Department = de.Dept,
            //            Employee = e
            //        });
            //foreach (var item in Result)
            //    {
            //    Console.WriteLine($"Department Id : {item.Department.DeptId}");
            //    Console.WriteLine($"Department Name : {item.Department.DeptName}");
            //    if (item.Employee != null)
            //        Console.WriteLine($"\t Employee Name : {item.Employee.EmpName}");
            //    else
            //        Console.WriteLine($"\t No Employees");
            //    Console.WriteLine("===================================");
            //}

            #endregion

            #region Cross Join
            ////FLUENT SYNTAX
            //var Result = dbContext.Set<Department>()
            //    .SelectMany(D => dbContext.Employees,
            //          (D, E) => new
            //          {
            //              EmployeeId = E.EmpId,
            //              EmployeeName = E.EmpName,
            //              DepartmentId = D.DeptId,
            //              DepartmentName = D.DeptName
            //          });
            //// QUERY SYNTAX
            //Result = from D in dbContext.Set<Department>()
            //             from E in dbContext.Employees
            //             select new
            //             {
            //                 EmployeeId = E.EmpId,
            //                 EmployeeName = E.EmpName,
            //                 DepartmentId = D.DeptId,
            //                 DepartmentName = D.DeptName
            //             };

            //foreach (var item in Result)
            //     Console.WriteLine(item);
            //Console.ReadLine();

            #endregion
            #endregion
            #endregion



        }
    }
}
