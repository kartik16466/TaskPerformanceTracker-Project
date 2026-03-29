// Sidebar + Layout component
import { NavLink } from 'react-router-dom';

export default function Layout({ children }) {
  return (
    <div className="app-layout">
      <aside className="sidebar">
        <div className="sidebar-brand">
          <h1>⚡ TaskTracker</h1>
          <p>Performance Platform</p>
        </div>
        <nav className="sidebar-nav">
          <NavLink to="/" end className={({ isActive }) => `sidebar-link ${isActive ? 'active' : ''}`}>
            <span className="icon">📊</span> Dashboard
          </NavLink>
          <NavLink to="/tasks" className={({ isActive }) => `sidebar-link ${isActive ? 'active' : ''}`}>
            <span className="icon">📋</span> Tasks
          </NavLink>
          <NavLink to="/employees" className={({ isActive }) => `sidebar-link ${isActive ? 'active' : ''}`}>
            <span className="icon">👥</span> Employees
          </NavLink>
          <NavLink to="/performance" className={({ isActive }) => `sidebar-link ${isActive ? 'active' : ''}`}>
            <span className="icon">🏆</span> Performance
          </NavLink>
        </nav>
        <div style={{ padding: '0 var(--space-lg)', marginTop: 'auto' }}>
          <div style={{ padding: 'var(--space-md)', background: 'var(--bg-tertiary)', borderRadius: 'var(--radius-md)', fontSize: 'var(--font-size-xs)', color: 'var(--text-muted)' }}>
            <strong style={{ color: 'var(--text-secondary)' }}>v1.0.0</strong>
            <br />Internal Tool
          </div>
        </div>
      </aside>
      <main className="main-content fade-in">
        {children}
      </main>
    </div>
  );
}
