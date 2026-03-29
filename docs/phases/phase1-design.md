# 📐 PHASE 1 — DESIGN (SDLC: Design Stage)

> **What is the Design stage?** Before writing a single line of code, professional teams 
> spend time understanding *what* to build, *who* will use it, and *how* the pieces fit 
> together. This prevents costly rewrites later. In a 6-week internship, this phase 
> typically takes 3–5 days.

---

## 1. Requirements Gathering

### 1.1 What Does This Tool Do?

The **Employee Task & Performance Tracker** is an internal web application used by 
a company to:

- **Assign tasks** to employees with priorities, deadlines, and descriptions
- **Track task progress** (Not Started → In Progress → Completed → Overdue)
- **Measure employee performance** based on task completion rates, on-time delivery, 
  and average completion time
- **Generate a dashboard** showing team-wide metrics at a glance
- **Enable managers** to filter, sort, and drill down into data-heavy views

### 1.2 Who Uses It? (User Personas)

| Persona | Role | What They Do |
|---------|------|-------------|
| **Admin / Manager** | Full access | Creates employees, assigns tasks, views all performance data, manages the system |
| **Employee** | Limited access | Views their own tasks, updates task status, sees their own performance metrics |

### 1.3 Functional Requirements

> 💡 **Why we do this:** Functional requirements define *what* the system must do. 
> Every feature you build should trace back to a requirement. This prevents "scope creep" 
> (building things nobody asked for).

| ID | Requirement | Priority |
|----|------------|----------|
| FR-01 | Admin can create, read, update, delete employees | Must Have |
| FR-02 | Admin can create, read, update, delete tasks | Must Have |
| FR-03 | Admin can assign tasks to employees with priority and due date | Must Have |
| FR-04 | Employee can view their assigned tasks | Must Have |
| FR-05 | Employee can update task status (Not Started → In Progress → Completed) | Must Have |
| FR-06 | System auto-marks overdue tasks past their due date | Must Have |
| FR-07 | Dashboard shows: total tasks, completed, in progress, overdue, completion rate | Must Have |
| FR-08 | Performance view shows per-employee metrics (tasks done, on-time %, avg time) | Must Have |
| FR-09 | Task list supports filtering by status, priority, employee, and date range | Must Have |
| FR-10 | Task list supports sorting by any column | Should Have |
| FR-11 | Data-heavy endpoints support pagination (page size configurable) | Should Have |
| FR-12 | JWT-based login with role-based access (Admin vs Employee) | Should Have |
| FR-13 | Real-time task status updates via SignalR | Nice to Have |
| FR-14 | Audit log for task changes | Nice to Have |

### 1.4 Non-Functional Requirements

| ID | Requirement | Target |
|----|------------|--------|
| NFR-01 | API response time for data-heavy endpoints | < 200ms (after optimization) |
| NFR-02 | Support concurrent users | At least 50 |
| NFR-03 | Frontend initial load time | < 3 seconds |
| NFR-04 | Database query optimization | ~30% faster than naive queries |
| NFR-05 | Error handling | Consistent JSON error responses, no stack traces in production |

> ⚠️ **Common Mistake:** Beginners skip non-functional requirements entirely. 
> In interviews, mentioning that you optimized for NFR-01 and NFR-04 is what makes 
> your experience stand out — it shows you think beyond "it works."

---

## 2. System Architecture

### 2.1 Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                        CLIENT (Browser)                         │
│                                                                 │
│  ┌───────────────────────────────────────────────────────────┐  │
│  │                   React.js Frontend                       │  │
│  │  ┌─────────┐ ┌──────────┐ ┌──────────┐ ┌─────────────┐  │  │
│  │  │Dashboard│ │Task List │ │Task Form │ │ Performance │  │  │
│  │  │  Page   │ │  Page    │ │  Modal   │ │    View     │  │  │
│  │  └────┬────┘ └────┬─────┘ └────┬─────┘ └──────┬──────┘  │  │
│  │       │           │            │               │          │  │
│  │  ┌────▼───────────▼────────────▼───────────────▼──────┐  │  │
│  │  │              Axios HTTP Service Layer               │  │  │
│  │  │         (Centralized API calls + interceptors)      │  │  │
│  │  └────────────────────────┬───────────────────────────┘  │  │
│  └───────────────────────────┼───────────────────────────────┘  │
└──────────────────────────────┼──────────────────────────────────┘
                               │ HTTP/HTTPS (REST API)
                               │ + WebSocket (SignalR)
