# Multi-Tenant Task Management SaaS API

A complete multi-tenant backend API built with ASP.NET Core where multiple companies use the same system with fully isolated data. Each company has its own users, roles, and tasks.

## 🎯 Features

### ✅ Core Features
- **Multi-Tenant Isolation**: Complete data isolation between companies using global query filters
- **JWT Authentication**: Secure login with token-based authentication
- **Role-Based Access Control (RBAC)**: Admin, Manager, and User roles
- **Task Management**: Full CRUD operations for tasks with assignment capabilities
- **User Management**: Complete user CRUD with role assignments
- **Role Management**: Create and manage roles per company

### 🔒 Security Features
- Password hashing with BCrypt
- JWT tokens with CompanyId, UserId, and Role claims
- Automatic tenant filtering on all queries
- CompanyId never accepted from request payloads
- Role-based authorization on all endpoints

### 🏗️ Architecture
- **Clean Architecture**: Separation of concerns with 4 layers
  - Domain (Entities, Enums)
  - Application (Services, DTOs, Interfaces, Validators)
  - Infrastructure (Persistence, Authentication, Repositories)
  - API (Controllers, Middleware)
- **Repository Pattern**: Generic repository with Unit of Work
- **DTOs**: Data Transfer Objects for all API operations
- **AutoMapper**: Object-to-object mapping
- **FluentValidation**: Request validation

### 🎁 Bonus Features
- Global exception handling middleware
- Custom exception classes (NotFoundException, UnauthorizedException, etc.)
- Database seeding with sample data
- Swagger API documentation
- Tenant-aware error messages

## 📋 Prerequisites

- .NET 8 SDK or later
- SQL Server (or SQL Server Express)
- Entity Framework Core Tools

## 🚀 Setup Instructions

### 1. Clone the Repository
```bash
git clone <repository-url>
cd TaskManagement.Api
```

### 2. Configure Database Connection

Update `appsettings.json` or `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TaskManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "SecretKey": "YourSuperSecretKey123456789012345678901234",
    "Issuer": "TaskManagementApi",
    "Audience": "TaskManagementClient"
  }
}
```

### 3. Run Database Migrations

```bash
# Navigate to Infrastructure project
cd TaskManagement.Infrastructure

# Add migration (if needed)
dotnet ef migrations add InitialCreate --startup-project ../TaskManagement.Api

# Update database
dotnet ef database update --startup-project ../TaskManagement.Api
```

**OR** simply run the application - it will automatically migrate and seed the database.

### 4. Run the Application

```bash
cd TaskManagement.Api
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`
- Swagger UI: `https://localhost:5001/swagger`

## 📚 API Endpoints

