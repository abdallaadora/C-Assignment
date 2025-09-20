using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments01EFCore.Data.Models
{
    internal class Stud_Course
    {
        [Key]
        public int Stud_Id { get; set; }

        public int Course_Id { get; set; }

        public string Grade { get; set; } = null!;

        public Course Course { get; set; } = null!;

        public Student Student { get; set; } = null!;

    }
}
