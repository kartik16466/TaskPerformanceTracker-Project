# 🎨 PHASE 4 — FRONTEND (React.js) — Complete

> **What is Phase 4?** This phase builds the user-facing interface that communicates
> with our ASP.NET Core API. It uses React.js with Vite for fast development,
> Axios for HTTP requests, and React Router for navigation.

---

## ✅ Phase 4 Complete — What Was Built

### Project Structure
```
frontend/task-tracker-ui/
├── src/
│   ├── components/
│   │   ├── Layout.jsx          — Sidebar + content wrapper
│   │   ├── Shared.jsx          — Loading, Error, EmptyState, Toast, Pagination
│   │   └── TaskForm.jsx        — Modal form for create/edit tasks
│   ├── pages/
│   │   ├── DashboardPage.jsx   — Stat cards, department chart, activity feed
│   │   ├── TasksPage.jsx       — Filter/sort/paginate task list + CRUD
│   │   ├── EmployeesPage.jsx   — Employee list + add/edit/deactivate
│   │   └── PerformancePage.jsx — Leaderboard with scores and progress bars
│   ├── services/
│   │   └── api.js              — Centralized Axios service layer
│   ├── hooks/
│   │   └── useApi.js           — Custom hooks (useApi, useToast)
│   ├── App.jsx                 — Root component with React Router
│   ├── main.jsx                — Entry point
│   └── index.css               — Complete design system (600+ lines)
├── .env                         — API base URL
├── index.html                   — SEO meta tags
├── vite.config.js               — Vite configuration
└── package.json                 — Dependencies and scripts
```

### Dependencies
| Package | Version | Purpose |
|---------|---------|---------|
| react | 19.1.0 | UI library |
| react-dom | 19.1.0 | DOM rendering |
| react-router-dom | 7.13.2 | Client-side routing |
| axios | 1.14.0 | HTTP client for API calls |
| vite | 6.3.5 | Build tool and dev server |
| @vitejs/plugin-react | 4.5.2 | React support for Vite |

### Key Design Decisions

| Decision | Why |
|----------|-----|
| **Vite over CRA** | 10–20x faster HMR (Hot Module Replacement). CRA is deprecated. |
| **Centralized API service** | One file to change base URL, add auth headers, or handle errors |
| **CSS Custom Properties** | Easy theming — change `--accent-primary` and the entire app updates |
| **Dark theme** | Modern, reduces eye strain, looks premium for internal tools |
| **Emoji as icons** | Zero dependencies — no icon library needed for an internal tool |
| **Modal forms** | Keep the user on the same page — no jarring navigation for CRUD |
| **Inline status dropdown** | Quick status updates without opening a form |
| **Toast notifications** | Non-blocking feedback — user sees success/error without disruption |

### Pages Built

#### 1. Dashboard (`/`)
- 6 stat cards with hover effects and glow accents
- Department task distribution horizontal bars
- Recent activity feed with status change icons
- Loads 3 API calls in parallel with `Promise.all`

#### 2. Tasks (`/tasks`)
- Full-text search across task titles
- Filter by Status, Priority, and Employee
- Sortable columns (Title, Priority, Status, Due Date)
- Pagination with page numbers
- Inline status dropdown for quick updates (PATCH)
- Modal form for Create/Edit
- Overdue date highlighting with warning icon
- Delete with confirmation dialog

#### 3. Employees (`/employees`)
- Search by name
- Table with department, join date, active status, task count
- Create/Edit employee modal form with email validation
- Soft delete (deactivate) button
- Active/Inactive status badges

#### 4. Performance (`/performance`)
- Summary cards (Average Score, Top Performer, Total Completed)
- Ranked leaderboard table with medal emojis (🥇🥈🥉)
- Animated progress bars for On-Time Rate and Completion Rate
- Color-coded scores (green ≥80, blue ≥60, yellow ≥40, red <40)
- Performance formula tooltip in header

### How to Run
```bash
# 1. Start the backend API (from project root)
cd backend/TaskTracker.API
dotnet run --launch-profile https

# 2. Start the frontend (in a new terminal)
cd frontend/task-tracker-ui
npm install   # First time only
npm run dev

# Frontend: http://localhost:5173
# Backend:  https://localhost:5001
```

---

## ✅ Phase 4 Checklist

- [x] Vite + React project initialized
- [x] Centralized Axios service layer with interceptors
- [x] Custom hooks (useApi, useToast)
- [x] Dark theme design system with CSS custom properties
- [x] Sidebar layout with active route highlighting
- [x] Dashboard page with stats, department bars, activity feed
- [x] Tasks page with search, filters, sorting, pagination, CRUD
- [x] Task form modal with validation
- [x] Employees page with search, CRUD, soft delete
- [x] Performance leaderboard with scores and progress bars
- [x] Toast notifications for user feedback
- [x] Loading spinners and error states
- [x] Responsive design for smaller screens
- [x] All 4 pages verified working with real API data (10,015 tasks)

> 💡 **Interview Tip:** When describing the frontend, say:
> "I built a React.js SPA with component-based architecture, a centralized
> Axios service layer for API communication, custom hooks for state management,
> and a CSS design system using custom properties for consistent theming."

---

## Ready for Phase 5?

Phase 5 will add **Testing & Quality Assurance**:
- Backend unit tests with xUnit
- Integration tests for API endpoints
- Frontend component overview
- Testing patterns and best practices

**Say "Go to Phase 5" when you're ready!**
