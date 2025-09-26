using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class Instructor
    {

        #region Data Annotations
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Instructor Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Instructor Name must be between 3 and 50 characters")]
        public string Name { get; set; }

        [Range(0, 10000, ErrorMessage = "Bonus must be between 0 and 10000")]
        public decimal Bouns { get; set; }

        [Range(1000, 100000, ErrorMessage = "Salary must be between 1000 and 100000")]
        public decimal Salary { get; set; }

        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        public string Adress { get; set; }

        [Range(1, 500, ErrorMessage = "Hour Rate must be between 1 and 500")]
        public decimal HourRate { get; set; }


        [ForeignKey(nameof(Department))]
        public int Dep_Id { get; set; }
        public virtual Department Department { get; set; }

        [InverseProperty(nameof(Course_Inst.Instructor))]
        public virtual  ICollection<Course_Inst> Course_Instructors { get; set; } = new HashSet<Course_Inst>();

        #endregion


    }
}
