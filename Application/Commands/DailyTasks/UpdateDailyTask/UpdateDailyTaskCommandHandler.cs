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

namespace Application.Commands.DailyTasks.UpdateDailyTask
{
    public class UpdateDailyTaskCommandHandler : ICommandHandler<UpdateDailyTaskCommand, Result<DailyTaskDto>>
    {
        private readonly IDailyTaskRepository _dailyTaskRepository;
        private readonly IPriorityRepository _priorityRepository;
        private readonly ITaskStatusRepository _taskStatusRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITaskStatusRepository _statusRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryRepository _categoryRepository;

        public UpdateDailyTaskCommandHandler(IDailyTaskRepository dailyTaskRepository, IPriorityRepository priorityRepository, ITaskStatusRepository taskStatusRepository, IUserRepository userRepository, ITaskStatusRepository statusRepository, IUnitOfWork unitOfWork, ICategoryRepository categoryRepository)
        {
            _dailyTaskRepository = dailyTaskRepository;
            _priorityRepository = priorityRepository;
            _taskStatusRepository = taskStatusRepository;
            _userRepository = userRepository;
            _statusRepository = statusRepository;
            _unitOfWork = unitOfWork;
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<DailyTaskDto>> Handle(UpdateDailyTaskCommand command, CancellationToken cancellationToken)
        {
            var dailyTask = await _dailyTaskRepository.GetByIdWithDetails(command.Id);
            if (dailyTask.User.Id != command.UserId)
            {
                return Result<DailyTaskDto>.Error("YOU_ARE_NOT_THE_OWNER_FOR_THIS_TASK", null);
            }
            // 1. Validate DailyTask exists
            var existing = await _dailyTaskRepository.GetByIdWithDetails(command.Id);
            if (existing == null)
                return Result<DailyTaskDto>.Error("DAILY_TASK_DOES_NOT_EXIST", null);

            // 2. Validate Priority
            var priority = await _priorityRepository.GetById(command.PriorityId);
            if (priority == null)
                return Result<DailyTaskDto>.Error("PRIORITY_DOES_NOT_EXIST", null);

            // 3. Validate TaskStatus
            var taskStatus = await _taskStatusRepository.GetById(command.TaskStatusId);
            if (taskStatus == null)
                return Result<DailyTaskDto>.Error("TASK_STATUS_DOES_NOT_EXIST", null);

            // 4. Validate User
            var user = await _userRepository.GetById(command.UserId);
            if (user == null)
                return Result<DailyTaskDto>.Error("USER_DOES_NOT_EXIST", null);

            // 5. Validate Categories
            var allCategories = await _categoryRepository.GetAll();
            var selectedCategories = allCategories
                .Where(c => command.CategoriesId.Contains(c.Id))
                .ToList();

            if (!selectedCategories.Any() || selectedCategories.Count() != command.CategoriesId.Count())
                return Result<DailyTaskDto>.Error("ONE_OR_MORE_CATEGORIES_DO_NOT_EXIST", null);

            // 6. Update entity
            existing.Name = command.Name;
            existing.Description = command.Description;
            existing.PriorityId = priority.Id;
            existing.TaskStatusId = taskStatus.Id;
            existing.UserId = user.Id;
            existing.UpdatedAt = DateTime.UtcNow;
            // 7. Update Categories (clear old, add new)
            foreach (var category in selectedCategories)
            {
                existing.Categories.Add(new DailyTaskCategory
                {
                    DailyTaskId = existing.Id,
                    CategoryId = category.Id
                });
            }

            _dailyTaskRepository.Update(existing);
            await _unitOfWork.SaveChangesAsync();

            // 8. Map to DTO
            var dto = new DailyTaskDto
            {
                Id = existing.Id,
                Name = existing.Name,
                Description = existing.Description,
                CreatedAt = existing.CreatedAt,
                UpdatedAt = existing.UpdatedAt,
                PriorityDto = new PriorityDto(existing.Priority.Id, existing.Priority.Value, existing.Priority.Name),
                TaskStatusDto = new TaskStatusDto(existing.TaskStatus.Id, existing.TaskStatus.Name),
                UserDto = new UserDto(existing.User.Id, existing.User.FirstName, existing.User.LastName, existing.User.CreatedAt, existing.User.UpdatedAt, existing.User.Email),
                CategoriesDto = existing.Categories.Select(e => new CategoryDto(e.Category.Id,e.Category.Name)).ToList()
            };

            return Result<DailyTaskDto>.Ok("DAILY_TASK_UPDATED_SUCCESSFULLY",dto);
        }

    }
}
