using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Part02_Inheritance.Models
{
    internal class FullTimeEmployee02 : Employee02
    {
        public decimal Salary { get; set; }
        public DateTime StartDate { get; set; }
    }
  
}
