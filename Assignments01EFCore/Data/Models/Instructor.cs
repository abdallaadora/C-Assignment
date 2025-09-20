using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments01EFCore.Data.Models
{
    internal class Instructor
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public decimal Bouns { get; set; }

        public decimal Salary { get; set; }

        public string? Adress { get; set; }

        public decimal  HourRate { get; set; }

        public int Dept_Id { get; set; }

        public Department Department { get; set; } = null!;

        public ICollection<Course_Inst> Course_Insts { get; set; } = null!;
    }
}
