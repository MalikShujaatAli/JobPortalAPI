# Getting Started - JobPortalAPI

## Quick Setup (2 minutes)

### Step 1: Update Connection String
Edit `appsettings.json`:
```json
"DefaultConnection": "Server=.;Database=JobPortalDB;Trusted_Connection=true;Encrypt=false;"
```

### Step 2: Apply Database
```bash
dotnet ef database update
```

### Step 3: Run API
```bash
dotnet run
```

### Step 4: Test in Swagger
Navigate to: `https://localhost:5001/swagger`

---

## Default Admin Credentials

```
Email:    admin@jobportal.com
Password: Admin@123
Role:     Admin
```

**Note:** After migration, run this command to update admin password:
```bash
dotnet ef database update
```

---

## Testing the API

### 1. Login as Admin
```bash
POST /api/auth/login
{
  "email": "admin@jobportal.com",
  "password": "Admin@123"
}
```

### 2. Register New User (Employer)
```bash
POST /api/auth/register
{
  "name": "Tech Corp",
  "email": "employer@techcorp.com",
  "password": "SecurePass@123",
  "role": "Employer"
}
```

### 3. Create Job (Employer)
```bash
POST /api/jobs
Authorization: Bearer <TOKEN>
{
  "title": "Senior Developer",
  "description": "Looking for experienced developer",
  "location": "New York, NY",
  "salary": 150000
}
```

### 4. Approve Job (Admin)
```bash
PUT /api/jobs/1/approve
Authorization: Bearer <ADMIN_TOKEN>
```

### 5. Browse Jobs (Public)
```bash
GET /api/jobs?pageNumber=1&pageSize=10
```

### 6. Apply for Job (Candidate)
```bash
POST /api/applications/1
Authorization: Bearer <CANDIDATE_TOKEN>
```

---

## Key Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login get JWT token

### Jobs (Employer + Admin)
- `GET /api/jobs` - List approved jobs (public)
- `GET /api/jobs/{id}` - Get job details (public)
- `POST /api/jobs` - Create job (employer only)
- `PUT /api/jobs/{id}` - Update job (employer only)
- `DELETE /api/jobs/{id}` - Delete job (employer only)
- `PUT /api/jobs/{id}/approve` - Approve job (admin only)

### Applications (Candidate + Employer)
- `POST /api/applications/{jobId}` - Apply for job (candidate)
- `GET /api/applications/my` - View my applications (candidate)
- `GET /api/applications/job/{jobId}` - View job applications (employer)
- `DELETE /api/applications/{id}` - Withdraw application (candidate)

---

## Architecture

```
Request ? Controller ? Service ? Repository ? Database
```

**Clean Layered Design:**
- Controllers: HTTP handlers
- Services: Business logic
- Repositories: Data access
- Models: Database entities
- DTOs: Request/response objects

---

## Database Schema

### Users Table
```sql
Id (PK) | Name | Email (Unique) | PasswordHash | Role
```

### Jobs Table
```sql
Id (PK) | Title | Description | Location | Salary | 
EmployerId (FK) | IsApproved | CreatedAt
```

### Applications Table
```sql
Id (PK) | JobId (FK) | CandidateId (FK) | AppliedAt
```

---

## Roles & Permissions

| Role | Can Do |
|------|--------|
| Admin | Approve jobs, all endpoints |
| Employer | Post/update/delete own jobs, view applications |
| Candidate | Apply to jobs, view own applications |

---

## Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=JobPortalDB;Trusted_Connection=true;Encrypt=false;"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-minimum-32-characters",
    "Issuer": "JobPortalAPI",
    "Audience": "JobPortalAPIUsers",
    "ExpirationHours": 24
  }
}
```

**Important:** Change `SecretKey` in production!

---

## Troubleshooting

### Problem: "Cannot open database connection"
**Solution:** Verify connection string and SQL Server is running

### Problem: "401 Invalid email or password"
**Solution:** Run `dotnet ef database update` to apply latest migrations with correct seed password

### Problem: "403 Forbidden on applications endpoint"
**Solution:** Ensure you're logged in with correct role (Employer to view applications, Candidate to apply)

### Problem: "Job not found when applying"
**Solution:** Job must be approved by Admin first. Use `PUT /api/jobs/1/approve`

---

## Migration Commands

### Create Database
```bash
dotnet ef database update
```

### Create New Migration
```bash
dotnet ef migrations add MigrationName
```

### Apply Migration
```bash
dotnet ef database update
```

### Drop Database
```bash
dotnet ef database drop
```

---

## Technology Stack

- **Framework:** ASP.NET Core 8.0
- **Database:** SQL Server
- **ORM:** Entity Framework Core 8.0
- **Auth:** JWT Bearer Tokens
- **Password:** BCrypt.Net-Next
- **API Docs:** Swagger/OpenAPI

---

## Security

- JWT authentication with configurable expiration
- BCrypt password hashing (never store plain text)
- Role-based access control
- Ownership verification for user data
- SQL injection prevention via EF Core

---

## What's Included

? 12 fully functional API endpoints  
? Complete JWT authentication  
? Role-based authorization (Admin, Employer, Candidate)  
? Database with relationships  
? Pagination and filtering  
? Error handling  
? Swagger documentation  
? Production-ready code  

---

## Next Steps

1. Update connection string
2. Run `dotnet ef database update`
3. Run `dotnet run`
4. Test in Swagger at `https://localhost:5001/swagger`
5. Login with admin credentials
6. Create test data

---

**Ready to deploy!** ??
