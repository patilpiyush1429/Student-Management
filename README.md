# Student Management System

ASP.NET Core Web API project for managing student records with JWT-based admin authentication and a Bootstrap UI.

---

## Project Structure

```
StudentManagementSystem.sln
├── src/
│   ├── StudentManagementSystem.Api           → Web API + wwwroot UI (controllers, middleware, static files)
│   ├── StudentManagementSystem.Application   → DTOs, interfaces, service contracts
│   ├── StudentManagementSystem.Domain        → Entities (Student, AdminUser)
│   └── StudentManagementSystem.Infrastructure→ EF Core, repositories, JWT, AuthService
└── tests/
    └── StudentManagementSystem.Tests         → xUnit unit tests
```

---

## Features

- Clean layered architecture (API → Application → Domain ← Infrastructure)
- JWT authentication for all student endpoints
- Admin registration with hashed passwords (no hardcoded credentials)
- Student CRUD with unique email constraint
- Pagination on student listing
- Global exception handling with consistent error responses
- Swagger UI with Bearer token support
- Bootstrap UI (Login, Register Admin, Students list, Student form)
- Docker support
- Unit tests with xUnit

---

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (local)

---

## Configuration

Open `src/StudentManagementSystem.Api/appsettings.json` and update the connection string to match your SQL Server:



Replace `YOUR_SERVER_NAME` with your SQL Server instance name (e.g. `localhost\SQLEXPRESS`, `PIYUSH`).

The database and tables are created automatically on first run — no manual migration needed.

---

## How to Run

```powershell
cd C:\Users\PC\Desktop\zestTask\zestTask

dotnet restore StudentManagementSystem.sln --configfile NuGet.Config

dotnet run --project src/StudentManagementSystem.Api --launch-profile http
```

Then open your browser and go to:

```
http://localhost:5023/index.html
```

This opens the **Login page** directly.

---

## Pages

| Page | URL |
|---|---|
| Login | `http://localhost:5023/index.html` |
| Register Admin | `http://localhost:5023/register-admin.html` |
| Students List | `http://localhost:5023/students.html` |
| Swagger UI | `http://localhost:5023/swagger` |

---

## API Endpoints

### Auth

| Method | Endpoint | Auth Required |
|---|---|---|
| POST | `/api/auth/register-admin` | No |
| POST | `/api/auth/login` | No |

**Register Admin request body:**
```json
{
  "displayName": "System Administrator",
  "userName": "admin",
  "email": "admin@example.com",
  "password": "Admin@123",
  "confirmPassword": "Admin@123"
}
```

**Password rules:** minimum 8 characters, must include uppercase, lowercase, number, and special character.

**Login request body:**
```json
{
  "username": "admin",
  "password": "Admin@123"
}
```

---

### Students (JWT required)

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/students?pageNumber=1&pageSize=10` | List students (paginated) |
| GET | `/api/students/{id}` | Get student by ID |
| POST | `/api/students` | Create student |
| PUT | `/api/students/{id}` | Update student |
| DELETE | `/api/students/{id}` | Delete student |

**Student request body:**
```json
{
  "name": "Jane Doe",
  "email": "jane.doe@example.com",
  "age": 22,
  "course": "Computer Science"
}
```

Add the token from login to all student requests:
```
Authorization: Bearer <your_token>
```

---

## Response Format

**Success:**
```json
{
  "success": true,
  "data": {},
  "message": "Student created successfully."
}
```

**Validation error:**
```json
{
  "success": false,
  "message": "Validation failed.",
  "errors": ["Password must have at least 8 characters, one uppercase, one lowercase, one number, and one special character."]
}
```

**Not found / domain error:**
```json
{
  "message": "Student with id 99 was not found.",
  "statusCode": 404,
  "details": null
}
```

---

## Run Tests

```powershell
dotnet test StudentManagementSystem.sln
```

---

## Docker

```powershell
docker build -t student-management-system .
docker run -p 8080:8080 student-management-system
```
