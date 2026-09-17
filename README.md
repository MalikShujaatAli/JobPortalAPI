# Job Portal API

An **ASP.NET Core 8** REST API for a job board: employers post jobs, an admin approves them, candidates
browse and apply. Three roles, one full lifecycle, layered as Controllers → Services → Repositories.

> **Scope, honestly:** a learning project built to practise clean layering and role-based authorisation on
> a domain with more than one actor. It is small. What it is good for is showing how the pieces are
> separated and why.

---

## Stack

| | |
|---|---|
| Framework | ASP.NET Core 8 Web API |
| Data | Entity Framework Core 8, SQL Server |
| Auth | JWT bearer, role-based authorisation |
| Hashing | BCrypt.Net-Next |
| Docs | Swagger / OpenAPI |

## The three roles

| Role | Can do |
|---|---|
| **Admin** | Approve or reject posted jobs before they become publicly visible |
| **Employer** | Post, update and delete their own jobs; see applicants for those jobs |
| **Candidate** | Browse approved jobs with filtering and pagination; apply; track or withdraw applications |

A job is not visible on the public listing until `IsApproved` is set. That single flag is what makes this
a three-actor system rather than a CRUD table with a `role` column.

---

## Data model

```
User  (Id, Name, Email, PasswordHash, Role)
  │
  ├──< Job          (Id, Title, Description, Location, Salary, EmployerId, IsApproved, CreatedAt)
  │       │
  │       └──< Application  (Id, JobId, CandidateId, AppliedAt)
  │                 │
  └─────────────────┘
```

One employer has many jobs; one job has many applications; one candidate has many applications. `User`
carries both the `PostedJobs` and `Applications` navigation properties, which is why the role check
matters — the same table is both sides of the relationship.

---

## Layout

```
Controllers/     Auth, Jobs, Applications — HTTP only
Services/        IJobService, IApplicationService, IAuthService + implementations
Repositories/    IJobRepository, IApplicationRepository, IUserRepository + implementations
Data/            ApplicationDbContext
Helpers/         JwtHelper
DTOs/            request and response shapes, kept separate from entities
Migrations/      InitialCreate, FixSalary, FixAdminPassword
```

Every service and repository sits behind an interface and is registered in DI. The split is deliberate:
**controllers** translate HTTP, **services** hold the rules ("only the owning employer may edit this
job"), **repositories** talk to EF Core. Swapping SQL Server for something else should touch only the
bottom layer.

DTOs are separate from entities so the API surface does not change every time the schema does — and so a
`PasswordHash` can never accidentally be serialised into a response.

---

## Running it

Needs the .NET 8 SDK and SQL Server (LocalDB is fine).

```bash
# appsettings.json → ConnectionStrings:DefaultConnection
# appsettings.json → Jwt:Key (32+ characters), Jwt:Issuer, Jwt:Audience

dotnet restore
dotnet ef database update
dotnet run
```

Swagger UI is at `/swagger`. Register as an Employer, post a job, then register as an Admin to approve it
before it appears in the public listing — that ordering is the quickest way to see the lifecycle work.

`API_TESTING_GUIDE.md` in this repository has a worked request sequence.

---

## Known limitations

- **No CV or document upload.** Applications are a row, not a file.
- **No search beyond title and location filtering** — no full-text search, no salary range queries.
- **No email notifications** on approval or application.
- **No tests.**
- **Salary is a single `decimal`**, not a range, which most real job boards need.

The three migrations include two fixes (`FixSalary`, `FixAdminPassword`), which is what iterating on a
schema actually looks like rather than getting it right first time.

## Built by

Malik Shujaat Ali — [github.com/MalikShujaatAli](https://github.com/MalikShujaatAli) ·
[linkedin.com/in/malik-shujaat-ali](https://www.linkedin.com/in/malik-shujaat-ali)
