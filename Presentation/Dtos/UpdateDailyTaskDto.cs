using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Dtos
{
    public class UpdateDailyTaskDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int PriorityId { get; set; }
        public int TaskStatusId { get; set; }
        public List<int> CategoriesId { get; set; }

    }
}
