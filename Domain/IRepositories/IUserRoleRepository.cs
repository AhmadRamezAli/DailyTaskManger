using Domain.Abstractions;
using Domain.Entites;
namespace Domain.IRepositories;

public interface IUserRoleRepository : IBaseRepository<UserRole>
{
    public Task<List<UserRole>> GetUserRoles(int userId);

}
