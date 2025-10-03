using Application.Abstractions;
using Domain.Entites;
using Domain.IRepositories;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries.DailyTasks.GetById
{
    internal class GetDailyTaskQueryHandler : IQueryHandler<GetDailyTaskQuery, Result<DailyTask>>
    {
        private readonly IDailyTaskRepository _repository;

        public GetDailyTaskQueryHandler(IDailyTaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<DailyTask>> Handle(GetDailyTaskQuery query, CancellationToken cancellationToken)
        {
            var dailyTask = await _repository.GetById(query.DailyTaskId);
            if (dailyTask == null)
            {

                return Result<DailyTask>.Error("DAILY_TASK_DOES_NOT_EXIST", null);
            }
            return Result<DailyTask>.Ok("DAILY_TASK_RETURNED_SUCCESSFULLY", dailyTask);
        }
    }
}
