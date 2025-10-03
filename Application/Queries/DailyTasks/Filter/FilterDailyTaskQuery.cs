using Application.Abstractions;
using Application.Dtos;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.DailyTasks.Search
{
    public class FilterDailyTaskQuery : IQuery<Result<PaginatedResult<DailyTaskDto>>>
    {
        public string Searchterm { get; set; }
        public List<int> Categories { get; set; }
        public int PageSize {  get; set; }
        public int Page {  get; set; }
    }
}
