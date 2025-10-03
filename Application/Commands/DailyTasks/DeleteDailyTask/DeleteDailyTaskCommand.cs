using Application.Abstractions;
using Domain.Entites;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.DailyTasks.DeleteDailyTask
{
    public class DeleteDailyTaskCommand : ICommand<Result<bool>>
    {
        public int UserId {  get; set; }
        public int DailyTaskId { get; set; }

    }
}
