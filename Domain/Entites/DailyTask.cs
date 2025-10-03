using Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entites
{
    public class DailyTask:BaseEntity<int>,ISoftDeletable
    {
        public string Name {  get; set; }
        public string Description { get; set; }
        public List<DailyTaskCategory> Categories { get; set; }
        public Priority Priority { get; set; }
        public int PriorityId {  get; set; }
        public int TaskStatusId {  get; set; }
        public DailyTaskStatus TaskStatus { get; set; }
        public int UserId {  get; set; }
        public User User { get; set; }
        public bool IsDeleted { get ; set; }
    }
}
