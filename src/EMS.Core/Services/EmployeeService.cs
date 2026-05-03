using EMS.Core.DTOs;
using EMS.Core.Entities;
using EMS.Core.Interfaces.Repositories;
using EMS.Core.Interfaces.Services;

namespace EMS.Core.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository)
    {
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();
        return employees.Select(MapToDto);
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        return employee == null ? null : MapToDto(employee);
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Designation = dto.Designation,
            Salary = dto.Salary,
            JoinDate = dto.JoinDate,
            DepartmentId = dto.DepartmentId,
            ManagerId = dto.ManagerId,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _employeeRepository.CreateAsync(employee);
        return MapToDto(created);
    }

    public async Task<EmployeeDto> UpdateAsync(UpdateEmployeeDto dto)
    {
        var employee = await _employeeRepository.GetByIdAsync(dto.Id);
        if (employee == null)
            throw new InvalidOperationException($"Employee with ID {dto.Id} not found");

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.Phone = dto.Phone;
        employee.Designation = dto.Designation;
        employee.Salary = dto.Salary;
        employee.JoinDate = dto.JoinDate;
        employee.IsActive = dto.IsActive;
        employee.DepartmentId = dto.DepartmentId;
        employee.ManagerId = dto.ManagerId;
        employee.UpdatedAt = DateTime.UtcNow;

        var updated = await _employeeRepository.UpdateAsync(employee);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null) return false;

        employee.IsDeleted = true;
        employee.IsActive = false;
        employee.UpdatedAt = DateTime.UtcNow;
        await _employeeRepository.UpdateAsync(employee);
        return true;
    }

    public async Task<IEnumerable<EmployeeDto>> GetByDepartmentAsync(int departmentId)
    {
        var employees = await _employeeRepository.FindAsync(e => e.DepartmentId == departmentId);
        return employees.Select(MapToDto);
    }

    public async Task<IEnumerable<EmployeeDto>> GetManagersAsync()
    {
        var employees = await _employeeRepository.FindAsync(e => e.Subordinates.Any());
        return employees.Select(MapToDto);
    }

    private static EmployeeDto MapToDto(Employee employee)
    {
        return new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            Designation = employee.Designation,
            Salary = employee.Salary,
            JoinDate = employee.JoinDate,
            IsActive = employee.IsActive,
            DepartmentId = employee.DepartmentId,
            DepartmentName = employee.Department?.Name,
            ManagerId = employee.ManagerId,
            ManagerName = employee.Manager?.FullName,
            CreatedAt = employee.CreatedAt,
            UpdatedAt = employee.UpdatedAt
        };
    }
}