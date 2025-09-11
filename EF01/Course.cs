using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01
{
    internal class Course
    {
        [Key]
        public int Id { get; set; }
        
        public int Duration { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public int Top_Id { get; set; } // FK

    }
}
