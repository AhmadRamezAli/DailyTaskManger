using Domain.Abstractions;
using Domain.Entites;
using Domain.IRepositories;
using Domain.Utils;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{

    public class DailyTaskRepository : BaseRepository<DailyTask>, IDailyTaskRepository
    {

        public DailyTaskRepository(ApplicationDbContext context) : base(context)
        {
        }


        public async Task<DailyTask> ChangeStatus(int DailyTaskId, int StatusId)
        {
            var dailyTask = await _context.DailyTasks.FirstOrDefaultAsync(e => e.Id == DailyTaskId);
            var status = await _context.DailyTaskStatuses.FirstOrDefaultAsync(e => e.Id == StatusId);

            dailyTask.TaskStatus = status;
            dailyTask.TaskStatusId = StatusId;
            _context.DailyTasks.Update(dailyTask);
            return dailyTask;
        }

        public async Task<List<DailyTask>> GetAllInCategories(List<int> categories)
        {
            return await _context.DailyTasks.
                Where(e => e.Categories.Any(e => categories.Contains(e.CategoryId)))
                .OrderBy(e => e.Priority.Value)
                .ToListAsync();
        }

        public async Task<PaginatedResult<DailyTask>> GetAllInCategories(List<int> categories, int page, int pageSize)
        {
            var query = _context.DailyTasks.
                Where(e => e.Categories.Any(e => categories.Contains(e.CategoryId)))
                .OrderBy(e => e.Priority.Value);
            var total = await query.CountAsync();
            var data = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return PaginatedResult<DailyTask>.Create(data, total, page, pageSize);
        }

        public async Task<DailyTask> GetByIdWithDetails(int Id)
        {
            var res = await _context.DailyTasks
                .AsSplitQuery()
                .AsNoTracking()
                .Where(e => e.Id == Id)
                .Include(e => e.Categories)
                .ThenInclude(e => e.Category)
                .Include(e => e.Priority)
                .Include(e => e.TaskStatus)
                .Include(e => e.User)
                .OrderBy(e => e.Priority.Value)
                .OrderByDescending(e => e.Priority)
                .FirstOrDefaultAsync();
            return res;
        }

        public async Task<PaginatedResult<DailyTask>> GetTasksList(int page, int pageSize)
        {
            var query = _context.DailyTasks
                .Include(e => e.Categories)
                .ThenInclude(f => f.Category)
                .Include(r => r.Priority)
                .Include(f => f.TaskStatus)
                .Include(f => f.User)
                .OrderByDescending(e => e.Priority.Value);
            var total = await query.CountAsync();
            var data = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return PaginatedResult<DailyTask>.Create(data, total, page, pageSize);
        }

        public async Task<PaginatedResult<DailyTask>> GetFilteredList(int page, int pageSize, string? name, List<int>? categories)
        {
            var query = _context.DailyTasks
                .Include(e => e.Categories)
                    .ThenInclude(f => f.Category)
                .Include(r => r.Priority)
                .Include(f => f.TaskStatus)
                .Include(f => f.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                var namelike = $"%{name}%";
                query = query.Where(e =>
                    EF.Functions.Like(e.Name, namelike) ||
                    EF.Functions.Like(e.Description, namelike));
            }

            if (categories != null && categories.Any())
            {
                query = query.Where(e => e.Categories.Any(c => categories.Contains(c.CategoryId)));
            }

            var total = await query.CountAsync();

            var data = await query
                .OrderByDescending(e => e.Priority.Value)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return PaginatedResult<DailyTask>.Create(data, total, page, pageSize);
        }


    }
}
