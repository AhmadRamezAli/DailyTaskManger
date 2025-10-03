using Domain.Abstractions;
using Domain.Entites;
using Domain.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Seeders
{
    public class DailyTaskSeeder : IDataSeeder
    {
        private readonly IDailyTaskRepository _dailyTaskRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPriorityRepository _priorityRepository;
        private readonly ITaskStatusRepository _statusRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DailyTaskSeeder(
            IDailyTaskRepository dailyTaskRepository,
            IUserRepository userRepository,
            IPriorityRepository priorityRepository,
            ITaskStatusRepository statusRepository,
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork)
        {
            _dailyTaskRepository = dailyTaskRepository;
            _userRepository = userRepository;
            _priorityRepository = priorityRepository;
            _statusRepository = statusRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute()
        {
            if (_dailyTaskRepository.GetAll().Result.Any()) return;

            var user = (await _userRepository.GetAll()).FirstOrDefault();
            var priority = (await _priorityRepository.GetAll()).FirstOrDefault(); // Medium
            var status = (await _statusRepository.GetAll()).FirstOrDefault(); // Pending
            var category = (await _categoryRepository.GetAll()).FirstOrDefault();

            if (user == null || priority == null || status == null || category == null) return;

            var task = new DailyTask
            {
                Name = "Finish Clean Architecture setup",
                Description = "Complete seeding and JWT authentication setup",
                UserId = user.Id,
                PriorityId = priority.Id,
                TaskStatusId = status.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Categories = new List<DailyTaskCategory>
                {
                    new DailyTaskCategory { CategoryId = category.Id }
                }
            };

           await  _dailyTaskRepository.Create(task);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
