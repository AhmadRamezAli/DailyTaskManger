using Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class DailyTaskDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public UserDto  UserDto { get; set; }
        public PriorityDto PriorityDto { get; set; }
        public TaskStatusDto TaskStatusDto { get; set; }
        public List<CategoryDto> CategoriesDto { get; set; }
       
        
    }

}
