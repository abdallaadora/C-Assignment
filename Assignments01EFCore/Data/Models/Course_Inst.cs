using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments01EFCore.Data.Models
{
    internal class Course_Inst
    {
        
        public int inst_ID { get; set; }
        public int Course_ID { get; set; }
        public string evaluate { get; set; } = null!;

        public Course Course { get; set; } = null!;

        public Instructor Instructor { get; set; } = null!;
    }
}
