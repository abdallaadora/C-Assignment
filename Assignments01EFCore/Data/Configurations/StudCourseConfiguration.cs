using Assignments01EFCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments01EFCore.Data.Configurations
{
    internal class StudCourseConfiguration : IEntityTypeConfiguration<Stud_Course>
    {
        public void Configure(EntityTypeBuilder<Stud_Course> builder)
        {
            builder.HasOne(sc => sc.Student)
                   .WithMany(s => s.Stud_Courses)
                   .HasForeignKey(sc => sc.Stud_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sc => sc.Course)
                    .WithMany(c => c.Stud_Courses)
                    .HasForeignKey(sc => sc.Course_Id)
                    .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
