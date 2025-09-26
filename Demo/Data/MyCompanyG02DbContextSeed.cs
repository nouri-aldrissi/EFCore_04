using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Demo.Contexts;
using Demo.Models;

namespace Demo.Data
{
    internal static class MyCompanyG02DbContextSeed
    {
        public static bool DataSeeding(MyCompanyG02DbContext dbContext)
        {
            try
            {
                if (!dbContext.Employees.Any())
                {
                    var EmployeesData = File.ReadAllText("Files\\employees.json");
                    var Employees = JsonSerializer.Deserialize<List<Employee>>(EmployeesData);

                    if (Employees is not null)
                    {
                        dbContext.Employees.AddRange(Employees);
                        dbContext.SaveChanges();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Seeding Error: " + ex.Message);

                if (ex.InnerException != null)
                {
                    Console.WriteLine("🔍 Inner Exception: " + ex.InnerException.Message);
                }

                return false;
            }
        }

    }
}
