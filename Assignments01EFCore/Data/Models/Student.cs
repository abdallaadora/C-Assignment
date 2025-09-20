using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments01EFCore.Data.Models
{
    internal class Student
    {
        [Key]
        public int Id { get; set; }
        [Required , Column(TypeName ="varchar(50)")]
        public string FName { get; set; } = null!;
        [Required, Column(TypeName = "varchar(50)")]

        public string LName { get; set; } = null!;

        public string? Address { get; set; }

        public int Age { get; set; }

        public int Dep_Id { get; set; }

      
        public ICollection<Stud_Course> Stud_Courses { get; set; } = null!;

        public Department Department { get; set; } = null!;


    }
}
