# MultiTenantAuth

A production-ready multi-tenant authentication and authorization system built with ASP.NET Core 8, demonstrating Clean Architecture, JWT-based authentication, role-based access control, and enterprise-grade security practices.

**Current Status:** Foundation Phase ✅ | Authorization Phase 🔄

---

## 🎯 Project Purpose

This project serves as a **learning and reference implementation** for:
- Building scalable multi-tenant SaaS applications
- Implementing JWT-based authentication
- Designing role-based access control (RBAC)
- Clean Architecture principles in .NET
- Data isolation and security in multi-tenant systems

Perfect for school management SaaS, where multiple schools (tenants) operate independently within the same system.

---

## ✨ Current Features (Working)

### ✅ Multi-Tenancy
- Complete tenant isolation using TenantId
- Global query filters for automatic data filtering
- Soft delete with tenant awareness
- Cross-tenant data access prevention

### ✅ Authentication
- JWT Bearer token authentication
- Secure password hashing (ASP.NET Identity)
- Auto-login on school registration
- Token expiration and validation
- Self-service school registration

### ✅ Authorization Framework
- Role-based system (SuperAdmin, SchoolAdmin, Teacher, Student)
- Role assignment during user creation
- Endpoint-level role checks `[Authorize(Roles = "...")]`
- Tenant-scoped authorization (SchoolAdmin only accesses own school)

### ✅ Data Validation
- FluentValidation for input validation
- Campus ownership verification
- School existence checks
- Email uniqueness validation

### ✅ Clean Architecture
- **Domain Layer:** Pure business entities, zero dependencies
- **Application Layer:** Interfaces, DTOs, Validators, Business Logic
- **Infrastructure Layer:** Repository Pattern, Unit of Work, Database, Identity
- **API Layer:** Controllers, HTTP responses, Swagger documentation

### ✅ Developer Experience
- Swagger UI for API testing
- Comprehensive error messages
- Consistent API response format
- Well-documented code with comments

---

## 🏗️ Architecture Overview 

┌─────────────────────────────────────────┐
│         API Layer (Controllers)         │
│      HTTP Requests & Responses          │
└──────────────┬──────────────────────────┘
│
┌──────────────▼──────────────────────────┐
│    Application Layer (Services, DTOs)   │
│  Business Logic & Data Contracts        │
└──────────────┬──────────────────────────┘
│
┌──────────────▼──────────────────────────┐
│  Infrastructure Layer (Repositories)    │
│  Database Access & External Services    │
└──────────────┬──────────────────────────┘
│
┌──────────────▼──────────────────────────┐
│      Domain Layer (Entities)            │
│    Pure Business Models                 │
└─────────────────────────────────────────┘


### Multi-Tenancy Flow
School Registration
↓
Auto-create School & Default Campus
↓
Create SchoolAdmin User
↓
Generate JWT Token with TenantId
↓
User requests endpoints with token
↓
System validates TenantId from token
↓
Global filters isolate data by TenantId
↓
Only school's data returned ✅


---

## 🔐 Security Features

✅ **Tenant Isolation** - Complete data separation by TenantId
✅ **Password Security** - ASP.NET Core Identity with salted hashing
✅ **JWT Tokens** - Stateless authentication with HS256 signature
✅ **Authorization Checks** - Role-based access to endpoints
✅ **Campus Validation** - Verify campus belongs to school
✅ **Soft Delete** - Logical deletion, not physical removal
✅ **HTTPS** - Enforced in development

---

## 📋 API Endpoints

### Auth
- `POST /api/v1/auth/register-school` - Register new school
- `POST /api/v1/auth/login` - Login
- `POST /api/v1/auth/register` - Create user (requires auth)

### Schools
- `GET /api/v1/tenants` - List schools (SuperAdmin)
- `POST /api/v1/tenants` - Create school (SuperAdmin)

### Campuses
- `GET /api/v1/tenants/{tenantId}/campuses` - List campuses
- `POST /api/v1/tenants/{tenantId}/campuses` - Create campus (requires auth)

---


## 🚀 Getting Started

### Prerequisites

