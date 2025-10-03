using Domain.Abstractions;
using Domain.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) { 
        
        
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<DailyTask> DailyTasks { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<DailyTaskCategory> DailyTaskCategories { get; set; }
        public DbSet<Priority> Priorities { get; set; }
        public DbSet<DailyTaskStatus> DailyTaskStatuses { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply all configurations automatically
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}
