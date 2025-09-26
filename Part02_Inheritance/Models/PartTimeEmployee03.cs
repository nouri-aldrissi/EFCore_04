using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Part02_Inheritance.Models
{
    internal class PartTimeEmployee03 : Employees03
    {
        public decimal HourRate { get; set; }
        public int CountOfHours { get; set; }
    }
}
