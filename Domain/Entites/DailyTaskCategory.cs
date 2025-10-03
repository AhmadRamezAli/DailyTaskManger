using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entites
{
    public class DailyTaskCategory
    {
        public int Id {  get; set; }
        public int CategoryId {  get; set; }
        public int DailyTaskId {  get; set; }

        public Category Category { get; set; }
        public DailyTask DailyTask { get; set; }
    }
}
