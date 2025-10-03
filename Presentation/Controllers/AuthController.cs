using Application.Commands.Users.LoginUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Route("api/auth")]

    public class AuthController:BaseApiController
    {
        public AuthController(ISender sender) : base(sender)
        {
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]LoginUserCommand command,CancellationToken cancellationToken)
        {
            var response =await _sender.Send(command);
            return Ok(response);

        }
        
    }
}
