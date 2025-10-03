using Domain.Entites;
using Infrastructure;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Tests.UnitTests
{

    public class DailyTaskRepositoryTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "DailyTaskTestDb")
                .Options;

            var context = new ApplicationDbContext(options);

            // Seed only once
            if (!context.DailyTasks.Any())
            {
                var category1 = new Category { Id = 1, Name = "Work" };
                var category2 = new Category { Id = 2, Name = "Personal" };

                var task1 = new DailyTask
                {
                    Id = 1,
                    Name = "Write report",
                    Description = "Write annual report",
                    Priority = new Priority { Id = 1, Name = "High", Value = 3 },
                    TaskStatus = new DailyTaskStatus { Id = 1, Name = "Pending" },
                    User = new User { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@test.com", Password = "123" },
                    Categories = new List<DailyTaskCategory>
                    {
                        new DailyTaskCategory { Category = category1 }
                    }
                };

                var task2 = new DailyTask
                {
                    Id = 2,
                    Name = "Buy groceries",
                    Description = "Milk and Bread",
                    Priority = new Priority { Id = 2, Name = "Low", Value = 1 },
                    TaskStatus = new DailyTaskStatus { Id = 2, Name = "Done" },
                    User = new User { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane@test.com", Password = "123" },
                    Categories = new List<DailyTaskCategory>
                    {
                        new DailyTaskCategory { Category = category2 }
                    }
                };

                context.Categories.AddRange(category1, category2);
                context.DailyTasks.AddRange(task1, task2);
                context.SaveChanges();
            }

            return context;
        }

        [Fact]
        public async Task GetFilteredList_ShouldReturnTasks_WhenNameMatches()
        {
            var context = GetDbContext();
            var repo = new DailyTaskRepository(context);

            var result = await repo.GetFilteredList(1, 10, "report", null);

            Assert.Single(result.Data);
            Assert.Equal("Write report", result.Data.First().Name);
        }

        [Fact]
        public async Task GetFilteredList_ShouldReturnTasks_WhenCategoryMatches()
        {
            var context = GetDbContext();
            var repo = new DailyTaskRepository(context);

            var result = await repo.GetFilteredList(1, 10, null, new List<int> { 2 });

            Assert.Single(result.Data);
            Assert.Equal("Buy groceries", result.Data.First().Name);
        }

        [Fact]
        public async Task GetFilteredList_ShouldReturnPaginatedData()
        {
            var context = GetDbContext();
            var repo = new DailyTaskRepository(context);

            var result = await repo.GetFilteredList(1, 1, null, null);

            Assert.Equal(1, result.Data.Count());
            Assert.Equal(2, result.TotalCount); // we seeded 2 tasks
            Assert.Equal(2, result.TotalPages);
        }
    }
}

