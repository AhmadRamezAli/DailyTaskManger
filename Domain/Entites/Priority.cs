using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Abstractions;

namespace Domain.Entites
{
    public class Priority:BaseEntity<int>
    {
        public string Name {  get; set; }
        public int Value {  get; set; }
        public List<DailyTask>DailyTasks { get; set; }


    }
}
