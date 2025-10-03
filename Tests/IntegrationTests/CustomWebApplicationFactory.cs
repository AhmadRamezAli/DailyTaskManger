using Domain.Entites;
using Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.IntegrationTests
{

    public class CustomWebApplicationFactory<TProgram>
        : WebApplicationFactory<TProgram> where TProgram : class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration (SQL Server, etc.)
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

                if (descriptor != null)
                    services.Remove(descriptor);

                // Register an in-memory DB for testing
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase("IntegrationTestsDb");
                });

                // Build service provider to seed test data
                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    db.Database.EnsureCreated();

                    // ✅ Seed test data here
                    if (!db.Users.Any())
                    {
                        var user = new Domain.Entites.User
                        {
                            FirstName = "Test",
                            LastName = "User",
                            Email = "test@test.com",
                            Password = "hashedpassword", // not relevant for this test
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };

                        db.Users.Add(user);
                        

                        var priority = new Domain.Entites.Priority
                        {
                            Name = "High",
                            Value = 1,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        db.Priorities.Add(priority);

                        var status = new Domain.Entites.DailyTaskStatus
                        {
                            Name = "Open",
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        db.DailyTaskStatuses.Add(status);


                        var task = new Domain.Entites.DailyTask
                        {
                            Name = "Test Task",
                            Description = "Integration Test Task",
                            PriorityId = priority.Id,
                            TaskStatusId = status.Id,
                            UserId = user.Id,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };

                        db.DailyTasks.Add(task);
                        db.SaveChanges();
                    }

                }
            });
        }
    }

}