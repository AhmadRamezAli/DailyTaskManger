using Application.Abstractions;
using Application.Dtos;
using Application.Validators.Users;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.Users.LoginUser
{
    public class LoginUserCommand:ICommand<Result<LoginUserDto>>
    {

        public string Email { get; set; }
        public string Password { get; set; }
    }
}
