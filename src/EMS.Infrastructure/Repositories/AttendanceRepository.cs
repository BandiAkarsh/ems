using Microsoft.EntityFrameworkCore;
using EMS.Core.Entities;
using EMS.Infrastructure.Data;

namespace EMS.Infrastructure.Repositories;

public interface IAttendanceRepository : IRepository<Attendance>
{
    Task<IEnumerable<Attendance>> GetByEmployeeAsync(int employeeId);
    Task<Attendance?> GetByDateAsync(int employeeId, DateTime date);
    Task<IEnumerable<Attendance>> GetMonthlyAttendanceAsync(int employeeId, int year, int month);
}

public class AttendanceRepository : Repository<Attendance>, IAttendanceRepository
{
    public AttendanceRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Attendance>> GetByEmployeeAsync(int employeeId)
    {
        return await _dbSet.Where(a => a.EmployeeId == employeeId)
            .OrderByDescending(a => a.Date)
            .ToListAsync();
    }

    public async Task<Attendance?> GetByDateAsync(int employeeId, DateTime date)
    {
        return await _dbSet.FirstOrDefaultAsync(a =>
            a.EmployeeId == employeeId && a.Date.Date == date.Date);
    }

    public async Task<IEnumerable<Attendance>> GetMonthlyAttendanceAsync(int employeeId, int year, int month)
    {
        return await _dbSet.Where(a =>
            a.EmployeeId == employeeId &&
            a.Date.Year == year &&
            a.Date.Month == month)
            .OrderBy(a => a.Date)
            .ToListAsync();
    }
}