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
    internal class CourseInstConfiguration : IEntityTypeConfiguration<Course_Inst>
    {
        public void Configure(EntityTypeBuilder<Course_Inst> builder)
        {
            builder.HasKey(ci => new { ci.inst_ID, ci.Course_ID });

            builder.HasOne(ci => ci.Instructor)
                   .WithMany(i => i.Course_Insts)
                   .HasForeignKey(ci => ci.inst_ID)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ci => ci.Course)
                   .WithMany(c => c.Course_Insts)
                   .HasForeignKey(ci => ci.Course_ID)
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
