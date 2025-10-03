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

        public class CategorySeeder : IDataSeeder
        {
            private readonly ICategoryRepository _categoryRepository;
            private readonly IUnitOfWork _unitOfWork;

            public CategorySeeder(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
            {
                _categoryRepository = categoryRepository;
                _unitOfWork = unitOfWork;
            }


            public async Task Execute()
            {
                if (_categoryRepository.GetAll().Result.Any()) return;

                var categories = new List<Category>
            {
                new Category { Name = "Work", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Category { Name = "Personal", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Category { Name = "Shopping", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

                   await _categoryRepository.CreateRange(categories);

                await _unitOfWork.SaveChangesAsync();
            }
        }
}
