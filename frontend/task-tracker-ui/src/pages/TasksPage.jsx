// =============================================================================
// TasksPage.jsx — Task list with filters, pagination, and CRUD
// =============================================================================
import { useState, useEffect, useCallback } from 'react';
import { taskApi, employeeApi } from '../services/api';
import { Loading, ErrorMessage, EmptyState, Pagination } from '../components/Shared';
import TaskForm from '../components/TaskForm';

const STATUS_OPTIONS = ['', 'NotStarted', 'InProgress', 'Completed', 'Overdue'];
const PRIORITY_OPTIONS = ['', 'Low', 'Medium', 'High', 'Critical'];

export default function TasksPage({ addToast }) {
  const [tasks, setTasks] = useState([]);
  const [pagination, setPagination] = useState(null);
  const [employees, setEmployees] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Filters state
  const [filters, setFilters] = useState({
    search: '', status: '', priority: '', employeeId: '',
    page: 1, pageSize: 15, sortBy: 'createdAt', sortOrder: 'desc',
  });

  // Modal state
  const [showForm, setShowForm] = useState(false);
  const [editingTask, setEditingTask] = useState(null);

  const loadTasks = useCallback(async () => {
    setLoading(true);
    try {
      // Clean up empty filter values before sending to API
      const params = {};
      Object.entries(filters).forEach(([key, val]) => {
        if (val !== '' && val !== null) params[key] = val;
      });
      const res = await taskApi.getAll(params);
      setTasks(res.data || []);
      setPagination(res.pagination);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }, [filters]);

  useEffect(() => {
    loadTasks();
  }, [loadTasks]);

  // Load employees for filter dropdown and task form
  useEffect(() => {
    employeeApi.getAll({ pageSize: 100 }).then((res) => {
      setEmployees(res.data || []);
    }).catch(() => {});
  }, []);

  function handleFilterChange(key, value) {
    setFilters((prev) => ({ ...prev, [key]: value, page: 1 }));
  }

  function handleSort(column) {
    setFilters((prev) => ({
      ...prev,
      sortBy: column,
      sortOrder: prev.sortBy === column && prev.sortOrder === 'asc' ? 'desc' : 'asc',
    }));
  }

  async function handleStatusChange(taskId, newStatus) {
    try {
      await taskApi.updateStatus(taskId, newStatus);
      addToast?.(`Task status updated to ${newStatus}`, 'success');
      loadTasks();
    } catch (err) {
      addToast?.(err.message, 'error');
    }
  }

  async function handleDelete(taskId) {
    if (!confirm('Are you sure you want to delete this task?')) return;
    try {
      await taskApi.delete(taskId);
      addToast?.('Task deleted successfully', 'success');
      loadTasks();
    } catch (err) {
      addToast?.(err.message, 'error');
    }
  }

  function handleFormSuccess() {
    setShowForm(false);
    setEditingTask(null);
    loadTasks();
  }

  const sortIcon = (col) => {
    if (filters.sortBy !== col) return ' ↕';
    return filters.sortOrder === 'asc' ? ' ↑' : ' ↓';
  };

  return (
    <div className="slide-up">
      <div className="page-header">
        <div>
          <h2>Tasks</h2>
          <p className="subtitle">Manage and track all tasks</p>
        </div>
        <button className="btn btn-primary" onClick={() => { setEditingTask(null); setShowForm(true); }}>
          ＋ New Task
        </button>
      </div>

      {/* Filters */}
      <div className="filters-bar">
        <input
          type="text"
          className="form-control search-input"
          placeholder="🔍  Search tasks..."
          value={filters.search}
          onChange={(e) => handleFilterChange('search', e.target.value)}
        />
        <select className="form-control filter-select" value={filters.status} onChange={(e) => handleFilterChange('status', e.target.value)}>
          <option value="">All Statuses</option>
          {STATUS_OPTIONS.filter(Boolean).map((s) => <option key={s} value={s}>{s}</option>)}
        </select>
        <select className="form-control filter-select" value={filters.priority} onChange={(e) => handleFilterChange('priority', e.target.value)}>
          <option value="">All Priorities</option>
          {PRIORITY_OPTIONS.filter(Boolean).map((p) => <option key={p} value={p}>{p}</option>)}
        </select>
        <select className="form-control filter-select" value={filters.employeeId} onChange={(e) => handleFilterChange('employeeId', e.target.value)}>
          <option value="">All Employees</option>
          {employees.map((emp) => <option key={emp.id} value={emp.id}>{emp.firstName} {emp.lastName}</option>)}
        </select>
      </div>

      {/* Table */}
      {loading ? (
        <Loading />
      ) : error ? (
        <ErrorMessage message={error} onRetry={loadTasks} />
      ) : tasks.length === 0 ? (
        <div className="card"><EmptyState icon="📋" message="No tasks found. Try adjusting your filters." /></div>
      ) : (
        <div className="card">
          <table className="data-table">
            <thead>
              <tr>
                <th onClick={() => handleSort('title')} className={filters.sortBy === 'title' ? 'sorted' : ''}>
                  Title{sortIcon('title')}
                </th>
                <th onClick={() => handleSort('priority')} className={filters.sortBy === 'priority' ? 'sorted' : ''}>
                  Priority{sortIcon('priority')}
                </th>
                <th onClick={() => handleSort('status')} className={filters.sortBy === 'status' ? 'sorted' : ''}>
                  Status{sortIcon('status')}
                </th>
                <th>Assigned To</th>
                <th onClick={() => handleSort('dueDate')} className={filters.sortBy === 'dueDate' ? 'sorted' : ''}>
                  Due Date{sortIcon('dueDate')}
                </th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {tasks.map((task) => (
                <tr key={task.id}>
                  <td>
                    <div style={{ fontWeight: 500 }}>{task.title}</div>
                    {task.description && (
                      <div style={{ fontSize: 'var(--font-size-xs)', color: 'var(--text-muted)', marginTop: 2, maxWidth: 300, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
                        {task.description}
                      </div>
                    )}
                  </td>
                  <td><span className={`badge priority-${task.priority?.toLowerCase()}`}>{task.priority}</span></td>
                  <td>
                    <select
                      className="form-control"
                      value={task.status}
                      onChange={(e) => handleStatusChange(task.id, e.target.value)}
                      style={{ padding: '4px 28px 4px 8px', fontSize: 'var(--font-size-xs)', width: 'auto', minWidth: 120 }}
                    >
                      {STATUS_OPTIONS.filter(Boolean).map((s) => <option key={s} value={s}>{s}</option>)}
                    </select>
                  </td>
                  <td style={{ color: 'var(--text-secondary)' }}>{task.assignedToEmployeeName}</td>
                  <td>
                    <span style={{ color: task.isOverdue ? 'var(--accent-red)' : 'var(--text-secondary)', fontWeight: task.isOverdue ? 600 : 400 }}>
                      {new Date(task.dueDate).toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' })}
                      {task.isOverdue && ' ⚠️'}
                    </span>
                  </td>
                  <td>
                    <div style={{ display: 'flex', gap: 'var(--space-sm)' }}>
                      <button className="btn btn-secondary btn-sm" onClick={() => { setEditingTask(task); setShowForm(true); }}>✏️</button>
                      <button className="btn btn-danger btn-sm" onClick={() => handleDelete(task.id)}>🗑</button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
          <Pagination pagination={pagination} onPageChange={(p) => setFilters((prev) => ({ ...prev, page: p }))} />
        </div>
      )}

      {/* Task Form Modal */}
      {showForm && (
        <TaskForm
          task={editingTask}
          employees={employees}
          onClose={() => { setShowForm(false); setEditingTask(null); }}
          onSuccess={handleFormSuccess}
          addToast={addToast}
        />
      )}
    </div>
  );
}
