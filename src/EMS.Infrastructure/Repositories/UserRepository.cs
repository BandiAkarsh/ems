using Microsoft.EntityFrameworkCore;
using EMS.Core.Entities;
using EMS.Infrastructure.Data;

namespace EMS.Infrastructure.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetWithEmployeeAsync(int id);
}

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetWithEmployeeAsync(int id)
    {
        return await _dbSet.Include(u => u.Employee).FirstOrDefaultAsync(u => u.Id == id);
    }
}