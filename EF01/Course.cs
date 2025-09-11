using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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

        [ForeignKey(nameof(Topic))]
        public int Top_Id { get; set; } // FK

        public Topic Topic { get; set; }

        public List<Course_Inst> Instructors { get; set; }

        public List<Stud_Course> Students { get; set; }


    }
}
