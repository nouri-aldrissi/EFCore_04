using Part02_Inheritance.Contexts;
using Part02_Inheritance.Models;

namespace Part02_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using CompanyInheritanceGo02DbContext dbContext = new CompanyInheritanceGo02DbContext();

            #region TPC


            //FullTimeEmployee fullTimeEmployee = new FullTimeEmployee()
            //{
            //    Name = "Siha",
            //    Age = 25,
            //    Address = "Cairo",
            //    Salary = 20_000,
            //    StartDate = DateTime.Now,
            //};

            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee()
            //{
            //    Name = "Amr",
            //    Age = 30,
            //    Address = "Giza",
            //    HourRate = 100,
            //    CountOfHours = 30,
            //};


            //dbContext.FullTimeEmployees.Add(fullTimeEmployee);
            //dbContext.PartTimeEmployees.Add(partTimeEmployee);
            //dbContext.SaveChanges();

            //var FTEEmployees = (from  FTE in dbContext.FullTimeEmployees 
            //                        select FTE).FirstOrDefault();
            //if (FTEEmployees is not null)
            //{
            //    Console.WriteLine($"FullTime Employee Name : {FTEEmployees.Name}  Age = {FTEEmployees.Age} :  {FTEEmployees.Salary}");
            //}

            //var PTEEmployees = (from PTE in dbContext.PartTimeEmployees
            //                    select PTE).FirstOrDefault();
            //if (PTEEmployees is not null)
            //{
            //    Console.WriteLine($"PartTime Employee Name : {PTEEmployees.Name}  Age = {PTEEmployees.Age} :  {PTEEmployees.HourRate}");
            //}
            #endregion

            #region TPH

            //FullTimeEmployee02 fullTimeEmployee = new FullTimeEmployee02()
            //{
            //    Name = "Siha",
            //    Age = 25,
            //    Address = "Cairo",
            //    Salary = 20_000,
            //    StartDate = DateTime.Now,
            //};

            //PartTimeEmployee02 partTimeEmployee = new PartTimeEmployee02()
            //{
            //    Name = "Amr",
            //    Age = 30,
            //    Address = "Giza",
            //    HourRate = 100,
            //    CountOfHours = 30,
            //};


            //dbContext.Employees02.Add(fullTimeEmployee);
            //dbContext.Employees02.Add(partTimeEmployee);
            //dbContext.SaveChanges();

            //var FTEEmployees = (from FTE in dbContext.Employees02.OfType<FullTimeEmployee02>()
            //                    select FTE).FirstOrDefault();
            //if (FTEEmployees is not null)
            //{
            //    Console.WriteLine($"FullTime Employee Name : {FTEEmployees.Name}  Age = {FTEEmployees.Age} :  {FTEEmployees.Salary}");
            //}

            //var PTEEmployees = (from PTE in dbContext.Employees02.OfType<PartTimeEmployee02>()
            //                    select PTE).FirstOrDefault();
            //if (PTEEmployees is not null)
            //{
            //    Console.WriteLine($"PartTime Employee Name : {PTEEmployees.Name}  Age = {PTEEmployees.Age} :  {PTEEmployees.HourRate}");
            //}
            #endregion

            #region TPT

            //FullTimeEmployee03 fullTimeEmployee = new FullTimeEmployee03()
            //{
            //    Name = "Siha",
            //    Age = 25,
            //    Address = "Cairo",
            //    Salary = 20_000,
            //    StartDate = DateTime.Now,
            //};

            //PartTimeEmployee03 partTimeEmployee = new PartTimeEmployee03()
            //{
            //    Name = "Amr",
            //    Age = 30,
            //    Address = "Giza",
            //    HourRate = 100,
            //    CountOfHours = 30,
            //};


            //dbContext.Employees03.Add(fullTimeEmployee);
            //dbContext.Employees03.Add(partTimeEmployee);
            //dbContext.SaveChanges();

            //var FTEEmployees = (from FTE in dbContext.Employees03.OfType<FullTimeEmployee03>()
            //                    select FTE).FirstOrDefault();
            //if (FTEEmployees is not null)
            //{
            //    Console.WriteLine($"FullTime Employee Name : {FTEEmployees.Name}  Age = {FTEEmployees.Age} :  {FTEEmployees.Salary}");
            //}

            //var PTEEmployees = (from PTE in dbContext.Employees02.OfType<PartTimeEmployee02>()
            //                    select PTE).FirstOrDefault();
            //if (PTEEmployees is not null)
            //{
            //    Console.WriteLine($"PartTime Employee Name : {PTEEmployees.Name}  Age = {PTEEmployees.Age} :  {PTEEmployees.HourRate}");
            //}
            #endregion

            #region local

            var Results = dbContext.Employees02.Local.Any(E => E.Age == null);
                Console.WriteLine(Results);


            #endregion
        }
    }
}
