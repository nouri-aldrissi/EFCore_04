using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class Course_Inst
    {
 
        [Required(ErrorMessage = "Instructor ID is required")]
        public int inst_ID { get; set; }
        public virtual Instructor Instructor { get; set; } = null!;

        [Required(ErrorMessage = "Course ID is required")]
        public int Course_ID { get; set; }
        public virtual  Course Course { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Evaluation cannot exceed 100 characters")]
        public string evaluate { get; set; }
       
    }
}
