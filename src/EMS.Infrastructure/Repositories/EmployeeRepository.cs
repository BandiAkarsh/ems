using Microsoft.EntityFrameworkCore;
using EMS.Core.Entities;
using EMS.Infrastructure.Data;

namespace EMS.Infrastructure.Repositories;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByEmailAsync(string email);
    Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId);
    Task<IEnumerable<Employee>> GetManagersAsync();
    Task<IEnumerable<Employee>> GetSubordinatesAsync(int managerId);
    Task<Employee?> GetWithDepartmentAsync(int id);
}

public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Employee?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Email == email);
    }

    public async Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId)
    {
        return await _dbSet.Where(e => e.DepartmentId == departmentId).ToListAsync();
    }

    public async Task<IEnumerable<Employee>> GetManagersAsync()
    {
        return await _dbSet.Where(e => e.Subordinates.Any()).ToListAsync();
    }

    public async Task<IEnumerable<Employee>> GetSubordinatesAsync(int managerId)
    {
        return await _dbSet.Where(e => e.ManagerId == managerId).ToListAsync();
    }

    public async Task<Employee?> GetWithDepartmentAsync(int id)
    {
        return await _dbSet.Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id);
    }
}