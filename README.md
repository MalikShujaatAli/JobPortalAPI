# JobPortalAPI - ASP.NET Core Web API

A complete ASP.NET Core Web API project for a Job Portal system built with .NET 8, Entity Framework Core, SQL Server, and JWT authentication.

## Project Structure

```
JobPortalAPI/
??? Controllers/
?   ??? AuthController.cs
?   ??? JobsController.cs
?   ??? ApplicationsController.cs
??? Models/
?   ??? User.cs
?   ??? Job.cs
?   ??? Application.cs
??? DTOs/
?   ??? AuthDtos.cs
?   ??? JobDtos.cs
?   ??? ApplicationDtos.cs
??? Services/
?   ??? IAuthService.cs & AuthService.cs
?   ??? IJobService.cs & JobService.cs
?   ??? IApplicationService.cs & ApplicationService.cs
??? Repositories/
?   ??? IUserRepository.cs & UserRepository.cs
?   ??? IJobRepository.cs & JobRepository.cs
?   ??? IApplicationRepository.cs & ApplicationRepository.cs
??? Data/
?   ??? ApplicationDbContext.cs
??? Helpers/
?   ??? JwtHelper.cs
??? Migrations/
?   ??? [Database migrations]
??? Program.cs
??? appsettings.json
??? appsettings.Development.json
```

## Tech Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: SQL Server
- **ORM**: Entity Framework Core 8.0
- **Authentication**: JWT (JSON Web Tokens)
- **Password Hashing**: BCrypt.Net-Next
- **API Documentation**: Swagger/OpenAPI
- **Architecture**: Clean Layered Architecture

## Features

### Authentication & Authorization
- **JWT Authentication**: Secure token-based authentication
- **Role-Based Access Control**: Admin, Employer, Candidate roles
- **Password Hashing**: BCrypt for secure password storage

### User Management
- User registration with email validation
- User login with JWT token generation
- Role-based authorization

### Job Management
- **Post Jobs** (Employer only): Create new job listings
- **Update Jobs** (Employer only): Modify job listings
- **Delete Jobs** (Employer only): Remove job listings
- **Approve Jobs** (Admin only): Approve posted jobs before they appear
- **List Jobs** (Public): Browse approved jobs with pagination and filtering
- **Search & Filter**: Filter jobs by title and location

### Job Applications
- **Apply for Jobs** (Candidate only): Submit applications to jobs
- **View Applications** (Employer): See all applications for their jobs
- **View My Applications** (Candidate): Track application history
- **Withdraw Applications** (Candidate): Cancel submitted applications

### Database Design
- **User** Entity: Stores user information with roles
- **Job** Entity: Stores job listings with employer relationship
- **Application** Entity: Tracks job applications

### Relationships
- One Employer (User) ? Many Jobs
- One Job ? Many Applications
- One Candidate (User) ? Many Applications

## Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server (or SQL Server Express)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone or download the project**

2. **Update Connection String** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=JobPortalDB;Trusted_Connection=true;Encrypt=false;"
   }
   ```

3. **Update JWT Secret Key** in `appsettings.json`:
   ```json
   "JwtSettings": {
       "SecretKey": "your-new-secret-key-at-least-32-characters-long",
       "Issuer": "JobPortalAPI",
       "Audience": "JobPortalAPIUsers",
       "ExpirationHours": 24
   }
   ```

4. **Apply Database Migrations**:
   ```powershell
   dotnet ef database update
   ```
   
   Or in Package Manager Console:
   ```powershell
   Update-Database
   ```

5. **Run the Application**:
   ```powershell
   dotnet run
   ```

   The API will be available at: `https://localhost:5001`
   Swagger UI at: `https://localhost:5001/swagger`

## Default Credentials

After database migration, a default admin user is created:

- **Email**: `admin@jobportal.com`
- **Password**: `Admin@123`
- **Role**: `Admin`

## API Endpoints

### Authentication

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/auth/register` | Register new user | None |
| POST | `/api/auth/login` | Login and get JWT token | None |

### Jobs

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/jobs` | Get all approved jobs (paginated) | None |
| GET | `/api/jobs?pageNumber=1&pageSize=10&title=developer&location=NYC` | Filter jobs | None |
| GET | `/api/jobs/{id}` | Get job details | None |
| POST | `/api/jobs` | Create new job | Employer |
| PUT | `/api/jobs/{id}` | Update job | Employer |
| DELETE | `/api/jobs/{id}` | Delete job | Employer |
| PUT | `/api/jobs/{id}/approve` | Approve job (make visible) | Admin |

### Applications

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/applications/{jobId}` | Apply for a job | Candidate |
| GET | `/api/applications/my` | Get my applications | Candidate |
| GET | `/api/applications/job/{jobId}` | Get job applications (as employer) | Employer |
| DELETE | `/api/applications/{id}` | Withdraw application | Candidate |

## Example Usage

### 1. Register a User
```bash
POST /api/auth/register
Content-Type: application/json

{
    "name": "John Doe",
    "email": "john@example.com",
    "password": "SecurePass@123",
    "role": "Employer"
}
```

**Response**:
```json
{
    "userId": 2,
    "name": "John Doe",
    "email": "john@example.com",
    "role": "Employer",
    "token": "eyJhbGciOiJIUzI1NiIsInR..."
}
```

### 2. Login
```bash
POST /api/auth/login
Content-Type: application/json

