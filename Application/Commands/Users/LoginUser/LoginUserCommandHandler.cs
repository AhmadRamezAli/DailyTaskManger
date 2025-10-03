using Application.Abstractions;
using Application.Dtos;
using Domain.IRepositories;
using Domain.Utils;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.Users.LoginUser
{
    public class LoginUserCommandHandler : ICommandHandler<LoginUserCommand, Result<LoginUserDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtService _jwtService;
        private readonly IValidator<LoginUserCommand> _validator;

        public LoginUserCommandHandler(IUserRepository userRepository, JwtService jwtService, IValidator<LoginUserCommand> validator)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _validator = validator;
        }

        public async Task<Result<LoginUserDto>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {

            var user = await _userRepository.GetByEmail(request.Email);
            if (user == null)
            {
                return Result<LoginUserDto>.Error("EMAIL_OR_PASSWORD_IS_NOT_CORRECT", null);
            }
            if (SHA256PasswordHasher.Hash(request.Password) != user.Password)
            {
                return Result<LoginUserDto>.Error("EMAIL_OR_PASSWORD_IS_NOT_CORRECT", null);
            }
            var token = _jwtService.GenerateToken(user.Id);
            var loginUserDto = new LoginUserDto(new UserDto(user), token);
            return Result<LoginUserDto>.Ok("THE_USER_LOGGED_IN_SUCCESSFULLY",loginUserDto);
        }
    }
}
