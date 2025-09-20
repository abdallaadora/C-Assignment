using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignments01EFCore.Data.Models
{
    internal class Topic
    {
        [Key]
        public int Id { get; set; }

        [Column("TopicName" ,TypeName ="varchar(50)")]
        public string Name { get; set; } = null!;

        public ICollection<Course> Courses { get; set; } = null!;
    }
}
