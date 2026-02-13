# IT03 Backend API

Backend service for IT 03-1 / IT 03-2 / IT 03-3 approval workflow.

This project demonstrates:
- Clean folder structure (Controller / Service / Repository)
- DTO mapping
- Business rule validation
- Global exception handling
- Serilog logging
- Pagination support
- In-memory seed mock data

---

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core (InMemory)
- Serilog
- Swagger

---

## Project Structure

```
IT03Backend
 ├── Common
 ├── Controllers
 ├── Data
 ├── Dtos
 ├── Entities
 ├── Extensions
 ├── Repositories
 ├── Services
 ├── Program.cs
```

---

## Business Rules

- Status:
  - 0 = Pending
  - 1 = Approved
  - 2 = Rejected
- Only documents with `Pending` status can be processed.
- Approve and Reject require a reason.
- Once processed, status cannot be changed again.

---

## API Endpoints

### Get Documents (Paginated)

```
GET /api/it03?pageNumber=1&pageSize=10
```

Response:

```json
{
  "success": true,
  "data": [...],
  "pageNumber": 1,
  "pageSize": 10,
  "totalRecords": 3
}
```

---

### Approve Document

```
POST /api/it03/{id}/approve
```

Body:

```json
{
  "reason": "Approved for business usage"
}
```

---

### Reject Document

```
POST /api/it03/{id}/reject
```

Body:

```json
{
  "reason": "Not justified"
}
```

---

## How to Run

### 1. Clone repository

```
git clone https://github.com/KD24-ENG/IT03Backend.git
cd IT03Backend
```

### 2. Restore packages

```
dotnet restore
```

### 3. Run project

```
dotnet run
```

Swagger UI:

```
https://localhost:5001/swagger
```

---

## Logging

- Console logging
- Rolling file logs under:

```
Logs/log-yyyyMMdd.txt
```

---

## Notes

This project uses in-memory database with seeded mock data.
No migration or external database is required.
