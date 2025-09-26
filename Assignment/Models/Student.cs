using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;


[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
namespace Assignment.Models
{
    internal class Student
    {
       
        #region Data Annotations

        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "First Name must be between 3 and 50 characters")]
        public string? FName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Last Name must be between 3 and 50 characters")]
        public string? LName { get; set; }

        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        public string? Address { get; set; }

        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
        public int Age { get; set; }

        [ForeignKey(nameof(Department))]
        public int Dep_Id { get; set; }
        public virtual Department Department { get; set; } = null!;
        // Navigation property for the many-to-many relationship with Course through Stud_Course
        [InverseProperty(nameof(Stud_Course.Student))]
        public virtual ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();
        #endregion

    }
}
