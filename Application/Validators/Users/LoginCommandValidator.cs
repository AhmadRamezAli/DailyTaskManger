using Application.Commands.Users.LoginUser;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators.Users
{
    public class LoginCommandValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(e => e.Email).NotEmpty().WithMessage("EMAIL_IS_ReQUIRED");
            RuleFor(e => e.Password).NotEmpty().WithMessage("PASSWORD_IS_REQUIRED");

        }

    }
}
