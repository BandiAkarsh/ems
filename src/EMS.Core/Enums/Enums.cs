namespace EMS.Core.Enums;

public enum UserRole
{
    Employee = 1,
    Manager = 2,
    Admin = 3
}

public enum LeaveStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}

public enum LeaveType
{
    Default = 0,
    Annual = 1,
    Sick = 2,
    Personal = 3,
    Maternity = 4,
    Paternity = 5
}