┌──────────────────────────────┼──────────────────────────────────┐
│                    ASP.NET Core Backend                          │
│  ┌───────────────────────────▼───────────────────────────────┐  │
│  │                    API Controllers                        │  │
│  │  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌────────────┐  │  │
│  │  │ Employee │ │  Task    │ │Dashboard │ │    Auth     │  │  │
│  │  │Controller│ │Controller│ │Controller│ │ Controller  │  │  │
│  │  └────┬─────┘ └────┬─────┘ └────┬─────┘ └─────┬──────┘  │  │
│  └───────┼─────────────┼────────────┼─────────────┼──────────┘  │
│          │             │            │             │              │
│  ┌───────▼─────────────▼────────────▼─────────────▼──────────┐  │
│  │                  Service / Repository Layer                │  │
│  │         (Business logic + Data access abstraction)         │  │
│  └───────────────────────────┬───────────────────────────────┘  │
│                              │                                  │
│  ┌───────────────────────────▼───────────────────────────────┐  │
│  │               Entity Framework Core (ORM)                  │  │
│  │          (DbContext, LINQ queries, Migrations)             │  │
│  └───────────────────────────┬───────────────────────────────┘  │
│                              │                                  │
│  ┌───────────────────────────┐  ┌────────────────────────────┐  │
│  │  Middleware Pipeline      │  │  Cross-Cutting Concerns    │  │
│  │  • Error Handling         │  │  • JWT Authentication      │  │
│  │  • CORS                   │  │  • Serilog Logging         │  │
│  │  • Authentication         │  │  • AutoMapper (DTOs)       │  │
│  └───────────────────────────┘  └────────────────────────────┘  │
└──────────────────────────────┬──────────────────────────────────┘
                               │ ADO.NET / EF Core
                               │
┌──────────────────────────────▼──────────────────────────────────┐
│                       SQL Server Database                       │
│                                                                 │
│  ┌────────────┐ ┌────────────┐ ┌──────────────┐ ┌───────────┐ │
│  │ Employees  │ │   Tasks    │ │ Departments  │ │   Users   │ │
│  └────────────┘ └────────────┘ └──────────────┘ └───────────┘ │
│  ┌──────────────────┐ ┌────────────────────────┐               │
│  │  TaskStatusLogs  │ │  PerformanceMetrics    │               │
│  │   (Audit Trail)  │ │      (Computed)        │               │
│  └──────────────────┘ └────────────────────────┘               │
│                                                                 │
│  Indexes: IX_Tasks_EmployeeId, IX_Tasks_Status_DueDate, etc.  │
└─────────────────────────────────────────────────────────────────┘
```

### 2.2 Architecture Explained

> 💡 **Why this architecture?** This is a classic **3-tier architecture** 
> (Presentation → Business Logic → Data). It's the most common pattern for 
> internal web tools because:
> - Each layer can change independently (swap React for Angular, still works)
> - Easy to test each layer in isolation
> - Maps cleanly to team responsibilities (frontend dev, backend dev, DBA)

| Layer | Technology | Responsibility |
|-------|-----------|---------------|
| **Presentation** | React.js (SPA) | Renders UI, handles user interaction, calls API |
| **API** | ASP.NET Core Controllers | Receives HTTP requests, validates, returns JSON |
| **Business Logic** | Repository/Service classes | Data access, business rules, query optimization |
| **Data** | SQL Server + EF Core | Stores and retrieves data, indexes for performance |

### 2.3 Data Flow Example: "Employee updates a task to Completed"

```
1. Employee clicks "Mark Complete" button in React UI
2. React calls: PUT /api/tasks/42  { status: "Completed" }
3. Axios sends HTTP PUT request with JWT token in header
4. ASP.NET Core middleware checks JWT → valid → proceeds
5. TaskController.UpdateTask(42, dto) is called
6. Controller calls _taskRepository.UpdateAsync(task)
7. Repository uses EF Core to generate: UPDATE Tasks SET Status = 'Completed' WHERE Id = 42
8. EF Core also creates a TaskStatusLog entry (audit trail)
9. Controller returns 200 OK with updated task
10. React updates local state, UI re-renders instantly
11. (Phase 7) SignalR broadcasts update to all connected clients
```

---

## 3. Database Schema Design

### 3.1 Entity Relationship Diagram (ERD)

```
┌─────────────────┐       ┌──────────────────────┐       ┌─────────────────┐
│   Departments   │       │      Employees       │       │     Users       │
├─────────────────┤       ├──────────────────────┤       ├─────────────────┤
│ *Id (PK)        │──┐    │ *Id (PK)             │──┐    │ *Id (PK)        │
│  Name           │  │    │  FirstName           │  │    │  Username       │
│  Description    │  │    │  LastName            │  │    │  PasswordHash   │
│  CreatedAt      │  │    │  Email               │  │    │  Role           │
│  UpdatedAt      │  └───▶│  DepartmentId (FK)   │  │    │  EmployeeId(FK) │
└─────────────────┘       │  DateOfJoining       │  │    │  CreatedAt      │
                          │  IsActive            │  │    └────────┬────────┘
                          │  CreatedAt           │  │             │
                          │  UpdatedAt           │  │             │
                          └──────────┬───────────┘  │    (One User per
                                     │              │     Employee, optional)
                                     │              │
           ┌─────────────────────────┘              │
           │                                        │
           ▼                                        │
