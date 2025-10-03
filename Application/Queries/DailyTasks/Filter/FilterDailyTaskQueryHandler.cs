using Application.Abstractions;
using Application.Dtos;
using Domain.IRepositories;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Queries.DailyTasks.Search
{
    public class FilterDailyTaskQueryHandler : IQueryHandler<FilterDailyTaskQuery, Result<PaginatedResult<DailyTaskDto>>>
    {
        private readonly IDailyTaskRepository _dailyTaskRepository;

        public FilterDailyTaskQueryHandler(IDailyTaskRepository dailyTaskRepository)
        {
            _dailyTaskRepository = dailyTaskRepository;
        }

        public async Task<Result<PaginatedResult<DailyTaskDto>>> Handle(FilterDailyTaskQuery request, CancellationToken cancellationToken)
        {
            var filterResult = await _dailyTaskRepository.GetFilteredList(request.Page, request.PageSize, request.Searchterm, request.Categories);
            return Result<PaginatedResult<DailyTaskDto>>.Ok("", new PaginatedResult<DailyTaskDto>
            {
                Data = filterResult.Data.Select(el => new DailyTaskDto
                {
                    Id = el.Id,
                    Name = el.Name,
                    Description = el.Description,
                    CreatedAt = el.CreatedAt,
                    UpdatedAt = el.UpdatedAt,
                    PriorityDto = new PriorityDto(el.Priority.Id, el.Priority.Value, el.Priority.Name),
                    TaskStatusDto = new TaskStatusDto(el.TaskStatus.Id, el.TaskStatus.Name),
                    UserDto = new UserDto(el.User.Id, el.User.FirstName, el.User.LastName, el.User.CreatedAt, el.User.UpdatedAt, el.User.Email),
                    CategoriesDto = el.Categories.Select(e => new CategoryDto(e.Category.Id, e.Category.Name)).ToList()

                }).ToList(),
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = filterResult.TotalPages,
                HasNextPage = filterResult.HasNextPage,
                HasPreviousPage = filterResult.HasPreviousPage,
                TotalCount = filterResult.TotalCount,
            });



              
        }
    }
}
