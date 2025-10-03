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
    public class PrioritySeeder : IDataSeeder
    {
        private readonly IPriorityRepository _priorityRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PrioritySeeder(IPriorityRepository priorityRepository, IUnitOfWork unitOfWork)
        {
            _priorityRepository = priorityRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute()
        {
            if (_priorityRepository.GetAll().Result.Any()) return;

            var priorities = new List<Priority>
            {
                new Priority { Name = "Low", Value = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Priority { Name = "Medium", Value = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Priority { Name = "High", Value = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

              await  _priorityRepository.CreateRange(priorities);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