┌──────────────────────────┐       ┌────────────────▼────────────┐
│         Tasks            │       │     TaskStatusLogs          │
├──────────────────────────┤       ├─────────────────────────────┤
│ *Id (PK)                 │──────▶│ *Id (PK)                    │
│  Title                   │       │  TaskId (FK)                │
│  Description             │       │  OldStatus                  │
│  Priority (enum)         │       │  NewStatus                  │
│  Status (enum)           │       │  ChangedAt                  │
│  DueDate                 │       │  ChangedByUserId (FK)       │
│  AssignedToEmployeeId(FK)│       └─────────────────────────────┘
│  CreatedByUserId (FK)    │
│  CreatedAt               │
│  UpdatedAt               │
│  CompletedAt             │
└──────────────────────────┘
```

### 3.2 Table Definitions

> 💡 **Why we do this:** Writing out exact column definitions *before* coding ensures 
> you don't discover missing columns halfway through development. This is what 
> senior developers do — they design the schema on paper first.

#### Table: `Departments`
| Column | Type | Constraints | Notes |
|--------|------|------------|-------|
| Id | int | PK, Identity | Auto-increment |
| Name | nvarchar(100) | NOT NULL, UNIQUE | e.g., "Engineering", "Marketing" |
| Description | nvarchar(500) | NULL | Optional description |
| CreatedAt | datetime2 | NOT NULL, DEFAULT GETUTCDATE() | Audit field |
| UpdatedAt | datetime2 | NULL | Updated on modification |

#### Table: `Employees`
| Column | Type | Constraints | Notes |
|--------|------|------------|-------|
| Id | int | PK, Identity | Auto-increment |
| FirstName | nvarchar(50) | NOT NULL | |
| LastName | nvarchar(50) | NOT NULL | |
| Email | nvarchar(100) | NOT NULL, UNIQUE | For identification |
| DepartmentId | int | FK → Departments.Id | Every employee belongs to a department |
| DateOfJoining | date | NOT NULL | Used in performance calculations |
| IsActive | bit | NOT NULL, DEFAULT 1 | Soft delete — never hard-delete employees |
| CreatedAt | datetime2 | NOT NULL, DEFAULT GETUTCDATE() | |
| UpdatedAt | datetime2 | NULL | |

#### Table: `Tasks`
| Column | Type | Constraints | Notes |
|--------|------|------------|-------|
| Id | int | PK, Identity | |
| Title | nvarchar(200) | NOT NULL | Short task title |
| Description | nvarchar(2000) | NULL | Detailed description |
| Priority | int | NOT NULL | Enum: 0=Low, 1=Medium, 2=High, 3=Critical |
| Status | int | NOT NULL, DEFAULT 0 | Enum: 0=NotStarted, 1=InProgress, 2=Completed, 3=Overdue |
| DueDate | datetime2 | NOT NULL | When the task must be completed |
| AssignedToEmployeeId | int | FK → Employees.Id | Who should do this task |
| CreatedByUserId | int | FK → Users.Id, NULL | Who created this task (null for seeded data) |
| CreatedAt | datetime2 | NOT NULL, DEFAULT GETUTCDATE() | |
| UpdatedAt | datetime2 | NULL | |
| CompletedAt | datetime2 | NULL | Set when Status changes to Completed |

#### Table: `Users` (for Authentication — Phase 7)
| Column | Type | Constraints | Notes |
|--------|------|------------|-------|
| Id | int | PK, Identity | |
| Username | nvarchar(50) | NOT NULL, UNIQUE | Login username |
| PasswordHash | nvarchar(256) | NOT NULL | BCrypt hashed password |
| Role | nvarchar(20) | NOT NULL | "Admin" or "Employee" |
| EmployeeId | int | FK → Employees.Id, NULL | Links user to employee profile |
| CreatedAt | datetime2 | NOT NULL, DEFAULT GETUTCDATE() | |

#### Table: `TaskStatusLogs` (Audit Trail)
| Column | Type | Constraints | Notes |
|--------|------|------------|-------|
| Id | int | PK, Identity | |
| TaskId | int | FK → Tasks.Id | Which task changed |
| OldStatus | int | NOT NULL | Previous status value |
| NewStatus | int | NOT NULL | New status value |
| ChangedAt | datetime2 | NOT NULL, DEFAULT GETUTCDATE() | When it changed |
| ChangedByUserId | int | FK → Users.Id, NULL | Who changed it |

### 3.3 Indexes

> 💡 **Why we do this:** Indexes are like a book's index — they let SQL Server find 
> rows without reading every single row (called a "full table scan"). Without proper 
> indexes, queries on 10,000+ rows become painfully slow. This is where the ~30% 
> performance improvement comes from.

| Index Name | Table | Columns | Type | Why |
|-----------|-------|---------|------|-----|
| `IX_Tasks_AssignedToEmployeeId` | Tasks | AssignedToEmployeeId | Non-clustered | Fast lookup: "Get all tasks for employee X" |
| `IX_Tasks_Status` | Tasks | Status | Non-clustered | Fast filtering: "Get all overdue tasks" |
| `IX_Tasks_Status_DueDate` | Tasks | Status, DueDate | Composite | Optimizes: "Get overdue tasks sorted by due date" |
| `IX_Tasks_AssignedTo_Status` | Tasks | AssignedToEmployeeId, Status | Composite | Optimizes: "Get in-progress tasks for employee X" |
| `IX_Tasks_DueDate` | Tasks | DueDate | Non-clustered | Fast date range queries |
| `IX_Employees_DepartmentId` | Employees | DepartmentId | Non-clustered | Fast lookup: "Get all employees in department Y" |
| `IX_Employees_IsActive` | Employees | IsActive | Non-clustered (filtered) | Optimizes: "Get only active employees" |
| `IX_TaskStatusLogs_TaskId` | TaskStatusLogs | TaskId | Non-clustered | Fast audit trail lookup per task |
| `UQ_Employees_Email` | Employees | Email | Unique | Enforces unique emails |
| `UQ_Users_Username` | Users | Username | Unique | Enforces unique usernames |

#### Index Creation Scripts (Preview — detailed in Phase 3)

```sql
-- Composite index for the most common query pattern:
-- "Show me all tasks for employee X with status Y"
-- This covers BOTH single-column lookups AND the combined filter
CREATE NONCLUSTERED INDEX IX_Tasks_AssignedTo_Status
ON Tasks (AssignedToEmployeeId, Status)
INCLUDE (Title, Priority, DueDate, CompletedAt);
-- INCLUDE adds columns to the leaf level of the index,
-- meaning SQL Server can answer the query FROM THE INDEX ALONE
-- without going back to the main table (called a "covering index")

