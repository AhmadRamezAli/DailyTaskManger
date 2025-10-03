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
    public class TaskStatusSeeder : IDataSeeder
    {
        private readonly ITaskStatusRepository _statusRepository;
        private readonly IUnitOfWork _unitOfWork;

        public TaskStatusSeeder(ITaskStatusRepository statusRepository, IUnitOfWork unitOfWork)
        {
            _statusRepository = statusRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute()
        {
            if (_statusRepository.GetAll().Result.Any()) return;

            var statuses = new List<DailyTaskStatus>
            {
                new  DailyTaskStatus{ Name = "Pending", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new DailyTaskStatus { Name = "In PDailyTaskStatusrogress", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new DailyTaskStatus { Name = "Completed", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            await _statusRepository.CreateRange(statuses);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
