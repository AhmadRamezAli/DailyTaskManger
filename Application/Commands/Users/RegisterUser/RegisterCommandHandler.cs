//using Application.Abstractions;
//using Application.Dtos;
//using Domain.Abstractions;
//using Domain.IRepositories;
//using Domain.Utils;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Application.Commands.Users.RegisterUser
//{

//    public class RegisterCommandHandler : ICommandHandler<RegisterUserCommand, Result<UserDto>>
//    {

//        private readonly IUserRepository _userRepository;
//        private readonly IAuthenticationService _authenticationService;
//        private readonly IUnitOfWork _unitOfWork;

//        public RegisterCommandHandler(IUserRepository userRepository, IAuthenticationService authenticationService, IUnitOfWork unitOfWork)
//        {
//            _userRepository = userRepository;
//            _authenticationService = authenticationService;
//            _unitOfWork = unitOfWork;
//        }

//        public async Task<Result<UserDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
//        {
//            var  user= _userRepository.GetByEmail(request.Email);
//            if (user != null)
//            {
//                return Result<UserDto>.Error("THIS_USER_IS_REGISTERED_BEFORE",null);
//            }
            
//        }
//    }
//}
