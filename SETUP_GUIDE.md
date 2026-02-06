# Setup & Migration Guide

## Quick Start

### Step 1: Prerequisites
- .NET 8 SDK installed
- SQL Server running
- IDE: Visual Studio 2022, VS Code, or Rider

### Step 2: Configure Database Connection

Edit `appsettings.json` and update the connection string:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=JobPortalDB;Trusted_Connection=true;Encrypt=false;"
}
```

**Examples:**
- Local: `Server=.;Database=JobPortalDB;Trusted_Connection=true;Encrypt=false;`
- Named Instance: `Server=DESKTOP-ABC\SQLEXPRESS;Database=JobPortalDB;Trusted_Connection=true;Encrypt=false;`
- With Authentication: `Server=myserver.database.windows.net;Database=JobPortalDB;User Id=sa;Password=YourPassword;Encrypt=true;`

### Step 3: Update JWT Configuration

Edit `appsettings.json` - **IMPORTANT FOR PRODUCTION**:

```json
"JwtSettings": {
    "SecretKey": "your-super-secret-key-that-is-at-least-32-characters-long-change-this",
    "Issuer": "JobPortalAPI",
    "Audience": "JobPortalAPIUsers",
    "ExpirationHours": 24
}
```

### Step 4: Install NuGet Packages

```powershell
dotnet restore
```

### Step 5: Run Migrations

**Option A: Using dotnet CLI**
```powershell
dotnet ef database update
```

**Option B: Using Package Manager Console (Visual Studio)**
```powershell
Update-Database
```

### Step 6: Run Application

```powershell
dotnet run
```

Navigate to `https://localhost:5001/swagger` to access Swagger UI.

---

## Database Migrations

### Create Migration After Model Changes

```powershell
dotnet ef migrations add DescriptiveMigrationName
```

Example:
```powershell
dotnet ef migrations add AddCompanyToJob
```

### Apply Migrations to Database

```powershell
dotnet ef database update
```

### Update to Specific Migration

```powershell
dotnet ef database update MigrationName
```

### Rollback to Previous Migration

```powershell
dotnet ef database update PreviousMigrationName
```

### Remove Last Unapplied Migration

```powershell
dotnet ef migrations remove
```

### List All Migrations

```powershell
dotnet ef migrations list
```

### Get SQL for Migration (Without Applying)

```powershell
dotnet ef migrations script
```

### Script Between Migrations

```powershell
dotnet ef migrations script OldMigration NewMigration
```

### Drop Database (Warning: Destructive)

```powershell
dotnet ef database drop
```

Then recreate:
```powershell
dotnet ef database update
```

---

## Default Credentials

After running migrations, login with:

- **Email**: `admin@jobportal.com`
- **Password**: `Admin@123`
- **Role**: `Admin`

> ?? **SECURITY**: Change this password in production!

---

## Environment Setup

### Development Environment

Use `appsettings.Development.json` for local development settings.

### Production Environment

Create `appsettings.Production.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=prod-server;Database=JobPortalDB;User Id=sa;Password=SecurePassword;Encrypt=true;"
  },
  "JwtSettings": {
    "SecretKey": "production-super-secret-key-minimum-32-characters-required-change-this",
    "Issuer": "JobPortalAPI",
    "Audience": "JobPortalAPIUsers",
    "ExpirationHours": 24
  }
}
```

Run with:
```powershell
dotnet run --environment Production
```

---

## Troubleshooting

### Issue: "Cannot open database connection"

**Solution**: Verify connection string and ensure SQL Server is running.

```powershell
sqlcmd -S . -Q "SELECT @@VERSION"
```

### Issue: Migration fails with "There is no pending migration"

**Solution**: Run `dotnet ef database update` to apply pending migrations.

### Issue: "Duplicate Email" error on seed data

**Solution**: The initial migration includes seed data. If it fails:

```powershell
dotnet ef database drop
dotnet ef database update
```

### Issue: Unable to connect in Package Manager Console

**Solution**: Make sure default project is set to the main project in Package Manager Console.

### Issue: JWT token invalid or expired

**Causes:**
- Token format incorrect (must be "Bearer <token>")
- Token expired (default 24 hours)
- Secret key changed after token issued

**Solution**: Get new token by logging in again.

---

## Development Workflow

### 1. Add New Entity

```csharp
// Models/NewEntity.cs
public class NewEntity
{
    public int Id { get; set; }
    // Add properties
}
```

### 2. Add DbSet to Context

```csharp
// Data/ApplicationDbContext.cs
public DbSet<NewEntity> NewEntities { get; set; }
```

### 3. Create Migration

```powershell
dotnet ef migrations add AddNewEntity
```

### 4. Review Migration File

Check `Migrations/[timestamp]_AddNewEntity.cs` for correctness

### 5. Update Database

```powershell
dotnet ef database update
```

### 6. Implement Repository Pattern

Create `INewEntityRepository.cs` and `NewEntityRepository.cs`

### 7. Implement Service

Create `INewEntityService.cs` and `NewEntityService.cs`

### 8. Create Controller

Create `NewEntitiesController.cs` with endpoints

### 9. Test with Swagger

Navigate to `https://localhost:5001/swagger` and test endpoints

---

## Useful PowerShell Commands

### Check Project Structure
```powershell
tree /f /A > project_structure.txt
```

### View Entity Framework Commands
```powershell
dotnet ef --help
```

### View Database Migrations
```powershell
dotnet ef migrations list
```

### Generate Migration Script for Deployment
```powershell
dotnet ef migrations script --output deployment.sql
```

---

## Azure SQL Database Setup

### 1. Create Azure SQL Database

Use Azure Portal to create a database.

### 2. Update Connection String

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=tcp:yourserver.database.windows.net,1433;Initial Catalog=JobPortalDB;Persist Security Info=False;User ID=sqladmin;Password=YourPassword;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
}
```

### 3. Run Migrations

```powershell
dotnet ef database update
```

---

## Docker Deployment

Create a `Dockerfile`:

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "JobPortalAPI.dll"]
```

Build and run:
```powershell
docker build -t jobportalapi .
docker run -p 8080:8080 jobportalapi
```

---

## Performance Optimization

### Enable Query Logging

Update `Program.cs`:

```csharp
.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
        .LogTo(Console.WriteLine, LogLevel.Information)
)
```

### Add Indexes to Migrations

```csharp
modelBuilder.Entity<User>()
    .HasIndex(u => u.Email)
    .IsUnique();
```

### Use Async Methods

Always use async/await for database operations:

```csharp
var user = await _userRepository.GetByIdAsync(id);
```

---

## Security Checklist

- [ ] JWT Secret Key changed in production
- [ ] Connection string uses strong password
- [ ] HTTPS enabled
- [ ] CORS policy configured appropriately
- [ ] SQL injection prevention (using EF Core)
- [ ] Default admin password changed
- [ ] Logs don't contain sensitive data
- [ ] Environment-specific configurations used
- [ ] Rate limiting implemented
- [ ] Input validation enforced

---

## Additional Resources

- [EF Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [JWT Documentation](https://jwt.io/)
- [SQL Server Connection Strings](https://www.connectionstrings.com/sql-server/)
