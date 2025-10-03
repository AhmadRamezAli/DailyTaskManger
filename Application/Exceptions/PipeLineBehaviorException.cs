using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Exceptions
{
    public class PipeLineBehaviorException:Exception
    {
        public PipeLineBehaviorException(List<string>? messages) 
        {
            Messages = messages;
        }

        public List<string> Messages { get; set; }

    }
}
