using Domain.Abstractions;
using Domain.Entites;
using Domain.IRepositories;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Seeders
{

    public class UserSeeder : IDataSeeder
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly List<User> _users = new List<User>
            {
                new User
                {
                    FirstName = "Ali",
                    LastName = "Hassan",
                    Email = "ali.hassan@example.com",
                    Password = SHA256PasswordHasher.Hash("Password123!"), // hash in real apps
                                        UserRoles = new List<UserRole>
                    {
                    new UserRole
                    {
                        RoleId=RoleSeeder.ownerRole[0].Id,
                    }
                    }

                },
                new User
                {
                    FirstName = "Sara",
                    LastName = "Ahmed",
                    Email = "sara.ahmed@example.com",
                    Password =SHA256PasswordHasher.Hash( "password123"),
                    UserRoles = new List<UserRole>
                    {
                    new UserRole
                    {
                        RoleId=RoleSeeder.ownerRole[0].Id,
                    }
                    }
                },
                new User
                {
                    FirstName = "Omar",
                    LastName = "Khaled",
                    Email = "omar.khaled@example.com",
                    Password = SHA256PasswordHasher.Hash("password123"),
                                        UserRoles = new List<UserRole>
                    {
                    new UserRole
                    {
                        RoleId=RoleSeeder.ownerRole[0].Id,
                    }
                    }
                },
                new User
                {
                    FirstName = "Lina",
                    LastName = "Yousef",
                    Email = "lina.yousef@example.com",
                    Password = SHA256PasswordHasher.Hash("password123"),
                    UserRoles = new List<UserRole>
                    {
                    new UserRole
                    {
                        RoleId=RoleSeeder.ownerRole[0].Id,
                    }
                    }
}};

        public UserSeeder(IUnitOfWork unitOfWork, IUserRepository userRepository, IUserRoleRepository userRoleRepository)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
        }

        public async Task Execute()
        {
            if (_userRepository.GetAll().Result.Any()) return;


            var users= await _userRepository.CreateRange(_users);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
