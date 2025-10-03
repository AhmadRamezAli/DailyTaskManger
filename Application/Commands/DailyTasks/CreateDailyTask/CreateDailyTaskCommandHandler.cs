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
using System.Windows.Input;

namespace Application.Commands.DailyTasks.CreateDailyTask
{
    public class CreateDailyTaskCommandHandler : ICommandHandler<CreateDailyTaskCommand, Result<DailyTaskDto>>
    {
        private readonly IDailyTaskRepository _dailyTaskRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPriorityRepository _priorityRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ITaskStatusRepository _taskStatusRepository;

        public CreateDailyTaskCommandHandler(IDailyTaskRepository dailyTaskRepository, IUserRepository userRepository, IPriorityRepository priorityRepository, IUnitOfWork unitOfWork, ICategoryRepository categoryRepository, ITaskStatusRepository taskStatusRepository)
        {
            _dailyTaskRepository = dailyTaskRepository;
            _userRepository = userRepository;
            _priorityRepository = priorityRepository;
            _unitOfWork = unitOfWork;
            _categoryRepository = categoryRepository;
            _taskStatusRepository = taskStatusRepository;
        }
        public async Task<Result<DailyTaskDto>> Handle(CreateDailyTaskCommand command, CancellationToken cancellationToken)
        {
            // Validate User
            var user = await _userRepository.GetById(command.UserId);
            if (user == null)
                return Result<DailyTaskDto>.Error("USER_DOES_NOT_EXIST", null);

            // Validate Status
            var status = await _taskStatusRepository.GetById(command.TaskStatusId);
            if (status == null)
                return Result<DailyTaskDto>.Error("STATUS_DOES_NOT_EXIST", null);

            // Validate Categories
            var categories = await _categoryRepository.GetAll();
            var selectedCategories = categories
                .Where(c => command.CategoriesId.Contains(c.Id))
                .ToList();

            if (!selectedCategories.Any() || selectedCategories.Count() != command.CategoriesId.Count())
                return Result<DailyTaskDto>.Error("ONE_OR_MORE_CATEGORIES_DOES_NOT_EXIST", null);

            // Validate Priority
            var priority = await _priorityRepository.GetById(command.PriorityId);
            if (priority == null)
                return Result<DailyTaskDto>.Error("PRIORITY_DOES_NOT_EXIST", null);

            // Build DailyTask
            var dailyTask = new DailyTask
            {
                Name = command.Name,
                Description = command.Description,
                TaskStatusId = status.Id,
                PriorityId = priority.Id,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false,
                Categories = new List<DailyTaskCategory>()
            };

            // Insert relation entries DailyTaskCategory
            foreach (var category in selectedCategories)
            {
                dailyTask.Categories.Add(new DailyTaskCategory
                {
                    CategoryId = category.Id,
                    DailyTask = dailyTask
                });
            }

            // Persist Task
            await _dailyTaskRepository.Create(dailyTask);
            await _unitOfWork.SaveChangesAsync();

            // Map DTO
            var taskDto = new DailyTaskDto
            {
                Id = dailyTask.Id,
                Name = dailyTask.Name,
                Description = dailyTask.Description,
                CreatedAt = dailyTask.CreatedAt,
                UpdatedAt = dailyTask.UpdatedAt,
                UserDto = new UserDto(dailyTask.User.Id, dailyTask.User.FirstName, dailyTask.User.LastName, dailyTask.User.CreatedAt, dailyTask.User.UpdatedAt, dailyTask.User.Email),
                PriorityDto = new PriorityDto(dailyTask.Priority.Id, dailyTask.Priority.Value, dailyTask.Priority.Name),
                TaskStatusDto = new TaskStatusDto(dailyTask.TaskStatus.Id, dailyTask.TaskStatus.Name),
                CategoriesDto = selectedCategories.Select(e=> new CategoryDto (e.Id,e.Name )).ToList()
            };

            return Result<DailyTaskDto>.Ok("DAILY_TASK_CREATED_SUCCESSFULLY",taskDto);
        }

    }
}
