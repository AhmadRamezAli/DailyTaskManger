using Application.Abstractions;
using Application.Dtos;
using Domain.Entites;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.DailyTasks.UpdateDailyTask
{
    public class UpdateDailyTaskCommand : ICommand<Result<DailyTaskDto>>
    {
        public int UserId {  get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int PriorityId { get; set; }
        public int TaskStatusId { get; set; }
        public List<int> CategoriesId { get; set; }
    }

}
