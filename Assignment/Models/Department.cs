using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class Department
    {

        #region Data Annotations
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Department Name must be between 3 and 50 characters")]
        public string Name { get; set; }

        [ForeignKey(nameof(Instructor))]
        public int? Ins_ID { get; set; }
        public virtual Instructor? Instructor { get; set; } = null!;

        [Required(ErrorMessage = "Hiring Date is required")]
        public DateTime HiringDate { get; set; }
        
        #endregion
    }
}
