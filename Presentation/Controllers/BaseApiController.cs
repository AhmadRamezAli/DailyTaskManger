using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class BaseApiController:ControllerBase
    {
        protected readonly ISender _sender;

        public BaseApiController(ISender sender)
        {
            _sender = sender;
        }
    }
}