-- Composite index for dashboard queries:
-- "Count tasks by status where due date is in the past"
CREATE NONCLUSTERED INDEX IX_Tasks_Status_DueDate
ON Tasks (Status, DueDate)
INCLUDE (AssignedToEmployeeId);
```

> ⚠️ **Common Mistake:** Beginners add indexes to every column. This is wrong because:
> 1. Each index slows down INSERT/UPDATE/DELETE operations (the index must be updated too)
> 2. Indexes use disk space
> 3. Only add indexes for columns that appear in WHERE, JOIN, or ORDER BY clauses
> 
> Rule of thumb: Index columns you *search* by, not columns you *display*.

---

## 4. API Endpoint Design

### 4.1 Base URL
```
Development: https://localhost:5001/api
Production:  https://your-domain.com/api
```

### 4.2 Employee Endpoints

| Method | Endpoint | Purpose | Auth | Response |
|--------|----------|---------|------|----------|
| GET | `/api/employees` | Get all employees (paginated) | Admin | 200: `PagedResult<EmployeeDto>` |
| GET | `/api/employees/{id}` | Get employee by ID | Admin, Self | 200: `EmployeeDto` / 404 |
| POST | `/api/employees` | Create new employee | Admin | 201: `EmployeeDto` |
| PUT | `/api/employees/{id}` | Update employee | Admin | 200: `EmployeeDto` / 404 |
| DELETE | `/api/employees/{id}` | Soft-delete employee | Admin | 204 / 404 |
| GET | `/api/employees/{id}/performance` | Get performance metrics | Admin, Self | 200: `PerformanceDto` |

### 4.3 Task Endpoints

| Method | Endpoint | Purpose | Auth | Response |
|--------|----------|---------|------|----------|
| GET | `/api/tasks` | Get all tasks (paginated, filterable) | Admin | 200: `PagedResult<TaskDto>` |
| GET | `/api/tasks/{id}` | Get task by ID | Admin, Assigned | 200: `TaskDto` / 404 |
| POST | `/api/tasks` | Create new task | Admin | 201: `TaskDto` |
| PUT | `/api/tasks/{id}` | Update task details | Admin | 200: `TaskDto` / 404 |
| PATCH | `/api/tasks/{id}/status` | Update task status only | Admin, Assigned | 200: `TaskDto` / 404 |
| DELETE | `/api/tasks/{id}` | Delete task | Admin | 204 / 404 |
| GET | `/api/tasks/employee/{employeeId}` | Get tasks for an employee | Admin, Self | 200: `TaskDto[]` |
| GET | `/api/tasks/overdue` | Get all overdue tasks | Admin | 200: `TaskDto[]` |

### 4.4 Dashboard Endpoints

| Method | Endpoint | Purpose | Auth | Response |
|--------|----------|---------|------|----------|
| GET | `/api/dashboard/summary` | Get overall task statistics | Admin | 200: `DashboardSummaryDto` |
| GET | `/api/dashboard/department-stats` | Stats grouped by department | Admin | 200: `DepartmentStatsDto[]` |
| GET | `/api/dashboard/recent-activity` | Last 10 task status changes | Admin | 200: `ActivityDto[]` |

### 4.5 Department Endpoints

| Method | Endpoint | Purpose | Auth | Response |
|--------|----------|---------|------|----------|
| GET | `/api/departments` | Get all departments | Any | 200: `DepartmentDto[]` |
| POST | `/api/departments` | Create department | Admin | 201: `DepartmentDto` |
| PUT | `/api/departments/{id}` | Update department | Admin | 200: `DepartmentDto` / 404 |

### 4.6 Authentication Endpoints (Phase 7)

| Method | Endpoint | Purpose | Auth | Response |
|--------|----------|---------|------|----------|
| POST | `/api/auth/login` | Login, get JWT token | None | 200: `{ token, role, expiresAt }` |
| POST | `/api/auth/register` | Register new user | Admin | 201: `UserDto` |
| GET | `/api/auth/me` | Get current user info | Any | 200: `UserDto` |

### 4.7 Query Parameters for Filterable Endpoints

```
GET /api/tasks?status=InProgress&priority=High&employeeId=5&page=1&pageSize=20&sortBy=dueDate&sortOrder=asc

