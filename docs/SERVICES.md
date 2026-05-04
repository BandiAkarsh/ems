# Services Documentation

This document describes the business logic services in the EMS system.

---

## Table of Contents

1. [EmployeeService](#employeeservice)
2. [DepartmentService](#departmentservice)
3. [UserService](#userservice)
4. [LeaveRequestService](#leaverequestservice)
5. [AttendanceService](#attendanceservice)
6. [Validators](#validators)

---

## EmployeeService

Handles business logic for employee management.

### Interface: `IEmployeeService`

```csharp
public interface IEmployeeService
{
    Task<IEnumerable<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto);
    Task<EmployeeDto> UpdateAsync(UpdateEmployeeDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<EmployeeDto>> GetByDepartmentAsync(int departmentId);
    Task<IEnumerable<EmployeeDto>> GetManagersAsync();
}
```

### Methods

#### GetAllAsync()
- **Returns**: All active employees
- **Includes**: Department and Manager navigation properties
- **Soft Deleted**: Excluded from results

#### GetByIdAsync(int id)
- **Parameter**: Employee ID
- **Returns**: Employee DTO or null if not found

#### CreateAsync(CreateEmployeeDto dto)
- **Validation**: FluentValidation rules apply
- **Sets**: `IsActive = true`, `IsDeleted = false`, `CreatedAt = DateTime.UtcNow`
- **Returns**: Created EmployeeDto

#### UpdateAsync(UpdateEmployeeDto dto)
- **Validation**: FluentValidation rules apply
- **Updates**: All modifiable properties
- **Sets**: `UpdatedAt = DateTime.UtcNow`
- **Throws**: `InvalidOperationException` if employee not found

#### DeleteAsync(int id)
- **Behavior**: Soft delete (sets `IsDeleted = true`, `IsActive = false`)
- **Sets**: `UpdatedAt = DateTime.UtcNow`
- **Returns**: `true` if successful, `false` if not found

#### GetByDepartmentAsync(int departmentId)
- **Returns**: All employees in specified department

#### GetManagersAsync()
- **Returns**: Employees who have subordinates (managers)

---

## DepartmentService

Handles business logic for department management.

### Interface: `IDepartmentService`

```csharp
public interface IDepartmentService
{
    Task<IEnumerable<DepartmentDto>> GetAllAsync();
    Task<DepartmentDto?> GetByIdAsync(int id);
    Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto);
    Task<DepartmentDto> UpdateAsync(UpdateDepartmentDto dto);
    Task<bool> DeleteAsync(int id);
}
```

### Methods

#### GetAllAsync()
- **Returns**: All departments with employee count

#### GetByIdAsync(int id)
- **Parameter**: Department ID
- **Returns**: DepartmentDto or null if not found

#### CreateAsync(CreateDepartmentDto dto)
- **Validation**: FluentValidation rules apply
- **Sets**: `IsActive = true`, `CreatedAt = DateTime.UtcNow`
- **Returns**: Created DepartmentDto

#### UpdateAsync(UpdateDepartmentDto dto)
- **Validation**: FluentValidation rules apply
- **Updates**: Name, Description, IsActive
- **Sets**: `UpdatedAt = DateTime.UtcNow`
- **Throws**: `InvalidOperationException` if department not found

#### DeleteAsync(int id)
- **Behavior**: Soft delete (sets `IsActive = false`)
- **Sets**: `UpdatedAt = DateTime.UtcNow`
- **Returns**: `true` if successful, `false` if not found

---

## UserService

Handles business logic for user authentication and management.

### Interface: `IUserService`

```csharp
public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllAsync();
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto> CreateAsync(CreateUserDto dto);
    Task<UserDto> UpdateAsync(UpdateUserDto dto);
    Task<bool> DeleteAsync(int id);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
    Task<UserDto?> GetByUsernameAsync(string username);
}
```

### Methods

#### GetAllAsync()
- **Returns**: All users

#### GetByIdAsync(int id)
- **Parameter**: User ID
- **Returns**: UserDto or null if not found

#### CreateAsync(CreateUserDto dto)
- **Validation**: FluentValidation rules apply
- **Checks**: Username uniqueness
- **Password**: Hashed using BCrypt with salt
- **Sets**: `IsActive = true`, `CreatedAt = DateTime.UtcNow`
- **Throws**: `InvalidOperationException` if username exists

#### UpdateAsync(UpdateUserDto dto)
- **Validation**: FluentValidation rules apply
- **Updates**: Username, Email, Role, IsActive, EmployeeId
- **Note**: Does NOT update password
- **Sets**: `UpdatedAt = DateTime.UtcNow`
- **Throws**: `InvalidOperationException` if user not found

#### DeleteAsync(int id)
- **Behavior**: Soft delete (sets `IsActive = false`)
- **Sets**: `UpdatedAt = DateTime.UtcNow`
- **Returns**: `true` if successful, `false` if not found

#### LoginAsync(LoginDto dto)
- **Validation**: FluentValidation rules apply
- **Verifies**: Username exists and password matches
- **Checks**: User account is active
- **Returns**: AuthResponseDto with JWT token and user info
- **Throws**: `UnauthorizedAccessException` if invalid credentials or inactive account

#### ChangePasswordAsync(int userId, string oldPassword, string newPassword)
- **Verifies**: Old password matches
- **Hashes**: New password with BCrypt
- **Updates**: PasswordHash, `UpdatedAt`
- **Returns**: `true` if successful, `false` if old password doesn't match

#### GetByUsernameAsync(string username)
- **Parameter**: Username
- **Returns**: UserDto or null if not found

### JWT Token Generation

The `GenerateToken` method creates a JWT token with the following claims:

| Claim Type | Value |
|------------|-------|
| `ClaimTypes.NameIdentifier` | User ID |
| `ClaimTypes.Name` | Username |
| `ClaimTypes.Role` | User Role |
| `employeeId` | Linked Employee ID (if any) |

**Token Configuration**:
- **Issuer**: Configurable via `Jwt:Issuer` (default: "EMSApp")
- **Audience**: Configurable via `Jwt:Audience` (default: "EMSUsers")
- **Expiry**: Configurable via `Jwt:ExpiryInMinutes` (default: 60 minutes)
- **Algorithm**: HMAC-SHA256

### Password Hashing

Uses BCrypt with:
- **Salt**: Auto-generated per password
- **Work Factor**: 12 (cost factor)

---

## LeaveRequestService

Handles business logic for leave request management.

### Interface: `ILeaveRequestService`

```csharp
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
```

### Methods

#### GetAllAsync()
- **Returns**: All leave requests

#### GetByIdAsync(int id)
- **Parameter**: Leave request ID
- **Returns**: LeaveRequestDto or null if not found

#### CreateAsync(CreateLeaveRequestDto dto)
- **Validation**:
  - End date must be >= Start date
  - Start date cannot be in the past
- **Sets**: `Status = Pending`, `CreatedAt = DateTime.UtcNow`
- **Throws**: `InvalidOperationException` if validation fails

#### UpdateAsync(UpdateLeaveRequestDto dto)
- **Validation**: Only pending requests can be modified
- **Updates**: LeaveType, StartDate, EndDate, Reason
- **Sets**: `UpdatedAt = DateTime.UtcNow`
- **Throws**: `InvalidOperationException` if request not found or not pending

#### DeleteAsync(int id)
- **Validation**: Only pending requests can be deleted
- **Behavior**: Hard delete
- **Throws**: `InvalidOperationException` if request not pending

#### GetByEmployeeAsync(int employeeId)
- **Returns**: All leave requests for specified employee

#### ApproveAsync(ApproveLeaveRequestDto dto)
- **Validation**:
  - Only pending requests can be approved/rejected
  - Rejection requires rejection reason
- **Updates**: Status, ApprovedById, RejectionReason (if rejected), ProcessedAt
- **Sets**: `UpdatedAt = DateTime.UtcNow`
- **Throws**: `InvalidOperationException` if request not found or not pending

#### GetPendingAsync()
- **Returns**: All pending leave requests

---

## AttendanceService

Handles business logic for attendance tracking.

### Interface: `IAttendanceService`

```csharp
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
```

### Methods

#### GetAllAsync()
- **Returns**: All attendance records

#### GetByIdAsync(int id)
- **Parameter**: Attendance ID
- **Returns**: AttendanceDto or null if not found

#### CreateAsync(CreateAttendanceDto dto)
- **Validation**: Prevents duplicate records for same employee/date
- **Sets**: `CreatedAt = DateTime.UtcNow`
- **Throws**: `InvalidOperationException` if record exists for date

#### UpdateAsync(UpdateAttendanceDto dto)
- **Validation**: Record must exist
- **Updates**: Date, ClockInTime, ClockOutTime, Remarks, IsLate, OvertimeHours
- **Sets**: `UpdatedAt = DateTime.UtcNow`
- **Throws**: `InvalidOperationException` if record not found

#### DeleteAsync(int id)
- **Behavior**: Hard delete
- **Returns**: `true` if successful, `false` if not found

#### GetByEmployeeAsync(int employeeId)
- **Returns**: All attendance records for specified employee

#### GetByDateAsync(DateTime date)
- **Returns**: All attendance records for specified date

#### ClockInAsync(ClockInDto dto)
- **Validation**:
  - Prevents multiple clock-ins on same day
  - Auto-detects late arrival (after 9:00 AM)
- **Sets**: Date to today, IsLate based on time
- **Throws**: `InvalidOperationException` if already clocked in today

#### ClockOutAsync(ClockOutDto dto)
- **Validation**:
  - Must have clocked in first
  - Prevents double clock-out
- **Updates**: ClockOutTime, Remarks, OvertimeHours
- **Sets**: `UpdatedAt = DateTime.UtcNow`
- **Throws**: `InvalidOperationException` if no clock-in or already clocked out

#### GetTodayAttendanceAsync(int employeeId)
- **Returns**: Today's attendance record for employee or null

---

## Validators

FluentValidation validators ensure data integrity before processing.

### Employee Validators

#### CreateEmployeeValidator
- `FirstName`: Required, max 100 chars
- `LastName`: Required, max 100 chars
- `Email`: Required, valid email, max 150 chars
- `Phone`: Optional, valid phone format
- `Designation`: Optional, max 100 chars
- `Salary`: Optional, must be > 0
- `JoinDate`: Optional, cannot be in future

#### UpdateEmployeeValidator
- All CreateEmployee rules plus:
- `Id`: Required, must be > 0

### Department Validators

#### CreateDepartmentValidator
- `Name`: Required, max 100 chars
- `Description`: Optional, max 500 chars

#### UpdateDepartmentValidator
- All CreateDepartment rules plus:
- `Id`: Required, must be > 0

### User Validators

#### CreateUserValidator
- `Username`: Required, 3-100 chars
- `Password`: Required, min 8 chars, must contain:
  - At least one uppercase letter
  - At least one lowercase letter
  - At least one number
  - At least one special character
- `Email`: Required, valid email
- `Role`: Optional, must be valid enum
- `EmployeeId`: Optional, must be > 0 if provided

#### LoginValidator
- `Username`: Required
- `Password`: Required

#### UpdateUserValidator
- `Id`: Required, must be > 0
- `Username`: Required, 3-100 chars
- `Email`: Required, valid email
- `Role`: Required, valid enum

### Leave Request Validators

#### CreateLeaveRequestValidator
- `EmployeeId`: Required, must be > 0
- `LeaveType`: Required, must be valid (not Default)
- `StartDate`: Required, cannot be in past
- `EndDate`: Required, must be >= StartDate
- `Reason`: Optional, max 500 chars

#### ApproveLeaveRequestValidator
- `Id`: Required, must be > 0
- `Status`: Required, must be Approved or Rejected (not Pending)
- `RejectionReason`: Required if status is Rejected
- `ApprovedById`: Required, must be > 0

### Attendance Validators

#### CreateAttendanceValidator
- `EmployeeId`: Required, must be > 0
- `Date`: Required, cannot be in future
- `ClockInTime`: Optional, cannot be in future
- `ClockOutTime`: Optional, cannot be in future
- `Remarks`: Optional, max 500 chars
- `OvertimeHours`: Optional, must be >= 0

#### UpdateAttendanceValidator
- `Id`: Required, must be > 0
- `Date`: Required
- `OvertimeHours`: Optional, must be >= 0

#### ClockInValidator
- `EmployeeId`: Required, must be > 0
- `ClockInTime`: Required, cannot be in future

#### ClockOutValidator
- `EmployeeId`: Required, must be > 0
- `ClockOutTime`: Required, cannot be in future
- `OvertimeHours`: Optional, must be >= 0

---

## Error Handling

Services throw `InvalidOperationException` for business logic errors:
- Entity not found
- Duplicate records
- Invalid state transitions (e.g., modifying non-pending leave request)

Services throw `UnauthorizedAccessException` for authentication failures:
- Invalid credentials
- Inactive account

All exceptions are handled at the API level and returned as structured error responses.