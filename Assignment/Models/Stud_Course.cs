using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
namespace Assignment.Models
{
    [PrimaryKey(nameof(stud_ID), nameof(Course_ID))]
    internal class Stud_Course
    {

        [ForeignKey(nameof(Student))]
        public int stud_ID { get; set; }

        [InverseProperty(nameof(Student.Stud_Courses))]
        public virtual Student Student { get; set; } = null!;
        [ForeignKey(nameof(Course))]
        public int Course_ID { get; set; }
        [InverseProperty(nameof(Course.Stud_Courses))]
        public virtual Course Course { get; set; } = null!;

        public double Grade { get; set; }
       
    }
}
