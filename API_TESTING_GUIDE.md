# API Testing Guide

## Overview

This guide provides detailed examples for testing all JobPortalAPI endpoints using cURL, Postman, or direct HTTP requests.

---

## Authentication Endpoints

### 1. Register User

**Request:**
```http
POST /api/auth/register
Content-Type: application/json

{
    "name": "John Employer",
    "email": "john@company.com",
    "password": "SecurePass@123",
    "role": "Employer"
}
```

**cURL:**
```bash
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Employer",
    "email": "john@company.com",
    "password": "SecurePass@123",
    "role": "Employer"
  }'
```

**Response (201 Created):**
```json
{
    "userId": 2,
    "name": "John Employer",
    "email": "john@company.com",
    "role": "Employer",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiIyIiwiZW1haWwiOiJqb2huQGNvbXBhbnkuY29tIiwidW5pcXVlX25hbWUiOiJKb2huIEVtcGxveWVyIiwicm9sZSI6IkVtcGxveWVyIiwibmJmIjoxNzA1MzAwMDAwLCJleHAiOjE3MDUzODYwMDAsImlhdCI6MTcwNTMwMDAwMH0.xxxxx"
}
```

**Valid Roles:**
- `Admin` - Administrative access
- `Employer` - Post and manage jobs
- `Candidate` - Apply to jobs

---

### 2. Login User

**Request:**
```http
POST /api/auth/login
Content-Type: application/json

{
    "email": "john@company.com",
    "password": "SecurePass@123"
}
```

**cURL:**
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john@company.com",
    "password": "SecurePass@123"
  }'
