using EMS.Core.DTOs;
using EMS.Core.Entities;
using EMS.Core.Interfaces.Repositories;
using EMS.Core.Interfaces.Services;

namespace EMS.Core.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repository;

    public DepartmentService(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
    {
        var departments = await _repository.GetAllAsync();
        return departments.Select(MapToDto);
    }

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        var department = await _repository.GetByIdAsync(id);
        return department == null ? null : MapToDto(department);
    }

    public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
    {
        var department = new Department
        {
            Name = dto.Name,
            Description = dto.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(department);
        return MapToDto(created);
    }

    public async Task<DepartmentDto> UpdateAsync(UpdateDepartmentDto dto)
    {
        var department = await _repository.GetByIdAsync(dto.Id);
        if (department == null)
            throw new InvalidOperationException($"Department with ID {dto.Id} not found");

        department.Name = dto.Name;
        department.Description = dto.Description;
        department.IsActive = dto.IsActive;
        department.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(department);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var department = await _repository.GetByIdAsync(id);
        if (department == null) return false;

        department.IsActive = false;
        department.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(department);
        return true;
    }

    private static DepartmentDto MapToDto(Department department)
    {
        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            IsActive = department.IsActive,
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt,
            EmployeeCount = department.Employees?.Count ?? 0
        };
    }
}