### Authentication

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@company.com",
  "password": "Admin123!"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "userId": 1,
  "userName": "Admin User",
  "companyId": 1,
  "role": "Admin"
}
```

### Users (Admin/Manager Access)

#### Get All Users (Company-scoped)
```http
GET /api/users
Authorization: Bearer {token}
```

#### Get User by ID
```http
GET /api/users/{id}
Authorization: Bearer {token}
```

#### Create User (Admin Only)
```http
POST /api/users
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john@company.com",
  "password": "Password123!",
  "roleId": 3
}
```

#### Update User (Admin Only)
```http
PUT /api/users/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "John Doe Updated",
  "email": "john.doe@company.com",
  "roleId": 2,
  "isActive": true
}
```

#### Delete User (Admin Only)
```http
DELETE /api/users/{id}
Authorization: Bearer {token}
```

### Roles

#### Get All Roles (Company-scoped)
```http
GET /api/roles
Authorization: Bearer {token}
```

#### Create Role (Admin Only)
```http
POST /api/roles
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "CustomRole"
}
```

#### Delete Role (Admin Only)
```http
DELETE /api/roles/{id}
Authorization: Bearer {token}
```

### Tasks

#### Get All Tasks (Company-scoped)
```http
GET /api/tasks
Authorization: Bearer {token}
```
- **Admin/Manager**: See all company tasks
- **User**: See only assigned tasks

#### Get Task by ID
```http
GET /api/tasks/{id}
Authorization: Bearer {token}
```

#### Create Task
```http
POST /api/tasks
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Implement Feature X",
  "description": "Complete the implementation of feature X",
  "assignedToId": 2
}
```

#### Update Task
```http
PUT /api/tasks/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Updated Task Title",
  "description": "Updated description",
  "status": 1,
  "assignedToId": 3
}
```

#### Delete Task (Admin Only)
```http
DELETE /api/tasks/{id}
Authorization: Bearer {token}
```

## 👤 Sample Credentials

The database is seeded with **3 companies** and **12 users** with realistic test data:

### Company 1: TechCorp Solutions

#### Admin User
- **Email**: `admin@techcorp.com`
- **Password**: `Admin123!`
- **Role**: Admin
- **Access**: Full access to all features

#### Project Manager
- **Email**: `manager@techcorp.com`
- **Password**: `Manager123!`
- **Role**: Manager
- **Access**: Manage tasks and view users

#### Developers
- **Email**: `john@techcorp.com`
- **Password**: `Dev123!`
- **Role**: Developer
- **Access**: Development tasks

- **Email**: `sarah@techcorp.com`
- **Password**: `Dev123!`
- **Role**: Developer
- **Access**: Development tasks

#### Test User
- **Email**: `user@techcorp.com`
- **Password**: `User123!`
- **Role**: User
- **Access**: View and update own assigned tasks only

---

### Company 2: Digital Innovations Ltd

#### Admin User
- **Email**: `admin@digital.com`
- **Password**: `Admin123!`
- **Role**: Admin
- **Access**: Full access to all features

#### Tech Lead
- **Email**: `lead@digital.com`
- **Password**: `Lead123!`
- **Role**: Manager
- **Access**: Manage tasks and view users

#### Developer
- **Email**: `mike@digital.com`
- **Password**: `Code123!`
- **Role**: Developer
- **Access**: Development tasks

#### Designer
- **Email**: `emma@digital.com`
- **Password**: `Design123!`
- **Role**: User
- **Access**: View and update own assigned tasks only

---

### Company 3: Cloud Systems Inc

#### Admin User
- **Email**: `admin@cloudsys.com`
- **Password**: `Admin123!`
- **Role**: Admin
- **Access**: Full access to all features

#### DevOps Manager
- **Email**: `devops@cloudsys.com`
- **Password**: `DevOps123!`
- **Role**: Manager
- **Access**: Manage tasks and view users

#### Engineer
- **Email**: `alex@cloudsys.com`
- **Password**: `Engineer123!`
- **Role**: Developer
- **Access**: Development tasks

## 🔐 Role Permissions

| Permission | Admin | Manager | Developer | User |
|------------|-------|---------|-----------|------|
| View all tasks | ✅ | ✅ | ✅ | ❌ |
| View assigned tasks | ✅ | ✅ | ✅ | ✅ |
| Create tasks | ✅ | ✅ | ✅ | ❌ |
| Update any task | ✅ | ✅ | ❌ | ❌ |
| Update own task | ✅ | ✅ | ✅ | ✅ |
| Delete tasks | ✅ | ❌ | ❌ | ❌ |
| Create users | ✅ | ❌ | ❌ | ❌ |
| Update users | ✅ | ❌ | ❌ | ❌ |
| Delete users | ✅ | ❌ | ❌ | ❌ |
| View users | ✅ | ✅ | ❌ | ❌ |
| Create roles | ✅ | ❌ | ❌ | ❌ |
| Delete roles | ✅ | ❌ | ❌ | ❌ |

## 📊 Sample Data

### Companies (3)
1. **TechCorp Solutions** - 5 users, 7 tasks
2. **Digital Innovations Ltd** - 4 users, 5 tasks
3. **Cloud Systems Inc** - 3 users, 4 tasks

### Total Records
- **Companies**: 3
- **Roles**: 12 (4 per company)
- **Users**: 12
- **Tasks**: 16 (various statuses)

### Task Statuses Included
- ✅ **Completed**: 5 tasks
- 🔄 **In Progress**: 5 tasks
- ⏳ **Pending**: 5 tasks
- ⏸️ **On Hold**: 2 tasks (1 cancelled for testing soft delete)

### Testing Multi-Tenant Isolation

Try these scenarios to verify tenant isolation:

1. **Login as Company 1 Admin** (`admin@techcorp.com`)
   - Can only see TechCorp users and tasks
   - Cannot access Digital or Cloud data

2. **Login as Company 2 Manager** (`lead@digital.com`)
   - Can only see Digital Innovations data
   - Cannot see TechCorp or Cloud Systems

3. **Login as Company 3 Developer** (`alex@cloudsys.com`)
   - Can only see assigned Cloud Systems tasks
   - Cannot see other companies' data

## 🗄️ Database Schema

### Tables
- **Companies**: Company information
- **Users**: User accounts with CompanyId and RoleId
- **Roles**: Role definitions per company
- **Tasks**: Task records with CompanyId, CreatedById, AssignedToId

### Key Relationships
- Company 1→N Users
- Company 1→N Roles
- Company 1→N Tasks
- Role 1→N Users
- User 1→N CreatedTasks
- User 1→N AssignedTasks

## 🛡️ Multi-Tenant Isolation

### How It Works
1. **TenantProvider**: Extracts CompanyId from JWT claims
2. **Global Query Filters**: Automatically filter all queries by CompanyId
3. **Service-Level Validation**: Additional checks in service layer
4. **Assignment Validation**: Ensures tasks can only be assigned to users within the same company

### Security Measures
- CompanyId is NEVER accepted from request payloads
- All database queries automatically include `WHERE CompanyId = @companyId`
- Cross-company access throws UnauthorizedAccessException
- Task assignments validated against company membership

## 🔧 Technology Stack

- **Framework**: ASP.NET Core 8.0 Web API
- **ORM**: Entity Framework Core 8.0
- **Database**: SQL Server
- **Authentication**: JWT Bearer Tokens
- **Password Hashing**: BCrypt.Net
- **Validation**: FluentValidation
- **Mapping**: AutoMapper
- **API Documentation**: Swagger/OpenAPI

## 📁 Project Structure

```
TaskManagement.Api/
├── Controllers/           # API endpoints
├── Extensions/            # DI configuration
├── Middleware/            # Exception handling
├── Properties/            # Launch settings

