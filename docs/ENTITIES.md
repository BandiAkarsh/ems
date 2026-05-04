# Entity Models Documentation

This document describes the domain entities in the EMS system.

---

## Table of Contents

1. [Employee](#employee)
2. [Department](#department)
3. [User](#user)
4. [LeaveRequest](#leaverequest)
5. [Attendance](#attendance)
6. [Enumerations](#enumerations)

---

## Employee

Represents an employee in the organization.

### Properties

| Property | Type | Required | Constraints | Description |
|----------|------|----------|-------------|-------------|
| `Id` | `int` | Yes | Auto-generated | Unique identifier |
| `FirstName` | `string` | Yes | Max 100 chars | Employee's first name |
| `LastName` | `string` | Yes | Max 100 chars | Employee's last name |
| `Email` | `string` | Yes | Valid email, Max 150 chars | Unique email address |
| `Phone` | `string?` | No | Max 20 chars | Contact phone number |
| `Designation` | `string?` | No | Max 100 chars | Job title/position |
| `Salary` | `decimal?` | No | Must be > 0 | Annual salary |
| `JoinDate` | `DateTime?` | No | - | Date employee joined |
| `IsActive` | `bool` | Yes | Default: `true` | Employment status |
| `IsDeleted` | `bool` | Yes | Default: `false` | Soft delete flag |
| `CreatedAt` | `DateTime` | Yes | Auto-set | Record creation timestamp |
| `UpdatedAt` | `DateTime?` | No | - | Last modification timestamp |
| `DepartmentId` | `int?` | No | Foreign key | Associated department |
| `ManagerId` | `int?` | No | Foreign key | Reporting manager |

### Navigation Properties

| Property | Type | Description |
|----------|------|-------------|
| `Department` | `Department?` | Associated department |
| `Manager` | `Employee?` | Reporting manager |
| `Subordinates` | `ICollection<Employee>` | Employees reporting to this employee |
| `LeaveRequests` | `ICollection<LeaveRequest>` | Leave requests submitted |
| `Attendances` | `ICollection<Attendance>` | Attendance records |

### Computed Properties

| Property | Type | Description |
|----------|------|-------------|
| `FullName` | `string` | Returns "FirstName LastName" |

### Relationships

- **Department**: Many-to-One (Many employees belong to one department)
- **Manager**: Self-referencing Many-to-One (Employee has one manager)
- **Subordinates**: Self-referencing One-to-Many (Manager has many subordinates)
- **LeaveRequests**: One-to-Many (Employee has many leave requests)
- **Attendances**: One-to-Many (Employee has many attendance records)

### Database Constraints

- Email must be unique
- ManagerId uses `DeleteBehavior.Restrict` (cannot delete manager if subordinates exist)
- DepartmentId uses `DeleteBehavior.SetNull` (employee department can be nullified on department deletion)

---

## Department

Represents a department in the organization.

### Properties

| Property | Type | Required | Constraints | Description |
|----------|------|----------|-------------|-------------|
| `Id` | `int` | Yes | Auto-generated | Unique identifier |
| `Name` | `string` | Yes | Max 100 chars, Unique | Department name |
| `Description` | `string?` | No | Max 500 chars | Department description |
| `IsActive` | `bool` | Yes | Default: `true` | Active status |
| `CreatedAt` | `DateTime` | Yes | Auto-set | Record creation timestamp |
| `UpdatedAt` | `DateTime?` | No | - | Last modification timestamp |

### Navigation Properties

| Property | Type | Description |
|----------|------|-------------|
| `Employees` | `ICollection<Employee>` | Employees in this department |

### Relationships

- **Employees**: One-to-Many (Department has many employees)

### Database Constraints

- Name must be unique

### Default Seed Data

| Name | Description |
|------|-------------|
| IT | Information Technology |
| HR | Human Resources |
| Finance | Finance and Accounting |
| Marketing | Marketing and Sales |
| Operations | Operations |

---

## User

Represents a user account for authentication.

### Properties

| Property | Type | Required | Constraints | Description |
|----------|------|----------|-------------|-------------|
| `Id` | `int` | Yes | Auto-generated | Unique identifier |
| `Username` | `string` | Yes | Max 100 chars, Unique | Login username |
| `PasswordHash` | `string` | Yes | Max 255 chars | BCrypt hashed password |
| `Email` | `string` | Yes | Valid email, Max 150 chars, Unique | User email |
| `Role` | `UserRole` | Yes | Enum | User role (Admin/Manager/Employee) |
| `IsActive` | `bool` | Yes | Default: `true` | Account status |
| `CreatedAt` | `DateTime` | Yes | Auto-set | Record creation timestamp |
| `UpdatedAt` | `DateTime?` | No | - | Last modification timestamp |
| `EmployeeId` | `int?` | No | Foreign key | Associated employee |

### Navigation Properties

| Property | Type | Description |
|----------|------|-------------|
| `Employee` | `Employee?` | Associated employee record |

### Relationships

- **Employee**: Optional One-to-One (User can be linked to an employee)

### Database Constraints

- Username must be unique
- Email must be unique

### Default Seed User

| Username | Password | Role | Email |
|----------|----------|------|-------|
| admin | Admin@123 | Admin | admin@ems.com |

> **Important**: Change the default admin password in production!

---

## LeaveRequest

Represents an employee's leave request.

### Properties

| Property | Type | Required | Constraints | Description |
|----------|------|----------|-------------|-------------|
| `Id` | `int` | Yes | Auto-generated | Unique identifier |
| `LeaveType` | `LeaveType` | Yes | Enum | Type of leave |
| `StartDate` | `DateTime` | Yes | Cannot be in past | Leave start date |
| `EndDate` | `DateTime` | Yes | Must be >= StartDate | Leave end date |
| `Reason` | `string?` | No | Max 500 chars | Leave reason |
| `Status` | `LeaveStatus` | Yes | Default: Pending | Request status |
| `RejectionReason` | `string?` | No | Max 500 chars | Reason if rejected |
| `ProcessedAt` | `DateTime?` | No | - | When request was processed |
| `CreatedAt` | `DateTime` | Yes | Auto-set | Record creation timestamp |
| `UpdatedAt` | `DateTime?` | No | - | Last modification timestamp |
| `EmployeeId` | `int` | Yes | Foreign key | Requesting employee |
| `ApprovedById` | `int?` | No | Foreign key | Manager who approved/rejected |

### Navigation Properties

| Property | Type | Description |
|----------|------|-------------|
| `Employee` | `Employee?` | Employee who submitted request |
| `ApprovedBy` | `Employee?` | Manager who processed the request |

### Computed Properties

| Property | Type | Description |
|----------|------|-------------|
| `TotalDays` | `int` | Number of leave days (EndDate - StartDate + 1) |

### Relationships

- **Employee**: Many-to-One (Many leave requests per employee)
- **ApprovedBy**: Many-to-One (Many requests approved by one manager)

### Database Constraints

- EmployeeId uses `DeleteBehavior.Cascade` (deleting employee deletes leave requests)
- ApprovedById uses `DeleteBehavior.Restrict` (cannot delete approver if requests exist)

---

## Attendance

Represents an employee's daily attendance record.

### Properties

| Property | Type | Required | Constraints | Description |
|----------|------|----------|-------------|-------------|
| `Id` | `int` | Yes | Auto-generated | Unique identifier |
| `Date` | `DateTime` | Yes | Cannot be future | Attendance date |
| `ClockInTime` | `DateTime?` | No | - | Time employee clocked in |
| `ClockOutTime` | `DateTime?` | No | - | Time employee clocked out |
| `Remarks` | `string?` | No | Max 500 chars | Additional notes |
| `IsLate` | `bool` | Yes | Default: `false` | Arrived after 9:00 AM |
| `OvertimeHours` | `decimal?` | No | Must be >= 0 | Overtime hours worked |
| `CreatedAt` | `DateTime` | Yes | Auto-set | Record creation timestamp |
| `UpdatedAt` | `DateTime?` | No | - | Last modification timestamp |
| `EmployeeId` | `int` | Yes | Foreign key | Employee |

### Navigation Properties

| Property | Type | Description |
|----------|------|-------------|
| `Employee` | `Employee?` | Employee who attended |

### Computed Properties

| Property | Type | Description |
|----------|------|-------------|
| `WorkDuration` | `TimeSpan?` | ClockOutTime - ClockInTime |
| `IsPresent` | `bool` | True if ClockInTime has value |

### Relationships

- **Employee**: Many-to-One (Many attendance records per employee)

### Database Constraints

- Unique constraint on (EmployeeId, Date) - one record per employee per day
- EmployeeId uses `DeleteBehavior.Cascade` (deleting employee deletes attendance records)

---

## Enumerations

### UserRole

| Value | Name | Description |
|-------|------|-------------|
| 1 | Employee | Basic employee access |
| 2 | Manager | Manager with team oversight |
| 3 | Admin | Full system access |

### LeaveStatus

| Value | Name | Description |
|-------|------|-------------|
| 1 | Pending | Awaiting approval |
| 2 | Approved | Leave approved |
| 3 | Rejected | Leave rejected |

### LeaveType

| Value | Name | Description |
|-------|------|-------------|
| 0 | Default | Placeholder (not valid) |
| 1 | Annual | Annual vacation leave |
| 2 | Sick | Sick leave |
| 3 | Personal | Personal leave |
| 4 | Maternity | Maternity leave |
| 5 | Paternity | Paternity leave |

---

## Entity Relationships Diagram

```
┌─────────────┐       ┌─────────────┐
│  Department │       │   Employee  │
└──────┬──────┘       └──────┬──────┘
       │                    │
       │ 1:N                │ 1:N
       ▼                    ▼
┌─────────────┐       ┌─────────────┐
│   Employee  │       │    User     │
│  (DeptId)  │       │ (EmployeeId)│
└──────┬──────┘       └─────────────┘
       │
       │ 1:N (ManagerId)
       ▼
┌─────────────┐       ┌──────────────┐
│   Employee  │       │  LeaveRequest│
│ (Subordinates)      └──────┬───────┘
       │                    │
       │ 1:N                │ N:1
       ▼                    ▼
┌─────────────┐       ┌──────────────┐
│  Attendance │       │   Employee   │
└─────────────┘       │ (ApprovedBy) │
                     └──────────────┘
```

---

## Notes

- All entities use soft delete where appropriate (Employees, Departments)
- All entities have `CreatedAt` timestamp set to `DateTime.UtcNow` on creation
- All entities have optional `UpdatedAt` timestamp updated on modification
- Navigation properties are virtual for lazy loading support