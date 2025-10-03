using Domain.Abstractions;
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
    public class TaskStatusRepository : BaseRepository<DailyTaskStatus>, ITaskStatusRepository
    {
        public TaskStatusRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
