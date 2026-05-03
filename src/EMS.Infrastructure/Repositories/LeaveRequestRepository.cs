using Microsoft.EntityFrameworkCore;
using EMS.Core.Entities;
using EMS.Core.Enums;
using EMS.Infrastructure.Data;

namespace EMS.Infrastructure.Repositories;

public interface ILeaveRequestRepository : IRepository<LeaveRequest>
{
    Task<IEnumerable<LeaveRequest>> GetByEmployeeAsync(int employeeId);
    Task<IEnumerable<LeaveRequest>> GetPendingAsync();
    Task<LeaveRequest?> GetWithDetailsAsync(int id);
}

public class LeaveRequestRepository : Repository<LeaveRequest>, ILeaveRequestRepository
{
    public LeaveRequestRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<LeaveRequest>> GetByEmployeeAsync(int employeeId)
    {
        return await _dbSet.Where(lr => lr.EmployeeId == employeeId)
            .OrderByDescending(lr => lr.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<LeaveRequest>> GetPendingAsync()
    {
        return await _dbSet.Include(lr => lr.Employee)
            .Where(lr => lr.Status == LeaveStatus.Pending)
            .OrderBy(lr => lr.CreatedAt)
            .ToListAsync();
    }

    public async Task<LeaveRequest?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(lr => lr.Employee)
            .ThenInclude(e => e!.Department)
            .Include(lr => lr.ApprovedBy)
            .FirstOrDefaultAsync(lr => lr.Id == id);
    }
}