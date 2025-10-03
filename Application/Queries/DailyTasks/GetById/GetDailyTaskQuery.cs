using Application.Abstractions;
using Domain.Entites;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.DailyTasks.GetById
{
    public class GetDailyTaskQuery : IQuery<Result<DailyTask>>
    {
        public int DailyTaskId { get; set; }

    }
}
