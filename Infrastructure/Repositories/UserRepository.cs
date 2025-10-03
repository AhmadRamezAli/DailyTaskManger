

using Domain.Entites;
using Domain.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<User> GetByEmail(string email)
        {
            var user = await _context.Users.Where(e => e.Email == email)
                .Include(el => el.UserRoles)
                .ThenInclude(el => el.Role).FirstOrDefaultAsync();
                  
            return user;

        }
    }
}