```

**Response (200 OK):**
```json
{
    "userId": 2,
    "name": "John Employer",
    "email": "john@company.com",
    "role": "Employer",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Error Response (401 Unauthorized):**
```json
{
    "title": "Unauthorized",
    "status": 401,
    "detail": "Invalid email or password"
}
```

---

## Job Endpoints

### 3. Get All Jobs (Public, Paginated)

**Request:**
```http
GET /api/jobs?pageNumber=1&pageSize=10&title=Developer&location=New York
```

**cURL:**
```bash
curl -X GET "https://localhost:5001/api/jobs?pageNumber=1&pageSize=10&title=Developer&location=New York"
```

**Response (200 OK):**
```json
{
    "jobs": [
        {
            "id": 1,
            "title": "Senior Developer",
            "description": "We are looking for an experienced developer",
            "location": "New York, NY",
            "salary": 150000,
            "employerId": 2,
            "employerName": "John Employer",
            "isApproved": true,
            "createdAt": "2024-01-15T10:30:00"
        }
    ],
    "totalCount": 1,
    "pageNumber": 1,
    "pageSize": 10
}
```

**Query Parameters:**
- `pageNumber` - Page number (default: 1)
- `pageSize` - Items per page (default: 10)
- `title` - Filter by job title (optional)
- `location` - Filter by location (optional)

---

### 4. Get Job by ID (Public)

**Request:**
```http
GET /api/jobs/1
```

**cURL:**
```bash
curl -X GET https://localhost:5001/api/jobs/1
```

**Response (200 OK):**
```json
{
    "id": 1,
    "title": "Senior Developer",
    "description": "We are looking for an experienced developer",
    "location": "New York, NY",
    "salary": 150000,
    "employerId": 2,
    "employerName": "John Employer",
    "isApproved": true,
    "createdAt": "2024-01-15T10:30:00"
}
```

**Error Response (404 Not Found):**
```json
{
    "title": "Not Found",
    "status": 404,
    "detail": "Job not found"
}
```

---

### 5. Create Job (Employer Only)

**Request:**
```http
POST /api/jobs
Authorization: Bearer <JWT_TOKEN>
Content-Type: application/json

{
    "title": "Senior Developer",
    "description": "We are looking for an experienced developer with 5+ years experience",
    "location": "New York, NY",
    "salary": 150000
}
```

**cURL:**
```bash
curl -X POST https://localhost:5001/api/jobs \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Senior Developer",
    "description": "We are looking for an experienced developer",
    "location": "New York, NY",
    "salary": 150000
  }'
```

**Response (201 Created):**
```json
{
    "id": 1,
    "title": "Senior Developer",
    "description": "We are looking for an experienced developer",
    "location": "New York, NY",
    "salary": 150000,
    "employerId": 2,
    "employerName": "John Employer",
    "isApproved": false,
    "createdAt": "2024-01-15T10:30:00"
}
```

**Note:** `isApproved` is `false` until an admin approves it.

---

### 6. Update Job (Employer Only)

**Request:**
```http
PUT /api/jobs/1
Authorization: Bearer <JWT_TOKEN>
Content-Type: application/json

{
    "title": "Senior Developer - Updated",
    "description": "Updated description",
    "location": "San Francisco, CA",
    "salary": 160000
}
```

**cURL:**
```bash
curl -X PUT https://localhost:5001/api/jobs/1 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Senior Developer - Updated",
    "description": "Updated description",
    "location": "San Francisco, CA",
    "salary": 160000
  }'
```

**Response (200 OK):**
```json
{
    "id": 1,
    "title": "Senior Developer - Updated",
    "description": "Updated description",
    "location": "San Francisco, CA",
    "salary": 160000,
    "employerId": 2,
    "employerName": "John Employer",
    "isApproved": false,
    "createdAt": "2024-01-15T10:30:00"
}
```

**Error Response (404 Not Found):**
```json
{
    "title": "Not Found",
    "status": 404,
    "detail": "Job not found or you don't have permission to update it"
}
```

---

### 7. Delete Job (Employer Only)

**Request:**
```http
DELETE /api/jobs/1
Authorization: Bearer <JWT_TOKEN>
```

**cURL:**
```bash
curl -X DELETE https://localhost:5001/api/jobs/1 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response (204 No Content):**
(No body)

---

### 8. Approve Job (Admin Only)

**Request:**
```http
PUT /api/jobs/1/approve
Authorization: Bearer <ADMIN_JWT_TOKEN>
```

**cURL:**
```bash
curl -X PUT https://localhost:5001/api/jobs/1/approve \
  -H "Authorization: Bearer <ADMIN_TOKEN>"
```

**Response (204 No Content):**
(No body)

**Note:** After approval, job appears in public listings.

---

## Application Endpoints

### 9. Apply for Job (Candidate Only)

**Request:**
```http
POST /api/applications/1
Authorization: Bearer <CANDIDATE_JWT_TOKEN>
```

**cURL:**
```bash
curl -X POST https://localhost:5001/api/applications/1 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response (201 Created):**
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

**Error Response (400 Bad Request):**
```json
{
    "title": "Bad Request",
    "status": 400,
    "detail": "Job not found, not approved, or you have already applied"
}
```

---

### 10. View My Applications (Candidate Only)

**Request:**
```http
GET /api/applications/my
Authorization: Bearer <CANDIDATE_JWT_TOKEN>
```

**cURL:**
```bash
curl -X GET https://localhost:5001/api/applications/my \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response (200 OK):**
```json
[
    {
        "id": 1,
        "jobId": 1,
        "jobTitle": "Senior Developer",
        "candidateId": 3,
        "candidateName": "Jane Smith",
        "candidateEmail": "jane@example.com",
        "appliedAt": "2024-01-15T11:00:00"
    },
    {
        "id": 2,
        "jobId": 2,
        "jobTitle": "Junior Developer",
        "candidateId": 3,
        "candidateName": "Jane Smith",
        "candidateEmail": "jane@example.com",
        "appliedAt": "2024-01-15T11:30:00"
    }
]
```

---

### 11. View Job Applications (Employer Only)

**Request:**
```http
GET /api/applications/job/1
Authorization: Bearer <EMPLOYER_JWT_TOKEN>
```

**cURL:**
```bash
curl -X GET https://localhost:5001/api/applications/job/1 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response (200 OK):**
```json
[
    {
        "id": 1,
        "jobId": 1,
        "jobTitle": "Senior Developer",
        "candidateId": 3,
        "candidateName": "Jane Smith",
        "candidateEmail": "jane@example.com",
        "appliedAt": "2024-01-15T11:00:00"
    },
    {
        "id": 5,
        "jobId": 1,
        "jobTitle": "Senior Developer",
        "candidateId": 4,
        "candidateName": "Bob Johnson",
        "candidateEmail": "bob@example.com",
        "appliedAt": "2024-01-15T12:15:00"
    }
]
```

---

### 12. Withdraw Application (Candidate Only)

**Request:**
```http
DELETE /api/applications/1
Authorization: Bearer <CANDIDATE_JWT_TOKEN>
```

**cURL:**
```bash
curl -X DELETE https://localhost:5001/api/applications/1 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response (204 No Content):**
(No body)

---

## Testing Flow Example

### Complete User Journey

#### 1. Register as Employer
```bash
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Acme Corp",
    "email": "hr@acme.com",
    "password": "AcmePass@123",
    "role": "Employer"
  }'
