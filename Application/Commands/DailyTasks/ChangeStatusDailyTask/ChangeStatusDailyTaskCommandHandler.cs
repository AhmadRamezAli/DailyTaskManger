using Application.Abstractions;
using Application.Dtos;
using Domain.Abstractions;
using Domain.Entites;
using Domain.IRepositories;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.DailyTasks.ChangeStatusDailyTask
{
    internal class ChangeStatusDailyTaskCommandHandler : ICommandHandler<ChangeStatusDailyTaskCommand, Result<DailyTaskDto>>
    {
        private readonly IDailyTaskRepository _dailyTaskRepository;
        private readonly ITaskStatusRepository _taskStatusRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ChangeStatusDailyTaskCommandHandler(IDailyTaskRepository dailyTaskRepository, ITaskStatusRepository taskStatusRepository, IUnitOfWork unitOfWork)
        {
            _dailyTaskRepository = dailyTaskRepository;
            _taskStatusRepository = taskStatusRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<DailyTaskDto>> Handle(ChangeStatusDailyTaskCommand command, CancellationToken cancellationToken)
        {
            var dailyTask =await _dailyTaskRepository.GetByIdWithDetails(command.DailyTaskId);
            if (dailyTask.User.Id != command.UserId)
            {
                return Result<DailyTaskDto>.Error("YOU_ARE_NOT_THE_OWNER_FOR_THIS_TASK",null);
            }
            // 1. Validate status
            var status = await _taskStatusRepository.GetById(command.StatusId);
            if (status == null)
            {
                return Result<DailyTaskDto>.Error("TASK_STATUS_DOES_NOT_EXIST", null);
            }

            // 2. Validate task
            var task = await _dailyTaskRepository.GetByIdWithDetails(command.DailyTaskId);
            if (task == null)
            {
                return Result<DailyTaskDto>.Error("DAILY_TASK_DOES_NOT_EXIST", null);
            }

            // 3. Update task status
            task.TaskStatusId = command.StatusId;
            task.UpdatedAt = DateTime.UtcNow;

            await _dailyTaskRepository.Update(task);
            await _unitOfWork.SaveChangesAsync();

            // 4. Build DTO
            var dto = new DailyTaskDto
            {
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                Id = task.Id,
                Description = task.Description,
                Name = task.Name,
                PriorityDto = new PriorityDto(task.Priority.Id, task.Priority.Value, task.Priority.Name),
                UserDto = new UserDto(task.User.Id, task.User.FirstName, task.User.LastName, task.User.CreatedAt, task.User.UpdatedAt, task.User.Email),
                TaskStatusDto = new TaskStatusDto(task.TaskStatus.Id, task.TaskStatus.Name),
                CategoriesDto = task.Categories.Select(e => new CategoryDto (e.Category.Id, e.Category.Name )).ToList()
            };

            return Result<DailyTaskDto>.Ok("DAILY_TASK_STATUS_CHANGED_SUCCESSFULLY", dto);
        }
    }
}
