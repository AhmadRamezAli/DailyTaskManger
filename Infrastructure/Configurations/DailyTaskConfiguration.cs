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
    public class DailyTaskConfiguration : IEntityTypeConfiguration<DailyTask>
    {
        public void Configure(EntityTypeBuilder<DailyTask> builder)
        {
            builder.HasKey(dt => dt.Id);

            builder.Property(dt => dt.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(dt => dt.Description)
                .HasMaxLength(1000);


            builder.HasOne(dt => dt.Priority)
                   .WithMany(e=>e.DailyTasks)   // If Priority does not have a DailyTasks collection
                   .HasForeignKey(dt => dt.PriorityId);

            builder.HasOne(dt => dt.TaskStatus)
                   .WithMany(e=>e.Tasks)
                   .HasForeignKey(dt => dt.TaskStatusId);

            builder.HasOne(dt => dt.User)
                   .WithMany(u => u.DailyTasks)  // if User has DailyTasks
                   .HasForeignKey(dt => dt.UserId);

        }
    }
}
