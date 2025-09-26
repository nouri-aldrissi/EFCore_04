using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Part02_Inheritance.Models
{
    internal class PartTimeEmployee02 : Employee02
    {
        public decimal HourRate { get; set; }
        public int CountOfHours { get; set; }
    }
}
