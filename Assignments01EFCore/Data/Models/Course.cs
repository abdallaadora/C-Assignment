using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments01EFCore.Data.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Top_ID { get; set; }

        public Topic Topic { get; set; } = null!;
        public ICollection<Stud_Course> Stud_Courses { get; set; } = null!;
        public ICollection<Course_Inst> Course_Insts { get; set; } = null!;
    }
}