{
    "email": "john@example.com",
    "password": "SecurePass@123"
}
```

### 3. Create a Job (as Employer)
```bash
POST /api/jobs
Authorization: Bearer <JWT_TOKEN>
Content-Type: application/json

{
    "title": "Senior Developer",
    "description": "We're looking for an experienced developer",
    "location": "New York, NY",
    "salary": 150000
}
```

**Response** (pending admin approval):
```json
{
    "id": 1,
    "title": "Senior Developer",
    "description": "We're looking for an experienced developer",
    "location": "New York, NY",
    "salary": 150000,
    "employerId": 2,
    "employerName": "John Doe",
    "isApproved": false,
    "createdAt": "2024-01-15T10:30:00"
}
```

### 4. Approve Job (as Admin)
```bash
PUT /api/jobs/1/approve
Authorization: Bearer <ADMIN_JWT_TOKEN>
```

### 5. Browse Jobs (Public)
```bash
GET /api/jobs?pageNumber=1&pageSize=10&title=Developer
```

**Response**:
```json
{
    "jobs": [
        {
            "id": 1,
            "title": "Senior Developer",
            "description": "We're looking for an experienced developer",
            "location": "New York, NY",
            "salary": 150000,
            "employerId": 2,
            "employerName": "John Doe",
            "isApproved": true,
            "createdAt": "2024-01-15T10:30:00"
        }
    ],
    "totalCount": 1,
    "pageNumber": 1,
    "pageSize": 10
}
```

### 6. Apply for Job (as Candidate)
```bash
POST /api/applications/1
Authorization: Bearer <CANDIDATE_JWT_TOKEN>
```

**Response**:
```json
{
    "id": 1,
    "jobId": 1,
    "jobTitle": "Senior Developer",
    "candidateId": 3,
    "candidateName": "Jane Smith",
    "candidateEmail": "jane@example.com",
    "appliedAt": "2024-01-15T11:00:00"
}
```

### 7. View Applications for a Job (as Employer)
```bash
GET /api/applications/job/1
Authorization: Bearer <EMPLOYER_JWT_TOKEN>
```

## JWT Token Usage

When you receive a JWT token from login, include it in subsequent requests:

```bash
Authorization: Bearer <YOUR_JWT_TOKEN>
```

The token contains the following claims:
- `NameIdentifier`: User ID
- `Email`: User email
- `Name`: User name
- `Role`: User role (Admin, Employer, or Candidate)

## Database Migrations

### Create a New Migration
```powershell
dotnet ef migrations add MigrationName
```

### Update Database with Latest Migration
```powershell
dotnet ef database update
```

### Remove Last Migration
```powershell
dotnet ef migrations remove
```

### View Migration History
```powershell
dotnet ef migrations list
```

## Error Handling

All endpoints follow RESTful conventions and return appropriate HTTP status codes:

- `200 OK` - Successful GET/PUT request
- `201 Created` - Successful POST request
- `204 No Content` - Successful DELETE request
- `400 Bad Request` - Invalid input or business logic error
- `401 Unauthorized` - Authentication failed or token expired
- `403 Forbidden` - Authorization failed (insufficient role)
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

## Security Considerations

1. **JWT Secret Key**: Change the default secret key in production
2. **HTTPS**: Always use HTTPS in production
3. **Password Hashing**: Passwords are hashed using BCrypt
4. **CORS**: Currently allows all origins - configure appropriately for production
5. **Token Expiration**: JWT tokens expire after 24 hours by default
6. **Role-Based Access**: All endpoints enforce role-based authorization

## Deployment

For production deployment:

1. Update `appsettings.json` with production database connection string
2. Set a strong JWT secret key (at least 32 characters)
3. Update connection string for production SQL Server
4. Set appropriate CORS policy
5. Enable HTTPS
6. Configure proper logging
7. Use environment variables for sensitive data

## Testing with Swagger

1. Navigate to `https://localhost:5001/swagger`
2. Click "Authorize" button
3. Paste your JWT token in the format: `Bearer <token>`
4. Test endpoints directly from Swagger UI

## Project Dependencies

- Microsoft.EntityFrameworkCore (8.0.0)
- Microsoft.EntityFrameworkCore.SqlServer (8.0.0)
- Microsoft.EntityFrameworkCore.Tools (8.0.0)
- Microsoft.AspNetCore.Authentication.JwtBearer (8.0.0)
- System.IdentityModel.Tokens.Jwt (8.15.0)
- Swashbuckle.AspNetCore (6.6.2)
- BCrypt.Net-Next (4.0.3)

## Architecture Overview

The project follows a clean layered architecture:

1. **Controllers**: Handle HTTP requests and responses
2. **Services**: Contain business logic
3. **Repositories**: Handle data access
4. **Models**: Database entities
5. **DTOs**: Data Transfer Objects for request/response
6. **Data**: DbContext and database configuration
7. **Helpers**: Utility classes (JWT helper)

## Troubleshooting

### Migration Issues
If you encounter migration issues, try:
```powershell
dotnet ef database drop
dotnet ef database update
```

### Connection String Issues
Ensure SQL Server is running and connection string is correct:
```
Server=.;Database=JobPortalDB;Trusted_Connection=true;Encrypt=false;
```

### JWT Token Errors
- Verify token is in "Bearer <token>" format
- Check token hasn't expired (24 hours)
- Ensure secret key matches in appsettings.json

## License

This project is provided as-is for educational purposes.

## Support

For issues or questions, review the code comments and API documentation in Swagger.
