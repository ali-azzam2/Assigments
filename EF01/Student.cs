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

        public int DepartmentId { get; set; } // FK
        public Department Department { get; set; }

        public List<Stud_Course> Courses { get; set; }

    }
}