TaskManagement.Application/
├── DTOs/                  # Data Transfer Objects
├── Exceptions/            # Custom exceptions
├── Interfaces/            # Service contracts
├── Mappings/              # AutoMapper profiles
├── Services/              # Business logic
├── Validators/            # FluentValidation rules

TaskManagement.Domain/
├── Entities/              # Domain models
├── Enums/                 # Enumerations

TaskManagement.Infrastructure/
├── Authentication/        # JWT, Password hashing, Tenant provider
├── Migrations/            # EF Core migrations
├── Persistence/           # DbContext, seed data
├── Repositories/          # Generic repository, Unit of Work
```

## 🧪 Testing with Postman/cURL

### 1. Login and Get Token
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@company.com","password":"Admin123!"}'
```

### 2. Use Token in Subsequent Requests
```bash
curl -X GET https://localhost:5001/api/tasks \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

## 🐛 Error Handling

All errors return consistent JSON responses:

```json
{
  "error": "Task not found",
  "type": "Not Found"
}
```

Error Types:
- `Not Found` (404): Resource doesn't exist
- `Unauthorized` (401): Invalid credentials or insufficient permissions
- `Bad Request` (400): Validation errors
- `Conflict` (409): Duplicate resource
- `Internal Server Error` (500): Unexpected errors

## 📝 Notes

- All IDs use `int` type (auto-increment)
- CreatedAt timestamps are in UTC
- Passwords are hashed using BCrypt
- JWT tokens expire after 8 hours
- Database is automatically seeded on first run

## 🚀 Future Enhancements

- [ ] Pagination support for list endpoints
- [ ] Audit logging (UpdatedBy, UpdatedAt, DeletedAt)
- [ ] Email notifications for task assignments
- [ ] File attachments for tasks
- [ ] Task comments and activity log
- [ ] Advanced search and filtering
- [ ] Rate limiting
- [ ] Refresh token mechanism
- [ ] Unit and integration tests

## 👨‍💻 Development

### Add New Migration
```bash
dotnet ef migrations add MigrationName --project TaskManagement.Infrastructure --startup-project TaskManagement.Api
```

### Update Database
```bash
dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.Api
```

### Remove Last Migration
```bash
dotnet ef migrations remove --project TaskManagement.Infrastructure --startup-project TaskManagement.Api
```

## 📄 License

This project is built for educational and assessment purposes.

## 🤝 Support

For issues or questions, please create an issue in the repository.
