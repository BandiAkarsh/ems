# API Documentation

## Base URL

```
http://localhost:5000/api
```

## Authentication

All endpoints (except `/auth/register` and `/auth/login`) require JWT authentication.

### Including the Token

Include the JWT token in the `Authorization` header:

```
Authorization: Bearer <your_jwt_token>
```

## Response Format

All responses follow a consistent format:

### Success Response
```json
{
  "success": true,
  "message": "Success",
  "data": { ... },
  "timestamp": "2026-05-04T12:00:00Z"
}
```

### Error Response
```json
{
  "success": false,
  "message": "Error message",
  "errors": ["Error details"],
  "timestamp": "2026-05-04T12:00:00Z"
}
```

---

## Authentication Endpoints

### 1. Register User

Register a new user in the system.

| Property | Value |
|----------|-------|
| **Endpoint** | `POST /auth/register` |
| **Auth Required** | No |
| **Content-Type** | `application/json` |

### Request Body

```json
{
  "username": "string (required, 3-100 chars)",
  "password": "string (required, min 8 chars, must contain uppercase, lowercase, number, special char)",
  "email": "string (required, valid email)",
  "role": "Employee | Manager | Admin",
  "employeeId": "int (optional)"
}
```

### Example Request

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "johndoe",
    "password": "SecurePass123!",
    "email": "john@ems.com",
    "role": "Employee"
  }'
```

### Response (201 Created)

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "id": 1,
    "username": "johndoe",
    "email": "john@ems.com",
    "role": 1,
    "isActive": true,
    "employeeId": null,
    "employeeName": null,
    "createdAt": "2026-05-04T12:00:00Z"
  },
  "timestamp": "2026-05-04T12:00:00Z"
}
```

---

### 2. Login

Authenticate and receive a JWT token.

| Property | Value |
|----------|-------|
| **Endpoint** | `POST /auth/login` |
| **Auth Required** | No |
| **Content-Type** | `application/json` |

### Request Body

```json
{
  "username": "string (required)",
  "password": "string (required)"
}
```

### Example Request

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "admin",
    "password": "Admin@123"
  }'
```

### Response (200 OK)

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": 1,
      "username": "admin",
      "email": "admin@ems.com",
      "role": 3,
      "isActive": true,
      "employeeId": 1,
      "employeeName": "Akarsh Bandi",
      "createdAt": "2026-05-04T12:00:00Z"
    }
  },
  "timestamp": "2026-05-04T12:00:00Z"
}
```

---

## Employee Endpoints

### 3. Get All Employees

Retrieve all employees.

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /employees` |
| **Auth Required** | Yes |
| **Roles** | Admin, Manager |

### Example Request

```bash
curl -X GET http://localhost:5000/api/employees \
  -H "Authorization: Bearer <token>"
```

### Response (200 OK)

```json
{
  "success": true,
  "message": "Success",
  "data": [
    {
      "id": 1,
      "firstName": "Akarsh",
      "lastName": "Bandi",
      "email": "akarsh@ems.com",
      "phone": "+1234567890",
      "designation": "Software Engineer",
      "salary": 75000.00,
      "joinDate": "2026-05-04T00:00:00Z",
      "isActive": true,
      "departmentId": 1,
      "departmentName": "IT",
      "managerId": null,
      "managerName": null,
      "createdAt": "2026-05-04T12:00:00Z",
      "updatedAt": null
    }
  ],
  "timestamp": "2026-05-04T12:00:00Z"
}
```

---

### 4. Get Employee by ID

Retrieve a specific employee by ID.

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /employees/{id}` |
| **Auth Required** | Yes |
| **Roles** | Admin, Manager |

### Example Request

```bash
curl -X GET http://localhost:5000/api/employees/1 \
  -H "Authorization: Bearer <token>"
```

### Response (200 OK)

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "id": 1,
    "firstName": "Akarsh",
    "lastName": "Bandi",
    "email": "akarsh@ems.com",
    "phone": "+1234567890",
    "designation": "Software Engineer",
    "salary": 75000.00,
    "joinDate": "2026-05-04T00:00:00Z",
    "isActive": true,
    "departmentId": 1,
    "departmentName": "IT",
    "managerId": null,
    "managerName": null,
    "createdAt": "2026-05-04T12:00:00Z",
    "updatedAt": null
  },
  "timestamp": "2026-05-04T12:00:00Z"
}
```

---

### 5. Create Employee

Create a new employee.

| Property | Value |
|----------|-------|
| **Endpoint** | `POST /employees` |
| **Auth Required** | Yes |
| **Roles** | Admin |

### Request Body

```json
{
  "firstName": "string (required, max 100)",
  "lastName": "string (required, max 100)",
  "email": "string (required, valid email, max 150)",
  "phone": "string (optional, max 20)",
  "designation": "string (optional, max 100)",
  "salary": "decimal (optional, must be > 0)",
  "joinDate": "datetime (optional, cannot be future)",
  "departmentId": "int (optional)",
  "managerId": "int (optional)"
}
```

### Example Request

```bash
curl -X POST http://localhost:5000/api/employees \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Doe",
    "email": "jane@ems.com",
    "designation": "Developer",
    "departmentId": 1
  }'
