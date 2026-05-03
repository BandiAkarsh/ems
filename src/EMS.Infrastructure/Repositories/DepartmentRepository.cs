using Microsoft.EntityFrameworkCore;
using EMS.Core.Entities;
using EMS.Infrastructure.Data;

namespace EMS.Infrastructure.Repositories;

public interface IDepartmentRepository : IRepository<Department>
{
    Task<Department?> GetWithEmployeesAsync(int id);
}

public class DepartmentRepository : Repository<Department>, IDepartmentRepository
{
    public DepartmentRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Department?> GetWithEmployeesAsync(int id)
    {
        return await _dbSet.Include(d => d.Employees).FirstOrDefaultAsync(d => d.Id == id);
    }
}