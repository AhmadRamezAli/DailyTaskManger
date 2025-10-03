using Application.Abstractions;
using Application.Dtos;
using Domain.Entites;
using Domain.IRepositories;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.DailyTasks.GetAll
{
    public class GetAllDailyTaskQueryHandler : IQueryHandler<GetAllDailyTaskQuery, Result<PaginatedResult<DailyTaskDto>>>
    {
        private readonly IDailyTaskRepository _repository;

        public GetAllDailyTaskQueryHandler(IDailyTaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<PaginatedResult<DailyTaskDto>>> Handle(GetAllDailyTaskQuery query, CancellationToken cancellationToken)
        {
            var dailyTasks = await _repository.GetTasksList(query.Page, query.PageSize);
            if (!dailyTasks.Data.Any())
            {
                return Result<PaginatedResult<DailyTaskDto>>.Error("NO_DAILY_TASKS_EXIST", null);

            }
            return Result<PaginatedResult<DailyTaskDto>>.Ok("DAILY_TASKS_RETURNED_SUCCESSFULLY", new PaginatedResult<DailyTaskDto>
            {
                Data = dailyTasks.Data.Select(
                e => new DailyTaskDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    CreatedAt = e.CreatedAt,
                    UpdatedAt = e.UpdatedAt,
                    UserDto = new UserDto(e.User.Id, e.User.FirstName, e.User.LastName, e.User.CreatedAt, e.User.UpdatedAt, e.User.Email),
                    PriorityDto = new PriorityDto(e.Priority.Id, e.Priority.Value, e.Priority.Name),
                    TaskStatusDto = new TaskStatusDto(e.TaskStatus.Id, e.TaskStatus.Name),
                    CategoriesDto = e.Categories.Select(e => new CategoryDto(e.Category.Id, e.Category.Name)).ToList()
                }
                ).ToList(),
                PageSize = dailyTasks.PageSize,
                Page = dailyTasks.Page,
                HasNextPage = dailyTasks.HasNextPage,
                HasPreviousPage = dailyTasks.HasPreviousPage,
                TotalCount = dailyTasks.TotalCount,
                TotalPages = dailyTasks.TotalPages,
            });
        }

    }
}
