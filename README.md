<h1 align="center">Task & Performance Tracker 🚀</h1>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet" alt=".NET 10" />
  <img src="https://img.shields.io/badge/React-19.1-61DAFB?style=for-the-badge&logo=react&logoColor=black" alt="React" />
  <img src="https://img.shields.io/badge/SQL_Server-Express-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
</p>

<p align="center">
  A full-stack, production-ready internal web tool built with <strong>ASP.NET Core REST API</strong> and <strong>React.js</strong>. Designed to manage tasks, monitor team metrics, and evaluate employee performance in real-time.
</p>

---

## 🌟 Key Features

- **📊 Comprehensive Dashboard:** Real-time statistics, departmental completion rates, and an interactive recent activity feed.
- **✅ Advanced Task Management:** Full CRUD capabilities with inline status updates, full-text search, multi-column filtering, and sorting.
- **👥 Employee Directory:** Track active/inactive employees, departments, and onboarding dates with soft-delete functionality.
- **🏆 Performance Leaderboard:** Automated scoring algorithm based on completion rates and on-time delivery, visualized with animated progress bars.
- **⚡ Highly Optimized Database:** Features 5 specialized composite/covering SQL indexes, reducing database logical reads by 98% for data-heavy endpoints.
- **🛡️ Robust Error Handling:** Centralized exception middleware and consistent `ApiResponse<T>` wrapper for seamless frontend-backend communication.

---

## 🛠️ Technology Stack

### Backend
- **Framework:** ASP.NET Core Web API (C#)
- **Database Architecture:** Entity Framework Core (Code-First) + SQL Server Express
- **Testing:** xUnit, Moq, FluentAssertions (50 automated unit & integration tests)
- **Patterns Used:** Repository Pattern, Dependency Injection, DTOs (Data Transfer Objects), AutoMapper

### Frontend
- **Framework:** React.js (v19) via Vite
- **Networking:** Axios with centralized interceptors
- **Routing:** React Router v7
- **Styling:** Custom CSS Design System (CSS Variables, Glassmorphism, Dark Theme)

---

## 📸 Screenshots

*(Add your screenshots here! Example:)*
- `Dashboard View`
- `Task Management Board`
- `Employee Leaderboard`

---

## 🚀 Getting Started

Follow these instructions to run the project locally.

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (v18 or higher)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)

### 1. Database Setup

The backend uses Entity Framework Core. By default, it looks for a local SQL Server instance (`.\SQLEXPRESS`).
If you need to change the connection string, update it in:
`backend/TaskTracker.API/appsettings.json`

### 2. Running the Backend (API)

Open a terminal and navigate to the backend API folder:
```bash
cd backend/TaskTracker.API

# Restore dependencies
dotnet restore

# Run the application (This will automatically create the DB and seed test data)
dotnet run --launch-profile https
```
*The API will be available at `https://localhost:5001`. You can view the Swagger UI at `https://localhost:5001`.*

> **Note:** If you encounter an SSL Certificate error on the frontend later, you may need to trust the local development certificate by running: `dotnet dev-certs https --trust`

### 3. Running the Frontend (UI)

Open a **new** terminal and navigate to the frontend folder:
```bash
cd frontend/task-tracker-ui

# Install dependencies
npm install

# Start the Vite development server
npm run dev
```
*The frontend will be available at `http://localhost:5173`.*

---

## 🧪 Running Tests

The project includes 50 comprehensive tests covering repositories, database interactions (via InMemory), and full API pipeline integration tests (via `WebApplicationFactory`).

To run the test suite:
```bash
cd backend/TaskTracker.Tests
dotnet test --verbosity normal
```

---

## 📂 Project Structure

```text
TaskPerformanceTracker/
├── backend/
│   ├── TaskTracker.API/          # ASP.NET Core REST API
│   │   ├── Controllers/          # API Endpoints
│   │   ├── DTOs/                 # Data Transfer Objects
│   │   ├── Middleware/           # Global Exception Handling
│   │   └── Repositories/         # Data Access Layer
│   └── TaskTracker.Tests/        # xUnit Test Suite
├── frontend/
│   └── task-tracker-ui/          # React.js SPA (Vite)
│       ├── src/components/       # Reusable UI elements
│       ├── src/pages/            # Dashboard, Tasks, Employees, Performance
│       └── src/services/         # Centralized Axios API setup
└── database/
    └── scripts/                  # SQL Optimization & Benchmark scripts
```

---

## 📄 License
This project is for educational and portfolio purposes. Feel free to use the code as inspiration!
