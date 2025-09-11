using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01
{
    internal class Student
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string Lname { get; set; }
        public string Address { get; set; }

        public int Age { get; set; }

        public int Dept_Id { get; set; } // FK

    }
}
