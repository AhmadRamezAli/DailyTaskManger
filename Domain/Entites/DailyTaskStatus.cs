using Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entites
{
    public class DailyTaskStatus:BaseEntity<int>
    {
        public string Name {  get; set; }
        public List<DailyTask> Tasks { get; set; }
    }
}
