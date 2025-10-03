using Domain.Entites;
using Domain.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class CategoryRepository:BaseRepository<Category> ,ICategoryRepository
    {

        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