Query Parameters:
  status      - Filter by status (NotStarted, InProgress, Completed, Overdue)
  priority    - Filter by priority (Low, Medium, High, Critical)
  employeeId  - Filter by assigned employee
  fromDate    - Filter tasks due after this date
  toDate      - Filter tasks due before this date
  search      - Search in title and description
  page        - Page number (default: 1)
  pageSize    - Items per page (default: 20, max: 100)
  sortBy      - Column to sort by (default: createdAt)
  sortOrder   - asc or desc (default: desc)
```

### 4.8 Standard API Response Formats

```json
// Success (single item)
{
  "data": { "id": 1, "title": "Fix login bug", ... },
  "success": true,
  "message": null
}

// Success (paginated list)
{
  "data": [ ... ],
  "success": true,
  "message": null,
  "pagination": {
    "currentPage": 1,
    "pageSize": 20,
    "totalCount": 156,
    "totalPages": 8,
    "hasNext": true,
    "hasPrevious": false
  }
}

// Error
{
  "data": null,
  "success": false,
  "message": "Employee with ID 99 was not found.",
  "errors": {
    "Email": ["The Email field is not a valid email address."]
  }
}
```

> 💡 **Why we do this:** A consistent API response format makes the frontend code 
> simpler — every response follows the same structure, so you can write one generic 
> handler. This is what separates junior from senior API design.

> ⚠️ **Common Mistake:** Returning different response shapes for different endpoints. 
> For example, returning raw arrays for lists but wrapped objects for single items. 
> This forces frontend devs to write special handling for each endpoint.

---

## 5. UI Wireframe Descriptions

### 5.1 Screen Map

```
┌──────────────────────────────────────────────────┐
│                    App Shell                      │
│  ┌──────────┐  ┌─────────────────────────────┐   │
│  │ Sidebar  │  │       Content Area           │   │
│  │          │  │                               │   │
│  │ • Dash   │  │  ┌──── Renders one of: ────┐ │   │
│  │ • Tasks  │  │  │                          │ │   │
│  │ • People │  │  │  1. Dashboard Page       │ │   │
│  │ • Perf   │  │  │  2. Task List Page       │ │   │
│  │          │  │  │  3. Add/Edit Task Modal  │ │   │
│  │ ──────── │  │  │  4. Employee List Page   │ │   │
│  │ • Logout │  │  │  5. Performance Page     │ │   │
│  │          │  │  │  6. Login Page           │ │   │
│  └──────────┘  │  └──────────────────────────┘ │   │
│                └─────────────────────────────────┘   │
└──────────────────────────────────────────────────────┘
```

### 5.2 Screen 1: Dashboard Page (`/dashboard`)

```
┌──────────────────────────────────────────────────────────────┐
│  📊 Dashboard                                    [Refresh ↻] │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐    │
│  │    42    │  │    18    │  │    15    │  │     9    │    │
│  │  Total   │  │Completed │  │In Progr. │  │ Overdue  │    │
│  │  Tasks   │  │   ✅     │  │   🔄     │  │   ⚠️     │    │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘    │
│                                                              │
│  ┌─────────────────────────────────────────────────────┐    │
│  │         Completion Rate by Department               │    │
│  │                                                     │    │
│  │  Engineering    ████████████████████░░░  85%        │    │
│  │  Marketing      ████████████████░░░░░░  72%        │    │
│  │  Sales          ██████████████████████░  91%        │    │
│  │  Support        ████████████░░░░░░░░░░  58%        │    │
│  └─────────────────────────────────────────────────────┘    │
│                                                              │
│  ┌─────────────────────────────────────────────────────┐    │
│  │         Recent Activity                              │    │
│  │                                                     │    │
│  │  🔄 John D. started "Fix login bug"       2 min ago │    │
│  │  ✅ Sara K. completed "Update docs"       15 min ago│    │
│  │  ⚠️ Task "Design review" is now overdue   1 hr ago  │    │
│  │  📝 New task "API refactor" assigned to Bob 2 hr ago│    │
│  └─────────────────────────────────────────────────────┘    │
└──────────────────────────────────────────────────────────────┘
```

**Key elements:**
- **4 stat cards** at the top (total, completed, in-progress, overdue)
- **Bar chart / progress bars** showing completion rate by department
- **Recent activity feed** showing the latest task status changes
- Auto-refreshes every 30 seconds (or real-time via SignalR in Phase 7)

### 5.3 Screen 2: Task List Page (`/tasks`)

```
┌──────────────────────────────────────────────────────────────┐
│  📋 Tasks                                    [+ New Task]    │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  Filters: [Status ▼] [Priority ▼] [Employee ▼] [Date Range] │
│  Search:  [🔍 Search tasks...                              ] │
│                                                              │
│  ┌────────────────────────────────────────────────────────┐  │
│  │ ☐  Title          │Assignee │Priority│ Status │Due Date│  │
│  ├────────────────────┼─────────┼────────┼────────┼────────┤  │
│  │ ☐  Fix login bug  │ John D. │ 🔴High │ 🔄 IP │ Mar 25 │  │
│  │ ☐  Update API docs│ Sara K. │ 🟡Med  │ ✅Done │ Mar 22 │  │
│  │ ☐  Design review  │ Bob M.  │ 🔴High │ ⚠️Over│ Mar 20 │  │
│  │ ☐  Unit tests     │ John D. │ 🟢Low  │ ⬜ New │ Apr 01 │  │
│  │ ☐  DB migration   │ Jane S. │ 🔴Crit │ 🔄 IP │ Mar 28 │  │
│  └────────────────────┴─────────┴────────┴────────┴────────┘  │
│                                                              │
│  Showing 1–20 of 42     [← Prev]  1  2  3  [Next →]        │
└──────────────────────────────────────────────────────────────┘
```

**Key elements:**
- **Filter bar** with dropdowns for status, priority, employee
- **Search box** for title/description search
- **Sortable columns** (click header to sort)
- **Pagination** at the bottom
- **Color-coded priority and status** badges
- Clicking a row opens the edit modal
- "New Task" button opens the create modal

### 5.4 Screen 3: Add/Edit Task Modal

```
┌──────────────────────────────────────────┐
│  📝 Create New Task              [✕]     │
├──────────────────────────────────────────┤
│                                          │
│  Title *                                 │
│  ┌──────────────────────────────────┐    │
│  │ Fix authentication timeout       │    │
│  └──────────────────────────────────┘    │
│                                          │
│  Description                             │
│  ┌──────────────────────────────────┐    │
│  │ Users are getting logged out     │    │
│  │ after 5 minutes of inactivity.  │    │
│  │ Investigate and fix the token   │    │
│  │ refresh logic.                  │    │
│  └──────────────────────────────────┘    │
│                                          │
│  Assign To *          Priority *         │
│  ┌──────────────┐    ┌──────────────┐    │
│  │ John Doe  ▼  │    │ High      ▼  │    │
│  └──────────────┘    └──────────────┘    │
│                                          │
│  Due Date *           Status             │
│  ┌──────────────┐    ┌──────────────┐    │
│  │ 2026-04-15   │    │ Not Started▼ │    │
│  └──────────────┘    └──────────────┘    │
│                                          │
│  ┌────────────┐  ┌─────────────────┐     │
│  │   Cancel   │  │   Save Task ✓   │     │
│  └────────────┘  └─────────────────┘     │
│                                          │
└──────────────────────────────────────────┘
```

**Key elements:**
- **Form validation** — Title, Assign To, Priority, Due Date are required
- **Employee dropdown** fetched from API
- **Status dropdown** — only shown in edit mode (not on create)
- **Save button** calls POST (create) or PUT (edit) based on mode

### 5.5 Screen 4: Employee List Page (`/employees`)

```
┌──────────────────────────────────────────────────────────────┐
│  👥 Employees                               [+ New Employee] │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  Search: [🔍 Search by name or email...                    ] │
│                                                              │
│  ┌─────────────────────────────────────────────────────────┐ │
│  │ Name         │ Email            │ Department │ Status   │ │
│  ├──────────────┼──────────────────┼────────────┼──────────┤ │
│  │ John Doe     │ john@company.com │ Engineering│ 🟢Active │ │
│  │ Sara Khan    │ sara@company.com │ Marketing  │ 🟢Active │ │
│  │ Bob Miller   │ bob@company.com  │ Sales      │ 🟢Active │ │
│  │ Jane Smith   │ jane@company.com │ Engineering│ 🔴Inactive││
│  └──────────────┴──────────────────┴────────────┴──────────┘ │
│                                                              │
│  Showing 1–20 of 35     [← Prev]  1  2  [Next →]           │
└──────────────────────────────────────────────────────────────┘
```

### 5.6 Screen 5: Employee Performance Page (`/performance`)

```
┌──────────────────────────────────────────────────────────────┐
│  📈 Employee Performance                                     │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  Filter: [Department ▼]  [Date Range: Last 30 days ▼]       │
│                                                              │
│  ┌──────────────────────────────────────────────────────┐    │
│  │ Employee     │Assigned│Complete│On-Time%│Avg Days│Score│   │
│  ├──────────────┼────────┼────────┼────────┼────────┼─────┤   │
│  │ 🏆 Sara Khan │   12   │   11   │  92%   │  2.3   │ 95  │   │
│  │ ⭐ John Doe  │   15   │   12   │  80%   │  3.1   │ 82  │   │
│  │    Bob Miller│   10   │    7   │  71%   │  4.5   │ 68  │   │
│  │ ⚠️ Jane Smith│    8   │    3   │  38%   │  6.2   │ 35  │   │
│  └──────────────┴────────┴────────┴────────┴────────┴─────┘   │
│                                                              │
│  ┌─────────────────────────────────────────────────────┐     │
│  │              Performance Score Formula               │     │
│  │                                                     │     │
│  │  Score = (CompletionRate × 0.5)                     │     │
│  │        + (OnTimeRate × 0.3)                         │     │
│  │        + (SpeedBonus × 0.2)                         │     │
│  │                                                     │     │
│  │  SpeedBonus = max(0, 100 - (AvgDays × 10))        │     │
│  └─────────────────────────────────────────────────────┘     │
│                                                              │
│  Click on an employee row to see their task breakdown ▶      │
└──────────────────────────────────────────────────────────────┘
```

**Key elements:**
- **Performance table** with calculated metrics
- **Score formula** displayed for transparency
- **Rankings** with trophy/star/warning icons
- **Click to drill down** into individual employee task history
- **Filter by department** and **date range**

### 5.7 Screen 6: Login Page (`/login`) — Phase 7

```
┌──────────────────────────────────────────┐
│                                          │
│        🏢 Task Tracker                   │
│        Employee Performance System       │
│                                          │
│  ┌──────────────────────────────────┐    │
│  │        Welcome Back              │    │
│  │                                  │    │
│  │  Username                        │    │
│  │  ┌──────────────────────────┐    │    │
│  │  │ john.doe                 │    │    │
│  │  └──────────────────────────┘    │    │
│  │                                  │    │
│  │  Password                        │    │
│  │  ┌──────────────────────────┐    │    │
│  │  │ ••••••••                 │    │    │
│  │  └──────────────────────────┘    │    │
│  │                                  │    │
│  │  ┌──────────────────────────┐    │    │
│  │  │       Sign In →          │    │    │
│  │  └──────────────────────────┘    │    │
│  │                                  │    │
│  └──────────────────────────────────┘    │
│                                          │
└──────────────────────────────────────────┘
```

---

## ✅ Phase 1 Complete — Checklist

Before moving to Phase 2, verify you understand:

- [x] **Requirements**: You know what the tool does and who uses it
- [x] **Architecture**: You understand the 3-tier architecture and data flow
- [x] **Database**: You can describe all 5 tables and their relationships
- [x] **Indexes**: You know *why* each index exists and what query it speeds up
- [x] **API**: You can name every endpoint, its HTTP method, and purpose
- [x] **UI**: You can visualize each screen and the user flow between them

### Key Takeaways from Phase 1

| What We Did | Why It Matters |
|------------|---------------|
| Wrote requirements before code | Prevents building wrong features |
| Designed the schema first | Prevents painful database changes later |
| Planned indexes upfront | Enables the "~30% optimization" claim |
| Designed consistent API responses | Makes frontend development predictable |
| Drew wireframes | Ensures UI meets user expectations early |

> 💡 **Interview Tip:** When discussing this project in interviews, mention that you 
> "started with requirements gathering and schema design before writing code." This 
> signals maturity and process discipline — exactly what hiring managers look for.

---

## Ready for Phase 2?

Phase 2 will build the entire ASP.NET Core backend:
- Project creation and folder structure
- Entity Framework Core setup with all models
- Database migrations
- Repository pattern implementation
- Full CRUD controllers with proper HTTP responses
- DTOs, validation, error handling, and CORS

**Say "Go to Phase 2" when you're ready!**
