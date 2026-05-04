using System.Linq;
using EMS.Core.DTOs;
using EMS.Core.Entities;
using EMS.Core.Interfaces.Repositories;
using EMS.Core.Interfaces.Services;

namespace EMS.Core.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _repository;

    public AttendanceService(IAttendanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AttendanceDto>> GetAllAsync()
    {
        var records = await _repository.GetAllAsync();
        return records.Select(MapToDto);
    }

    public async Task<AttendanceDto?> GetByIdAsync(int id)
    {
        var record = await _repository.GetByIdAsync(id);
        return record == null ? null : MapToDto(record);
    }

    public async Task<AttendanceDto> CreateAsync(CreateAttendanceDto dto)
    {
        var existing = await _repository.FindAsync(a => 
            a.EmployeeId == dto.EmployeeId && a.Date.Date == dto.Date.Date);
        
        if (existing.FirstOrDefault() != null)
            throw new InvalidOperationException("Attendance record already exists for this date");

        var record = new Attendance
        {
            Date = dto.Date,
            ClockInTime = dto.ClockInTime,
            ClockOutTime = dto.ClockOutTime,
            Remarks = dto.Remarks,
            IsLate = dto.IsLate,
            OvertimeHours = dto.OvertimeHours,
            EmployeeId = dto.EmployeeId,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(record);
        return MapToDto(created);
    }

    public async Task<AttendanceDto> UpdateAsync(UpdateAttendanceDto dto)
    {
        var record = await _repository.GetByIdAsync(dto.Id);
        if (record == null)
            throw new InvalidOperationException($"Attendance record with ID {dto.Id} not found");

        record.Date = dto.Date;
        record.ClockInTime = dto.ClockInTime;
        record.ClockOutTime = dto.ClockOutTime;
        record.Remarks = dto.Remarks;
        record.IsLate = dto.IsLate;
        record.OvertimeHours = dto.OvertimeHours;
        record.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(record);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var record = await _repository.GetByIdAsync(id);
        if (record == null) return false;

        await _repository.DeleteAsync(record);
        return true;
    }

    public async Task<IEnumerable<AttendanceDto>> GetByEmployeeAsync(int employeeId)
    {
        var records = await _repository.FindAsync(a => a.EmployeeId == employeeId);
        return records.Select(MapToDto);
    }

    public async Task<IEnumerable<AttendanceDto>> GetByDateAsync(DateTime date)
    {
        var records = await _repository.FindAsync(a => a.Date.Date == date.Date);
        return records.Select(MapToDto);
    }

    public async Task<AttendanceDto> ClockInAsync(ClockInDto dto)
    {
        var today = DateTime.UtcNow.Date;
        var existing = await _repository.FindAsync(a => 
            a.EmployeeId == dto.EmployeeId && a.Date.Date == today);
        
        if (existing.FirstOrDefault() != null)
            throw new InvalidOperationException("Already clocked in today");

        var record = new Attendance
        {
            Date = today,
            ClockInTime = dto.ClockInTime,
            Remarks = dto.Remarks,
            IsLate = dto.ClockInTime.TimeOfDay > new TimeSpan(9, 0, 0),
            EmployeeId = dto.EmployeeId,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(record);
        return MapToDto(created);
    }

    public async Task<AttendanceDto> ClockOutAsync(ClockOutDto dto)
    {
        var today = DateTime.UtcNow.Date;
        var records = await _repository.FindAsync(a => 
            a.EmployeeId == dto.EmployeeId && a.Date.Date == today);
        var record = records.FirstOrDefault();
        
        if (record == null)
            throw new InvalidOperationException("No clock-in record found for today");

        if (record.ClockOutTime.HasValue)
            throw new InvalidOperationException("Already clocked out today");

        record.ClockOutTime = dto.ClockOutTime;
        record.Remarks = dto.Remarks;
        record.OvertimeHours = dto.OvertimeHours;
        record.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(record);
        return MapToDto(updated);
    }

    public async Task<AttendanceDto?> GetTodayAttendanceAsync(int employeeId)
    {
        var today = DateTime.UtcNow.Date;
        var records = await _repository.FindAsync(a => 
            a.EmployeeId == employeeId && a.Date.Date == today);
        
        return records.FirstOrDefault() == null ? null : MapToDto(records.FirstOrDefault()!);
    }

    private static AttendanceDto MapToDto(Attendance record)
    {
        return new AttendanceDto
        {
            Id = record.Id,
            Date = record.Date,
            ClockInTime = record.ClockInTime,
            ClockOutTime = record.ClockOutTime,
            Remarks = record.Remarks,
            IsLate = record.IsLate,
            OvertimeHours = record.OvertimeHours,
            WorkDuration = record.WorkDuration,
            IsPresent = record.IsPresent,
            EmployeeId = record.EmployeeId,
            EmployeeName = record.Employee?.FullName,
            CreatedAt = record.CreatedAt
        };
    }
}