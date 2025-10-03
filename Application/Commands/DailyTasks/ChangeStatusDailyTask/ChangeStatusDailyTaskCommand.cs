using Application.Abstractions;
using Application.Dtos;
using Domain.Entites;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.DailyTasks.ChangeStatusDailyTask
{
    public class ChangeStatusDailyTaskCommand : ICommand<Result<DailyTaskDto>>
    {
        public int UserId { get; set; }
        public int DailyTaskId { get; set; }
        public int StatusId { get; set; }
    }
}
