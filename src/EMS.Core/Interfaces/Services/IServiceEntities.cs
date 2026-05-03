using EMS.Core.DTOs;

namespace EMS.Core.Interfaces.Services;

public interface ILeaveRequestService
{
    Task<IEnumerable<LeaveRequestDto>> GetAllAsync();
    Task<LeaveRequestDto?> GetByIdAsync(int id);
    Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto dto);
    Task<LeaveRequestDto> UpdateAsync(UpdateLeaveRequestDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<LeaveRequestDto>> GetByEmployeeAsync(int employeeId);
    Task<LeaveRequestDto> ApproveAsync(ApproveLeaveRequestDto dto);
    Task<IEnumerable<LeaveRequestDto>> GetPendingAsync();
}

public interface IAttendanceService
{
    Task<IEnumerable<AttendanceDto>> GetAllAsync();
    Task<AttendanceDto?> GetByIdAsync(int id);
    Task<AttendanceDto> CreateAsync(CreateAttendanceDto dto);
    Task<AttendanceDto> UpdateAsync(UpdateAttendanceDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<AttendanceDto>> GetByEmployeeAsync(int employeeId);
    Task<IEnumerable<AttendanceDto>> GetByDateAsync(DateTime date);
    Task<AttendanceDto> ClockInAsync(ClockInDto dto);
    Task<AttendanceDto> ClockOutAsync(ClockOutDto dto);
    Task<AttendanceDto?> GetTodayAttendanceAsync(int employeeId);
}