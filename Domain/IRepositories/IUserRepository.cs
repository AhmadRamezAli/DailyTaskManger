using Domain.Abstractions;
using Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.IRepositories
{
    public interface IUserRepository:IBaseRepository<User>
    {
        public  Task<User> GetByEmail(string email);
    }
}
