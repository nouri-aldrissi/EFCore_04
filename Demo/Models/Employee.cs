using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
namespace Demo.Models
{
    // Model / Entity / POCO (Plain Old CLR Object)
    // by convention Id or <ClassName>Id will be considered as Primary Key
    [Table("Employees")]
    internal class Employee
    {
        #region by convention
        // public Numeric Property Named as [ id || Employee_id] will be considered as Primary Key
        //public int Id { get; set; } // Primary Key
        //public string? EmpName { get; set; }
        //public decimal Salary { get; set; }
        //public int Age { get; set; }
        #endregion

        #region Data Annotation
        //[Key] // to explicitly specify the Primary Key
        public int EmpId { get; set; } // Primary Key
        [Required]
        [MaxLength(50, ErrorMessage = "Employee name cannot exceed 50 characters.")]
        [MinLength(3, ErrorMessage = "Employee name must be at least 3 characters long.")]
        [Column("EmployeeName" , TypeName ="varchar")]
        public string? EmpName { get; set; }

        //[Column("EmployeeSalary", TypeName = "decimal(10,2)")]
        public decimal Salary { get; set; }
        [Range(25, 40, ErrorMessage = "Age must be between 18 and 65.")]
        //[AllowedValues(new int[] { 25, 30, 35, 40 }, ErrorMessage = "Age must be one of the following values: 25, 30, 35, 40.")]
        //[DeniedValues(new int[] { 28, 32 }, ErrorMessage = "Age cannot be one of the following values: 28, 32.")]
        public int Age { get; set; }

        [Phone]
        [DataType(DataType.PhoneNumber)] 
        public required string PhoneNumber { get; set; }

        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        //[DataType(DataType.Password)] 
        public string? Password { get; set; }

        [NotMapped] // to exclude this property from being mapped to a database column
        public int Dwduction { get; set; }
        //[InverseProperty(nameof(D)]
        public virtual Department? DepartmentEmployee { get; set; } // Navigation Property [One]

        public virtual Address EmpAddress { get; set; } 

        public int? DepartmentId { get; set; } // Foreign Key

        public virtual Department? EmployeeDepartment { get; set; } = null!;
        #endregion
    }
}
