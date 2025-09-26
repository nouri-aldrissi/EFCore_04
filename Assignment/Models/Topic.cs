using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class Topic
    {

        #region Data Annotations
        [Key]
        public int ID { get; set; }
        [Required(ErrorMessage = "Topic Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Topic Name must be between 3 and 50 characters")]
        public string Name { get; set; }
        #endregion
    }
}
