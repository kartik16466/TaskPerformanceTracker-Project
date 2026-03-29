// =============================================================================
// DashboardPage.jsx — Main dashboard with stats, department chart, and activity
// =============================================================================
import { useState, useEffect } from 'react';
import { dashboardApi } from '../services/api';
import { Loading, ErrorMessage } from '../components/Shared';

export default function DashboardPage() {
  const [summary, setSummary] = useState(null);
  const [deptStats, setDeptStats] = useState([]);
  const [activity, setActivity] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    loadDashboard();
  }, []);

  async function loadDashboard() {
    setLoading(true);
    try {
      const [sumRes, deptRes, actRes] = await Promise.all([
        dashboardApi.getSummary(),
        dashboardApi.getDepartmentStats(),
        dashboardApi.getRecentActivity(),
      ]);
      setSummary(sumRes.data);
      setDeptStats(deptRes.data || []);
      setActivity(actRes.data || []);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  if (loading) return <Loading message="Loading dashboard..." />;
  if (error) return <ErrorMessage message={error} onRetry={loadDashboard} />;
  if (!summary) return null;

  const statCards = [
    { label: 'Total Tasks', value: summary.totalTasks, icon: '📋', color: 'purple' },
    { label: 'Completed', value: summary.completedTasks, icon: '✅', color: 'green' },
    { label: 'In Progress', value: summary.inProgressTasks, icon: '🔄', color: 'blue' },
    { label: 'Overdue', value: summary.overdueTasks, icon: '⚠️', color: 'red' },
    { label: 'Completion Rate', value: `${summary.completionRate}%`, icon: '📈', color: 'cyan' },
    { label: 'Active Employees', value: summary.activeEmployees, icon: '👥', color: 'yellow' },
  ];

  const maxDeptTasks = Math.max(...deptStats.map((d) => d.totalTasks || 0), 1);
  const deptColors = ['var(--accent-primary)', 'var(--accent-blue)', 'var(--accent-green)', 'var(--accent-yellow)', 'var(--accent-cyan)', 'var(--accent-red)'];

  return (
    <div className="slide-up">
      <div className="page-header">
        <div>
          <h2>Dashboard</h2>
          <p className="subtitle">Overview of tasks and team performance</p>
        </div>
      </div>

      {/* Stat Cards */}
      <div className="stats-grid">
        {statCards.map((card) => (
          <div key={card.label} className={`stat-card ${card.color}`}>
            <div className="stat-icon">{card.icon}</div>
            <div className="stat-value">{card.value}</div>
            <div className="stat-label">{card.label}</div>
            <div className="stat-glow" />
          </div>
        ))}
      </div>

      {/* Bottom Grid */}
      <div className="dashboard-grid">
        {/* Department Stats */}
        <div className="card">
          <div className="card-header">
            <h3>📊 Tasks by Department</h3>
          </div>
          <div className="card-body">
            <div className="dept-stats">
              {deptStats.map((dept, i) => (
                <div key={dept.departmentName} className="dept-stat-item">
                  <span className="dept-stat-name">{dept.departmentName}</span>
                  <div className="dept-stat-bar">
                    <div
                      className="dept-stat-fill"
                      style={{
                        width: `${((dept.totalTasks || 0) / maxDeptTasks) * 100}%`,
                        background: deptColors[i % deptColors.length],
                      }}
                    />
                  </div>
                  <span className="dept-stat-value">{dept.totalTasks || 0}</span>
                </div>
              ))}
            </div>
          </div>
        </div>

        {/* Recent Activity */}
        <div className="card">
          <div className="card-header">
            <h3>🕐 Recent Activity</h3>
          </div>
          <div className="card-body">
            {activity.length === 0 ? (
              <div className="empty-state">
                <p>No recent activity</p>
              </div>
            ) : (
              <ul className="activity-feed">
                {activity.map((item, i) => (
                  <li key={i} className="activity-item">
                    <div
                      className="activity-icon"
                      style={{
                        background:
                          item.newStatus === 'Completed'
                            ? 'var(--accent-green-light)'
                            : item.newStatus === 'Overdue'
                            ? 'var(--accent-red-light)'
                            : 'var(--accent-blue-light)',
                        color:
                          item.newStatus === 'Completed'
                            ? 'var(--accent-green)'
                            : item.newStatus === 'Overdue'
                            ? 'var(--accent-red)'
                            : 'var(--accent-blue)',
                      }}
                    >
                      {item.newStatus === 'Completed' ? '✓' : item.newStatus === 'Overdue' ? '!' : '→'}
                    </div>
                    <div className="activity-content">
                      <div className="activity-text">
                        <strong>{item.taskTitle}</strong> moved to{' '}
                        <span style={{ fontWeight: 600 }}>{item.newStatus}</span>
                      </div>
                      <div className="activity-time">
                        {new Date(item.changedAt).toLocaleDateString('en-US', {
                          month: 'short',
                          day: 'numeric',
                          hour: '2-digit',
                          minute: '2-digit',
                        })}
                      </div>
                    </div>
                  </li>
                ))}
              </ul>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
