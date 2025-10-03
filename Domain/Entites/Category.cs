using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Abstractions;

namespace Domain.Entites
{
    public class Category :BaseEntity<int>
    {
        public string Name {  get; set; }
        public List<DailyTaskCategory> DailyTasks { get; set; }
    }
}
