using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
namespace Demo.Models
{
    internal class Department
    {
        public int DeptId { get; set; }

        public string DeptName { get; set; }

        public DateOnly DateOfCreation { get; set; }

        public int Serial { get; set; }

        //[ForeignKey("Manger")]
        //[ForeignKey(nameof(Manger))]
        public int? MangerEmpId { get; set; }

        public virtual Employee Manger { get; set; } = null!;

        [InverseProperty(nameof(Employee.EmployeeDepartment))]
        public virtual ICollection<Employee> Employees { get; set; } // Navigation Property [Many]
            = new HashSet<Employee>();

        [ForeignKey(nameof(Floor))]
        public int? FloorId { get; set; }

        public virtual Floor? Floor { get; set; } = null!;

    }
}