```

### Response (201 Created)

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "id": 2,
    "firstName": "Jane",
    "lastName": "Doe",
    "email": "jane@ems.com",
    "phone": null,
    "designation": "Developer",
    "salary": null,
    "joinDate": null,
    "isActive": true,
    "departmentId": 1,
    "departmentName": "IT",
    "managerId": null,
    "managerName": null,
    "createdAt": "2026-05-04T12:00:00Z",
    "updatedAt": null
  },
  "timestamp": "2026-05-04T12:00:00Z"
}
```

---

### 6. Update Employee

Update an existing employee.

| Property | Value |
|----------|-------|
| **Endpoint** | `PUT /employees/{id}` |
| **Auth Required** | Yes |
| **Roles** | Admin |

### Request Body

```json
{
  "firstName": "string (required)",
  "lastName": "string (required)",
  "email": "string (required)",
  "phone": "string (optional)",
  "designation": "string (optional)",
  "salary": "decimal (optional)",
  "joinDate": "datetime (optional)",
  "isActive": "bool",
  "departmentId": "int (optional)",
  "managerId": "int (optional)"
}
```

### Example Request

```bash
curl -X PUT http://localhost:5000/api/employees/2 \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Smith",
    "email": "jane.smith@ems.com",
    "isActive": true,
    "departmentId": 1
  }'
```

### Response (200 OK)

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "id": 2,
    "firstName": "Jane",
    "lastName": "Smith",
    "email": "jane.smith@ems.com",
    ...
  },
  "timestamp": "2026-05-04T12:00:00Z"
}
```

---

### 7. Delete Employee

Soft delete an employee (marks as inactive and deleted).

| Property | Value |
|----------|-------|
| **Endpoint** | `DELETE /employees/{id}` |
| **Auth Required** | Yes |
| **Roles** | Admin |

### Example Request

```bash
curl -X DELETE http://localhost:5000/api/employees/2 \
  -H "Authorization: Bearer <token>"
```

### Response (204 No Content)

---

### 8. Get Employees by Department

Retrieve employees belonging to a specific department.

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /employees/department/{departmentId}` |
| **Auth Required** | Yes |
| **Roles** | Admin, Manager |

### Example Request

```bash
curl -X GET http://localhost:5000/api/employees/department/1 \
  -H "Authorization: Bearer <token>"
```

---

### 9. Get Managers

Retrieve all employees who have subordinates.

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /employees/managers` |
| **Auth Required** | Yes |
| **Roles** | Admin, Manager |

---

## Department Endpoints

### 10. Get All Departments

Retrieve all departments.

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /departments` |
| **Auth Required** | Yes |
| **Roles** | Admin, Manager, Employee |

### Example Response

```json
{
  "success": true,
  "message": "Success",
  "data": [
    {
      "id": 1,
      "name": "IT",
      "description": "Information Technology",
      "isActive": true,
      "createdAt": "2026-05-04T12:00:00Z",
      "updatedAt": null,
      "employeeCount": 5
    }
  ],
  "timestamp": "2026-05-04T12:00:00Z"
}
```

---

### 11. Get Department by ID

Retrieve a specific department.

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /departments/{id}` |
| **Auth Required** | Yes |

---

### 12. Create Department

Create a new department.

| Property | Value |
|----------|-------|
| **Endpoint** | `POST /departments` |
| **Auth Required** | Yes |
| **Roles** | Admin |

### Request Body

```json
{
  "name": "string (required, max 100)",
  "description": "string (optional, max 500)"
}
```

---

### 13. Update Department

Update an existing department.

| Property | Value |
|----------|-------|
| **Endpoint** | `PUT /departments/{id}` |
| **Auth Required** | Yes |
| **Roles** | Admin |

### Request Body

```json
{
  "name": "string (required)",
  "description": "string (optional)",
  "isActive": "bool"
}
```

---

### 14. Delete Department

Soft delete a department (marks as inactive).

| Property | Value |
|----------|-------|
| **Endpoint** | `DELETE /departments/{id}` |
| **Auth Required** | Yes |
| **Roles** | Admin |

---

## Leave Request Endpoints

### 15. Get All Leave Requests

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /leaverequests` |
| **Auth Required** | Yes |

