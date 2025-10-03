using Domain.Abstractions;
using Domain.Entites;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.IRepositories
{
    public interface IDailyTaskRepository : IBaseRepository<DailyTask>
    {
        public Task<DailyTask> ChangeStatus(int DailyTaskId, int StatusId);
        public Task<PaginatedResult<DailyTask>> GetTasksList(int page, int pageSize);
        public Task<DailyTask> GetByIdWithDetails(int Id);
        public Task<PaginatedResult<DailyTask>> GetAllInCategories(List<int> categories, int page, int pageSize);

        public Task<PaginatedResult<DailyTask>> GetFilteredList(int page, int pageSize, string? name, List<int>? categories);
    }
}