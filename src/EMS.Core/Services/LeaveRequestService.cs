using EMS.Core.DTOs;
using EMS.Core.Entities;
using EMS.Core.Enums;
using EMS.Core.Interfaces.Repositories;
using EMS.Core.Interfaces.Services;

namespace EMS.Core.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly ILeaveRequestRepository _repository;

    public LeaveRequestService(ILeaveRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<LeaveRequestDto>> GetAllAsync()
    {
        var requests = await _repository.GetAllAsync();
        return requests.Select(MapToDto);
    }

    public async Task<LeaveRequestDto?> GetByIdAsync(int id)
    {
        var request = await _repository.GetByIdAsync(id);
        return request == null ? null : MapToDto(request);
    }

    public async Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto dto)
    {
        if (dto.EndDate < dto.StartDate)
            throw new InvalidOperationException("End date must be after start date");

        if (dto.StartDate < DateTime.UtcNow.Date)
            throw new InvalidOperationException("Start date cannot be in the past");

        var request = new LeaveRequest
        {
            LeaveType = dto.LeaveType,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Reason = dto.Reason,
            EmployeeId = dto.EmployeeId,
            Status = LeaveStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(request);
        return MapToDto(created);
    }

    public async Task<LeaveRequestDto> UpdateAsync(UpdateLeaveRequestDto dto)
    {
        var request = await _repository.GetByIdAsync(dto.Id);
        if (request == null)
            throw new InvalidOperationException($"Leave request with ID {dto.Id} not found");

        if (request.Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending leave requests can be modified");

        request.LeaveType = dto.LeaveType;
        request.StartDate = dto.StartDate;
        request.EndDate = dto.EndDate;
        request.Reason = dto.Reason;
        request.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(request);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var request = await _repository.GetByIdAsync(id);
        if (request == null) return false;

        if (request.Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending leave requests can be deleted");

        await _repository.DeleteAsync(request);
        return true;
    }

    public async Task<IEnumerable<LeaveRequestDto>> GetByEmployeeAsync(int employeeId)
    {
        var requests = await _repository.FindAsync(r => r.EmployeeId == employeeId);
        return requests.Select(MapToDto);
    }

    public async Task<LeaveRequestDto> ApproveAsync(ApproveLeaveRequestDto dto)
    {
        var request = await _repository.GetByIdAsync(dto.Id);
        if (request == null)
            throw new InvalidOperationException($"Leave request with ID {dto.Id} not found");

        if (request.Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending leave requests can be approved/rejected");

        request.Status = dto.Status;
        request.ApprovedById = dto.ApprovedById;
        request.RejectionReason = dto.Status == LeaveStatus.Rejected ? dto.RejectionReason : null;
        request.ProcessedAt = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(request);
        return MapToDto(updated);
    }

    public async Task<IEnumerable<LeaveRequestDto>> GetPendingAsync()
    {
        var requests = await _repository.FindAsync(r => r.Status == LeaveStatus.Pending);
        return requests.Select(MapToDto);
    }

    private static LeaveRequestDto MapToDto(LeaveRequest request)
    {
        return new LeaveRequestDto
        {
            Id = request.Id,
            LeaveType = request.LeaveType,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Reason = request.Reason,
            Status = request.Status,
            RejectionReason = request.RejectionReason,
            ProcessedAt = request.ProcessedAt,
            EmployeeId = request.EmployeeId,
            EmployeeName = request.Employee?.FullName,
            ApprovedById = request.ApprovedById,
            ApprovedByName = request.ApprovedBy?.FullName,
            TotalDays = request.TotalDays,
            CreatedAt = request.CreatedAt
        };
    }
}