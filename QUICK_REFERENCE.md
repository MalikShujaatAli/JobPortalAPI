# Quick Reference Guide

## ? Quick Start (5 minutes)

### 1. Setup Connection String
Edit `appsettings.json`:
```json
"DefaultConnection": "Server=.;Database=JobPortalDB;Trusted_Connection=true;Encrypt=false;"
```

### 2. Create Database
```powershell
dotnet ef database update
```

### 3. Run Application
```powershell
dotnet run
```

### 4. Access Swagger
Open: `https://localhost:5001/swagger`

---

## ?? Default Credentials

| Field | Value |
|-------|-------|
| Email | `admin@jobportal.com` |
| Password | `Admin@123` |
| Role | Admin |

---

## ?? Common API Calls

### 1. Login
```bash
POST /api/auth/login
{
    "email": "admin@jobportal.com",
    "password": "Admin@123"
}
```

### 2. Browse Jobs
```bash
GET /api/jobs?pageNumber=1&pageSize=10&title=Developer&location=NYC
```

### 3. Create Job (Employer)
```bash
POST /api/jobs
Authorization: Bearer <TOKEN>
{
    "title": "Senior Developer",
    "description": "Looking for experienced dev",
    "location": "New York",
    "salary": 150000
}
```

### 4. Approve Job (Admin)
```bash
PUT /api/jobs/1/approve
Authorization: Bearer <ADMIN_TOKEN>
```

### 5. Apply for Job (Candidate)
```bash
POST /api/applications/1
Authorization: Bearer <CANDIDATE_TOKEN>
```

### 6. View Applications (Employer)
```bash
GET /api/applications/job/1
Authorization: Bearer <EMPLOYER_TOKEN>
```

---

## ?? Token Usage

All authenticated endpoints require:
```
Authorization: Bearer <JWT_TOKEN>
```

Get token from login response. Token expires after 24 hours.

---

## ?? User Roles & Permissions

| Role | Can Do |
|------|--------|
| **Admin** | Approve jobs, see all endpoints |
| **Employer** | Post jobs, view applications for their jobs |
| **Candidate** | Apply to jobs, view own applications |

---

## ??? Project Structure

```
Controllers/      ? HTTP handlers (Auth, Jobs, Applications)
Models/          ? Database entities (User, Job, Application)
DTOs/            ? Request/response data (Auth, Job, Application DTOs)
Services/        ? Business logic (Auth, Job, Application services)
Repositories/    ? Data access (User, Job, Application repos)
Data/            ? DbContext
Helpers/         ? JWT utilities
Migrations/      ? Database migrations
```

---

## ??? Common Commands

### Database
```bash
# Create migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Drop database
dotnet ef database drop

# View migrations
dotnet ef migrations list
```

### Build & Run
```bash
# Build
dotnet build

# Run
dotnet run

# Publish
dotnet publish -c Release
```

---

## ?? HTTP Status Codes

| Code | Meaning |
|------|---------|
| 200 | OK (GET/PUT success) |
| 201 | Created (POST success) |
| 204 | No Content (DELETE success) |
| 400 | Bad Request (validation error) |
| 401 | Unauthorized (no/invalid token) |
| 403 | Forbidden (insufficient role) |
| 404 | Not Found (resource missing) |
| 500 | Server Error |

---

## ?? Key Endpoints

### Auth
- `POST /api/auth/register` - Register
- `POST /api/auth/login` - Login

### Jobs
- `GET /api/jobs` - List (public)
- `POST /api/jobs` - Create (employer)
- `PUT /api/jobs/{id}` - Update (employer)
- `DELETE /api/jobs/{id}` - Delete (employer)
- `PUT /api/jobs/{id}/approve` - Approve (admin)

### Applications
- `POST /api/applications/{jobId}` - Apply (candidate)
- `GET /api/applications/my` - My applications (candidate)
- `GET /api/applications/job/{jobId}` - View job apps (employer)
- `DELETE /api/applications/{id}` - Withdraw (candidate)

---

## ?? Test User Registration

Create test users:

**Employer**:
```json
{
    "name": "Tech Corp",
    "email": "employer@techcorp.com",
    "password": "Pass@123456",
    "role": "Employer"
}
```

