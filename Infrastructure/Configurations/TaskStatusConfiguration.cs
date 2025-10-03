using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entites;

namespace Infrastructure.Configurations
{
    public class TaskStatusConfiguration : IEntityTypeConfiguration<DailyTaskStatus>
    {
        public void Configure(EntityTypeBuilder<DailyTaskStatus> builder)
        {
            builder.HasKey(ts => ts.Id);

            builder.Property(ts => ts.Name)
                .IsRequired()
                .HasMaxLength(50);
            //builder.HasMany<DailyTask>().WithOne().HasForeignKey(d => d.TaskStatus);
        }
    }

}
