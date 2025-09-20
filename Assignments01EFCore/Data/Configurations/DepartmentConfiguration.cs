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
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
           builder.HasOne(d => d.Instructor)
                  .WithMany()
                  .HasForeignKey(d => d.Ins_ID)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
