// =============================================================================
// App.jsx — Root component with routing and global state
// =============================================================================
// 💡 WHY THIS FILE MATTERS:
// App.jsx is the "conductor" of your React application. It:
//   1. Sets up client-side routing (React Router)
//   2. Wraps pages in the Layout (sidebar + main content)
//   3. Manages global state (toast notifications)
// =============================================================================
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Layout from './components/Layout';
import { ToastContainer } from './components/Shared';
import { useToast } from './hooks/useApi';
import DashboardPage from './pages/DashboardPage';
import TasksPage from './pages/TasksPage';
import EmployeesPage from './pages/EmployeesPage';
import PerformancePage from './pages/PerformancePage';

export default function App() {
  const { toasts, addToast, removeToast } = useToast();

  return (
    <BrowserRouter>
      <Layout>
        <Routes>
          <Route path="/" element={<DashboardPage />} />
          <Route path="/tasks" element={<TasksPage addToast={addToast} />} />
          <Route path="/employees" element={<EmployeesPage addToast={addToast} />} />
          <Route path="/performance" element={<PerformancePage />} />
        </Routes>
      </Layout>
      <ToastContainer toasts={toasts} onRemove={removeToast} />
    </BrowserRouter>
  );
}