- **.NET 8 SDK** ([Download](https://dotnet.microsoft.com/download))
- **SQL Server** (LocalDB included with Visual Studio, or Express Edition)
- **Visual Studio 2022** or **VS Code** with C# extension

### Installation

#### 1. Clone Repository
```bash
git clone https://github.com/YOUR_USERNAME/MultiTenantAuth.git
cd MultiTenantAuth
```

#### 2. Configure Database Connection

Open `MultiTenantAuth.API/appsettings.json` and update:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MultiTenantAuth;Trusted_Connection=true;"
}
```

#### 3. Create Database

```bash
dotnet ef database update --project MultiTenantAuth.Infrastructure
```

This creates the database and runs all migrations.

#### 4. Run Application

```bash
dotnet run --project MultiTenantAuth.API
```

Application starts at:
- **HTTPS:** `https://localhost:7137`
- **HTTP:** `http://localhost:5229`

#### 5. Open Swagger UI

Navigate to: `http://localhost:5229`

You'll see interactive API documentation.

---

## 🧪 Testing the System

### 1. Register a School

```bash
POST http://localhost:5229/api/v1/auth/register-school
Content-Type: application/json

{
  "schoolName": "Iqra Public School",
  "description": "A quality education institution",
  "adminEmail": "principal@iqra.edu.pk",
  "adminPassword": "Principal@1234",
  "adminFirstName": "Hanzala",
  "adminLastName": "Khan"
}
```

**Response:** JWT token + SchoolAdmin user created + Default campus auto-created

### 2. Login as SchoolAdmin

```bash
POST http://localhost:5229/api/v1/auth/login

{
  "email": "principal@iqra.edu.pk",
  "password": "Principal@1234"
}
```

**Response:** Get JWT token

### 3. Create Teacher User

```bash
POST http://localhost:5229/api/v1/auth/register
Authorization: Bearer {TOKEN_FROM_STEP_2}
Content-Type: application/json

{
  "email": "teacher@iqra.edu.pk",
  "password": "Teacher@1234",
  "firstName": "Fatima",
  "lastName": "Ahmed",
  "tenantId": "{SCHOOL_ID_FROM_STEP_1}",
  "campusId": "{CAMPUS_ID_FROM_STEP_1}",
  "roleId": "00000000-0000-0000-0000-000000000001"
}
```

**Response:** Teacher user created

### 4. Verify Multi-Tenancy

Login with a different school's token and try to access first school's data - should get **403 Forbidden** ✅

---

## 📚 Learning Path

### Phase 1: Foundation ✅
- [x] Multi-tenancy architecture
- [x] JWT authentication
- [x] Role system setup
- [x] Data isolation (TenantId)

### Phase 2: Authorization 🔄 (Next)
- [ ] Real RBAC enforcement
- [ ] Data ownership verification
- [ ] Role-based endpoint restrictions
- [ ] Cross-tenant access prevention

### Phase 3: User Management
- [ ] User listing (filtered by school)
- [ ] Role updates
- [ ] Soft delete users
- [ ] User status management

### Phase 4: Advanced Features
- [ ] Audit logging
- [ ] Email verification
- [ ] Password reset
- [ ] Two-factor authentication
- [ ] Custom domains for schools

---

## 🛠️ Tech Stack

| Layer | Technology | Version | Purpose |
|-------|-----------|---------|---------|
| **Runtime** | .NET | 8.0 | Application framework |
| **Web** | ASP.NET Core | 8.0 | Web API framework |
| **Database** | SQL Server | LocalDB | Data persistence |
| **ORM** | Entity Framework Core | 8.0 | Data access |
| **Identity** | ASP.NET Core Identity | 8.0 | User management |
| **Authentication** | JWT Bearer | - | Token-based auth |
| **Validation** | FluentValidation | 11.3.1 | Input validation |
| **API Docs** | Swagger/OpenAPI | - | Interactive documentation |
| **Architecture** | Clean Architecture | - | Separation of concerns |

---

## 📁 Project Structure

MultiTenantAuth.sln
│
├── MultiTenantAuth.Domain/
│   ├── Common/
│   │   └── BaseEntity.cs (Id, TenantId, CreatedAt, etc.)
│   └── Entities/
│       ├── Tenant.cs (Schools)
│       └── Campus.cs (Branches)
│
├── MultiTenantAuth.Application/
│   ├── Interfaces/ (Service contracts)
│   ├── DTOs/ (Data transfer objects)
│   ├── Validators/ (Input validation)
│   └── Services/ (Business logic - NOT HERE, in Infrastructure)
│
├── MultiTenantAuth.Infrastructure/
│   ├── Data/
│   │   ├── AppDbContext.cs (Database)
│   │   └── Identity/ (ApplicationUser, ApplicationRole)
│   ├── Repositories/
│   │   ├── Repository.cs (Generic repository)
│   │   └── UnitOfWork.cs (Transaction management)
│   └── Services/
│       ├── AuthService.cs
│       ├── TenantService.cs
│       └── CampusService.cs
│
└── MultiTenantAuth.API/
├── Controllers/
│   ├── AuthController.cs
│   ├── TenantController.cs
│   └── CampusController.cs
├── Models/
│   └── ApiResponse.cs
├── Program.cs (Configuration)
└── appsettings.json

---

## 🔑 Key Concepts Demonstrated

### 1. Multi-Tenancy
How multiple independent organizations (schools) use the same application with completely isolated data.

### 2. JWT Authentication
Stateless authentication using JSON Web Tokens - no server-side session storage needed.

### 3. Clean Architecture
Separating concerns into layers - Domain (business), Application (logic), Infrastructure (data), and API (HTTP).

### 4. Repository Pattern
Abstract database operations behind interfaces for testability and maintainability.

### 5. Unit of Work Pattern
Manage multiple repositories and coordinate transactions as a single unit.

### 6. Global Query Filters
Automatically filter data by TenantId at the database level for security.

### 7. Role-Based Access Control
Different users have different permissions based on assigned roles.

---

## 🚨 Known Limitations (To Be Implemented)

- [ ] RBAC not enforced at runtime (only declared)
- [ ] No audit logging for user actions
- [ ] No email notifications
- [ ] Password reset via email not implemented
- [ ] No two-factor authentication
- [ ] No refresh token rotation
- [ ] Limited error logging

---

## 📖 Code Examples

### How Multi-Tenancy Works

```csharp
// User logs in
var user = await _userManager.FindByEmailAsync(request.Email);

// Token contains TenantId
var token = GenerateJwtToken(user, role);
// Payload: { "tenantId": "5bb92c2f-f24f-44a2-b1c0-e6e1040a7538", ... }

// On next request, TenantId extracted from token
var userTenantId = User.FindFirst("tenantId")?.Value;

// All queries automatically filtered
var campuses = await _unitOfWork.CampusRepository.GetAllAsync();
// SQL: SELECT * FROM Campuses WHERE TenantId = '5bb92c2f...' AND IsDeleted = 0
```

### How Global Query Filters Work

```csharp
// In AppDbContext
protected override void OnModelCreating(ModelBuilder builder)
{
    // This filter runs AUTOMATICALLY on every query!
    builder.Entity<Campus>()
        .HasQueryFilter(c => !c.IsDeleted && c.TenantId == CurrentTenantId);
}
```

---

## 🤝 Contributing

This is a learning project. Feel free to:
- Fork and experiment
- Submit pull requests with improvements
- Create issues for bugs
- Share knowledge in discussions

---

## 📝 License

MIT License - Free to use, modify, and distribute

---

## 👨‍💻 Author

****
- GitHub: [@Hanzala Khan](https://github.com/HanzalaKhan07)
- Email: hanzala.connect@gmail.com@example.com

---

## 🎓 Resources Used

- [Microsoft Docs - ASP.NET Core Identity](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [JWT.io - JSON Web Tokens](https://jwt.io)
- [Clean Architecture - Uncle Bob](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)

---

## 📞 Support

If you have questions:
1. Check the [Issues](https://github.com/HanzalaKhan07/MultiTenantAuth/issues)
2. Create a new issue with details
3. Include error messages and steps to reproduce

---

**Last Updated:** May 2026
**Status:** Active Development 🚀