**Candidate**:
```json
{
    "name": "John Developer",
    "email": "john@dev.com",
    "password": "Pass@123456",
    "role": "Candidate"
}
```

---

## ?? Quick Troubleshooting

| Problem | Solution |
|---------|----------|
| Can't connect to DB | Check connection string & SQL Server running |
| Token expired | Login again to get new token |
| 403 Forbidden | Check user role matches endpoint requirements |
| Job not visible | Only approved jobs show in public list |
| Can't apply twice | Duplicate applications are prevented |

---

## ?? Checklist - First Run

- [ ] Update connection string in `appsettings.json`
- [ ] Update JWT secret key in `appsettings.json`
- [ ] Run `dotnet ef database update`
- [ ] Run `dotnet run`
- [ ] Navigate to `https://localhost:5001/swagger`
- [ ] Login with `admin@jobportal.com` / `Admin@123`
- [ ] Test creating and approving a job
- [ ] Create candidate and employer accounts
- [ ] Test job application flow

---

## ?? Deployment Checklist

- [ ] Change JWT secret key (32+ characters)
- [ ] Update connection string to production DB
- [ ] Set ASPNETCORE_ENVIRONMENT=Production
- [ ] Configure CORS for production domain
- [ ] Enable HTTPS
- [ ] Review security policies
- [ ] Set up logging
- [ ] Run migrations on production
- [ ] Test all endpoints
- [ ] Set up monitoring/alerts

---

## ?? File Locations

| File | Purpose |
|------|---------|
| `Program.cs` | App configuration & startup |
| `appsettings.json` | Configuration |
| `Controllers/*.cs` | HTTP endpoints |
| `Services/*.cs` | Business logic |
| `Repositories/*.cs` | Data access |
| `Models/*.cs` | Database entities |
| `DTOs/*.cs` | Request/response objects |
| `Migrations/*.cs` | Database schema |

---

## ?? Default Port

- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger**: `https://localhost:5001/swagger`

---

## ?? Database Files (Local)

SQL Server local instance files:
```
C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\
```

---

## ?? View Logs

### In Visual Studio
- View ? Output ? Show output from: Build

### In Console
```bash
dotnet run --verbose
```

---

## ?? Support Resources

1. **README.md** - Full documentation
2. **SETUP_GUIDE.md** - Installation & setup
3. **API_TESTING_GUIDE.md** - Endpoint examples
4. **IMPLEMENTATION_SUMMARY.md** - Architecture overview

---

## ?? Environment Variables

For production, use environment variables:
```bash
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=...
JwtSettings__SecretKey=...
JwtSettings__Issuer=JobPortalAPI
JwtSettings__Audience=JobPortalAPIUsers
JwtSettings__ExpirationHours=24
```

---

## ?? Key Concepts

- **JWT**: JSON Web Tokens for stateless authentication
- **Repository Pattern**: Data access abstraction
- **Dependency Injection**: Loose coupling via constructor injection
- **Async/Await**: Non-blocking operations
- **Clean Architecture**: Layered separation of concerns
- **BCrypt**: Secure password hashing

---

## ?? Performance Tips

1. Use pagination for large result sets
2. Filter by title/location before browsing
3. Use async endpoints for long operations
4. Add indexes for frequently queried fields
5. Use caching for frequently accessed data

---

## ?? Security Reminders

- ? Change default admin password
- ? Use strong JWT secret (32+ chars)
- ? Enable HTTPS in production
- ? Validate all user input
- ? Don't expose stack traces in production
- ? Use environment variables for secrets
- ? Keep dependencies updated
- ? Implement rate limiting

---

## ?? Quick Help

**Can't login?**
- Use email: `admin@jobportal.com`
- Use password: `Admin@123`
- Check caps lock

**Job not showing?**
- Only approved jobs appear in list
- Use admin to approve jobs

**Can't create job?**
- Must be Employer role
- Must include token in Authorization header

**Token expired?**
- Login again to get new token
- Default expiration: 24 hours

---

## ?? You're Ready!

Your JobPortalAPI is now ready to use. Start with:

1. Create admin first (already exists)
2. Create employer account
3. Create candidate account
4. Employer posts job
5. Admin approves job
6. Candidate applies
7. Employer views applications

**Happy Coding!** ??
