using Application.Abstractions;
using Application.Dtos;
using Domain.Entites;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.DailyTasks.GetAll
{
    public class GetAllDailyTaskQuery : IQuery<Result<PaginatedResult<DailyTaskDto>>>
    {
        public int PageSize {  get; set; }
        public int Page {  get; set; }

    }
}
