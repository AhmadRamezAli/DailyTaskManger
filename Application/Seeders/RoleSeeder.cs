using Domain.Abstractions;
using Domain.Entites;
using Domain.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Seeders
{
    public class RoleSeeder : IDataSeeder
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;
        public  static List<Role> ownerRole { get; set; } = new List<Role>{ new Role { Name = "Owner", Id = 1 } };
        public  List<Role> Role { get; set; } = new List<Role> { new Role { Name = "Owner" }, new Role { Name = "Guest" } };

        public RoleSeeder(IRoleRepository roleRepository, IUnitOfWork unitOfWork)
        {
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute()
        {
            if (_roleRepository.GetAll().Result.Any()) return;



             var ownerRole = await _roleRepository.CreateRange(Role);
                
            await _unitOfWork.SaveChangesAsync();
        }
    }
}