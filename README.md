# Bug Management Dashboard
### Assessment Submission — Ishttaa Techcraft | Kamal

---

## Tech Stack

| Layer     | Technology                          |
|-----------|-------------------------------------|
| Backend   | ASP.NET Core (.NET 10), Clean Architecture |
| Frontend  | Angular 18 (Standalone Components)  |
| Database  | SQL Server (MSSQL)                  |
| ORM       | Entity Framework Core               |
| Logging   | Serilog (console + rolling file)    |

---

## Project Structure

```
BugManagement/
├── src/
│   ├── BugManagement.Domain/           → Entities, Enums (no dependencies)
│   ├── BugManagement.Application/      → DTOs, Interfaces, Services
│   ├── BugManagement.Infrastructure/   → EF Core, Repositories
│   └── BugManagement.API/              → Controllers, Middleware, Program.cs
└── bug-management-ui/                  → Angular 18 frontend
```

---

## Prerequisites

- .NET 10 SDK
- Node.js 20+
- Angular CLI 18  →  npm install -g @angular/cli
- SQL Server (local or Express)

---

## Backend Setup

### 1. Update Connection String
Open src/BugManagement.API/appsettings.json and update:

"DefaultConnection": "Server=localhost;Database=BugManagementDb;Trusted_Connection=True;TrustServerCertificate=True;MaxPoolSize=100;MinPoolSize=5;"

### 2. Apply Database Migration
Run from root BugManagement/ folder:

dotnet ef database update --project src/BugManagement.Infrastructure --startup-project src/BugManagement.API

### 3. Run the API
cd src/BugManagement.API
dotnet run --launch-profile https

API runs at:  https://localhost:7097
Swagger UI:   https://localhost:7097/swagger

---

## Frontend Setup

### 1. Install dependencies
cd bug-management-ui
npm install

### 2. Run Angular
ng serve

App runs at: http://localhost:4200

---

## API Endpoints

| Method | Endpoint            | Description                     |
|--------|---------------------|---------------------------------|
| GET    | /api/bugs           | Get all bugs (optional ?status) |
| GET    | /api/bugs/summary   | Dashboard status counts         |
| GET    | /api/bugs/{id}      | Get single bug                  |
| POST   | /api/bugs           | Create new bug                  |
| PUT    | /api/bugs/{id}      | Update bug                      |
| DELETE | /api/bugs/{id}      | Delete bug                      |

---

## Features Implemented

- Dashboard with live status summary cards (Total, Open, WIP, Hold, Closed, Rejected)
- Full CRUD — Create, Read, Update, Delete bugs
- Search bugs by title or reporter name
- Filter bugs by status dropdown
- Color-coded status badges
- Global exception handling middleware — consistent JSON error shape
- Structured logging with Serilog — console + daily rolling file in /logs
- DB connection pooling — MaxPoolSize=100, MinPoolSize=5
- Clean Architecture with Repository Pattern and Dependency Inversion
- Angular Reactive Forms with validation
- Global HTTP error interceptor with toast notifications

---

## Bug Status Values

| ID | Label            |
|----|------------------|
| 1  | Open             |
| 2  | Work In Progress |
| 3  | Hold             |
| 4  | Closed           |
| 5  | Rejected         |