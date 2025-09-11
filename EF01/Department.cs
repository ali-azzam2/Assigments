using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01
{
    internal class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey(nameof(Instructor))]
        public int Ins_Id { get; set; } // FK

        public Instructor Instructor { get; set; }

        public DateOnly HiringDate { get; set; }
    }
}
