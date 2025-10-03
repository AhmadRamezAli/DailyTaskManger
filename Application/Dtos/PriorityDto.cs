using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class PriorityDto
    {
        public PriorityDto(int id, int value, string name)
        {
            Id = id;
            Value = value;
            Name = name;
        }

        public int Id { get; set; }
            public int Value { get; set; }
            public string Name { get; set; }
    }
}