### 16. Get Leave Request by ID

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /leaverequests/{id}` |
| **Auth Required** | Yes |

### 17. Create Leave Request

| Property | Value |
|----------|-------|
| **Endpoint** | `POST /leaverequests` |
| **Auth Required** | Yes |

### Request Body

```json
{
  "leaveType": "Annual | Sick | Personal | Maternity | Paternity",
  "startDate": "datetime (required, cannot be in past)",
  "endDate": "datetime (required, must be >= startDate)",
  "reason": "string (optional, max 500)",
  "employeeId": "int (required)"
}
```

### 18. Update Leave Request

Only pending requests can be updated.

| Property | Value |
|----------|-------|
| **Endpoint** | `PUT /leaverequests/{id}` |
| **Auth Required** | Yes |

### 19. Delete Leave Request

Only pending requests can be deleted.

| Property | Value |
|----------|-------|
| **Endpoint** | `DELETE /leaverequests/{id}` |
| **Auth Required** | Yes |

### 20. Approve/Reject Leave Request

| Property | Value |
|----------|-------|
| **Endpoint** | `POST /leaverequests/approve` |
| **Auth Required** | Yes |

### Request Body

```json
{
  "id": "int (required)",
  "status": "Approved | Rejected",
  "rejectionReason": "string (required if status is Rejected)",
  "approvedById": "int (required)"
}
```

### 21. Get Pending Leave Requests

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /leaverequests/pending` |
| **Auth Required** | Yes |

### 22. Get Employee Leave Requests

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /leaverequests/employee/{employeeId}` |
| **Auth Required** | Yes |

---

## Attendance Endpoints

### 23. Get All Attendance Records

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /attendances` |
| **Auth Required** | Yes |

### 24. Get Attendance by ID

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /attendances/{id}` |
| **Auth Required** | Yes |

### 25. Create Attendance Record

| Property | Value |
|----------|-------|
| **Endpoint** | `POST /attendances` |
| **Auth Required** | Yes |

### Request Body

```json
{
  "date": "datetime (required, cannot be future)",
  "clockInTime": "datetime (optional)",
  "clockOutTime": "datetime (optional)",
  "remarks": "string (optional)",
  "isLate": "bool",
  "overtimeHours": "decimal (optional)",
  "employeeId": "int (required)"
}
```

### 26. Update Attendance

| Property | Value |
|----------|-------|
| **Endpoint** | `PUT /attendances/{id}` |
| **Auth Required** | Yes |

### 27. Delete Attendance

| Property | Value |
|----------|-------|
| **Endpoint** | `DELETE /attendances/{id}` |
| **Auth Required** | Yes |

### 28. Clock In

| Property | Value |
|----------|-------|
| **Endpoint** | `POST /attendances/clockin` |
| **Auth Required** | Yes |

### Request Body

```json
{
  "employeeId": "int (required)",
  "clockInTime": "datetime (required)",
  "remarks": "string (optional)"
}
```

### 29. Clock Out

| Property | Value |
|----------|-------|
| **Endpoint** | `POST /attendances/clockout` |
| **Auth Required** | Yes |

### Request Body

```json
{
  "employeeId": "int (required)",
  "clockOutTime": "datetime (required)",
  "remarks": "string (optional)",
  "overtimeHours": "decimal (optional)"
}
```

### 30. Get Employee Attendance

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /attendances/employee/{employeeId}` |
| **Auth Required** | Yes |

### 31. Get Attendance by Date

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /attendances/date/{date}` |
| **Auth Required** | Yes |

### 32. Get Today's Attendance for Employee

| Property | Value |
|----------|-------|
| **Endpoint** | `GET /attendances/today/{employeeId}` |
| **Auth Required** | Yes |

---

## Error Codes

| Code | Description |
|------|-------------|
| 200 | Success |
| 201 | Created |
| 204 | No Content |
| 400 | Bad Request |
| 401 | Unauthorized |
| 403 | Forbidden |
| 404 | Not Found |
| 429 | Too Many Requests |
| 500 | Internal Server Error |

---

## Rate Limiting

API endpoints are subject to rate limiting. If you exceed the limit, you will receive a `429 Too Many Requests` response.

---

## Notes

- All datetime values are in UTC format
- Pagination is not currently implemented
- Soft delete is used for employees and departments
- Leave requests and attendance records can be hard deleted