# Save: EMPLOYER_TOKEN
```

#### 2. Register as Candidate
```bash
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Alice Developer",
    "email": "alice@dev.com",
    "password": "AlicePass@123",
    "role": "Candidate"
  }'
# Save: CANDIDATE_TOKEN
```

#### 3. Employer Posts Job
```bash
curl -X POST https://localhost:5001/api/jobs \
  -H "Authorization: Bearer EMPLOYER_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "React Developer",
    "description": "Looking for React expert",
    "location": "Remote",
    "salary": 120000
  }'
# Save: JOB_ID (from response)
```

#### 4. Admin Login (default)
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@jobportal.com",
    "password": "Admin@123"
  }'
# Save: ADMIN_TOKEN
```

#### 5. Admin Approves Job
```bash
curl -X PUT https://localhost:5001/api/jobs/JOB_ID/approve \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

#### 6. Candidate Applies
```bash
curl -X POST https://localhost:5001/api/applications/JOB_ID \
  -H "Authorization: Bearer CANDIDATE_TOKEN"
```

#### 7. Employer Views Applications
```bash
curl -X GET https://localhost:5001/api/applications/job/JOB_ID \
  -H "Authorization: Bearer EMPLOYER_TOKEN"
```

---

## Error Codes Reference

| Status | Description |
|--------|-------------|
| 200 | OK - Successful request |
| 201 | Created - Resource created |
| 204 | No Content - Successful deletion |
| 400 | Bad Request - Invalid input or validation error |
| 401 | Unauthorized - Missing or invalid token |
| 403 | Forbidden - Insufficient permissions/role |
| 404 | Not Found - Resource doesn't exist |
| 500 | Internal Server Error |

---

## Postman Collection

### Import into Postman

1. Create new Environment with variable: `base_url` = `https://localhost:5001`
2. Create new Collection "JobPortalAPI"
3. Add requests from examples above
4. Use `{{base_url}}` in URLs
5. Use `{{token}}` for Authorization headers
6. Save token from login response to environment variable

### Sample Tests in Postman

```javascript
// In Tests tab
if (pm.response.code === 201 || pm.response.code === 200) {
    var jsonData = pm.response.json();
    pm.environment.set("token", jsonData.token);
    pm.environment.set("userId", jsonData.userId);
}
```

---

## Rate Limiting (Future Enhancement)

Current API has no rate limiting. For production, consider implementing:
- IP-based rate limiting
- User-based rate limiting
- Sliding window algorithm

---

## CORS Policy

Current CORS allows all origins. For production, restrict to:
```csharp
policy.WithOrigins("https://yourdomain.com")
    .AllowAnyMethod()
    .AllowAnyHeader();
```

---

## Debugging Tips

1. **Check Token Expiration**: Tokens expire after 24 hours
2. **Verify Role**: Ensure user has correct role for endpoint
3. **Check Timestamps**: Job approval status affects visibility
4. **Validate Input**: Check all required fields are provided
5. **Use Swagger UI**: Visual testing at `/swagger`

---

## Performance Testing

Test pagination performance:
```bash
curl "https://localhost:5001/api/jobs?pageNumber=1&pageSize=100"
curl "https://localhost:5001/api/jobs?pageNumber=10&pageSize=100"
```

---

## Security Testing

1. **SQL Injection**: Try special characters in search
2. **Authentication**: Test without token
3. **Authorization**: Try accessing endpoints with wrong role
4. **Token Tampering**: Modify token and test
5. **CORS**: Test from different origins
