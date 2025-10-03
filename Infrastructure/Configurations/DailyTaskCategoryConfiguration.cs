using Domain.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configurations
{
    public class DailyTaskCategoryConfiguration : IEntityTypeConfiguration<DailyTaskCategory>
    {
        public void Configure(EntityTypeBuilder<DailyTaskCategory> builder)
        {
            builder.HasKey(dtc => dtc.Id);

            builder.HasOne(dc => dc.DailyTask)
                   .WithMany(dt => dt.Categories)
                   .HasForeignKey(dc => dc.DailyTaskId);

            builder.HasOne(dc => dc.Category)
                   .WithMany(c => c.DailyTasks)
                   .HasForeignKey(dc => dc.CategoryId);
        }
    }
}
