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
    internal class Course
    {

        #region Data Annotations

        [Key]
        public int ID { get; set; }

        [Range(1, 300, ErrorMessage = "Duration must be between 1 and 300 hours")]
        public int Duration { get; set; }

        [Required(ErrorMessage = "Course Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Course Name must be between 3 and 50 characters")]
        public string Name { get; set; }

        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Topic ID is required")]
        [ForeignKey(nameof(Topic))]
        public int Top_ID { get; set; }
        public virtual Topic Topic { get; set; } = null!;

        // Navigation property for the many-to-many relationship with Student through Stud_Course
        [InverseProperty(nameof(Stud_Course.Course))]
        public virtual ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();

        [InverseProperty(nameof(Course_Inst.Course))]
        public virtual ICollection<Course_Inst> Course_Instructors { get; set; } = new HashSet<Course_Inst>();
        #endregion
    }
}
