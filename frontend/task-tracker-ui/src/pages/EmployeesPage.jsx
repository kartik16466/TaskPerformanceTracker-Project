// =============================================================================
// EmployeesPage.jsx — Employee list + inline management
// =============================================================================
import { useState, useEffect, useCallback } from 'react';
import { employeeApi, departmentApi } from '../services/api';
import { Loading, ErrorMessage, EmptyState, Pagination } from '../components/Shared';

export default function EmployeesPage({ addToast }) {
  const [employees, setEmployees] = useState([]);
  const [departments, setDepartments] = useState([]);
  const [pagination, setPagination] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [filters, setFilters] = useState({ search: '', page: 1, pageSize: 15, sortBy: 'firstName', sortOrder: 'asc' });

  // Form state
  const [showForm, setShowForm] = useState(false);
  const [editingEmp, setEditingEmp] = useState(null);
  const [formData, setFormData] = useState({ firstName: '', lastName: '', email: '', departmentId: '' });
  const [formErrors, setFormErrors] = useState({});
  const [submitting, setSubmitting] = useState(false);

  const loadEmployees = useCallback(async () => {
    setLoading(true);
    try {
      const params = {};
      Object.entries(filters).forEach(([k, v]) => { if (v !== '') params[k] = v; });
      const res = await employeeApi.getAll(params);
      setEmployees(res.data || []);
      setPagination(res.pagination);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }, [filters]);

  useEffect(() => { loadEmployees(); }, [loadEmployees]);
  useEffect(() => {
    departmentApi.getAll().then((r) => setDepartments(r.data || [])).catch(() => {});
  }, []);

  function openForm(emp = null) {
    setEditingEmp(emp);
    setFormData(emp ? { firstName: emp.firstName, lastName: emp.lastName, email: emp.email, departmentId: emp.departmentId } : { firstName: '', lastName: '', email: '', departmentId: '' });
    setFormErrors({});
    setShowForm(true);
  }

  function validate() {
    const errs = {};
    if (!formData.firstName.trim()) errs.firstName = 'Required';
    if (!formData.lastName.trim()) errs.lastName = 'Required';
    if (!formData.email.trim()) errs.email = 'Required';
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.email)) errs.email = 'Invalid email';
    if (!formData.departmentId) errs.departmentId = 'Required';
    setFormErrors(errs);
    return Object.keys(errs).length === 0;
  }

  async function handleSubmit(e) {
    e.preventDefault();
    if (!validate()) return;
    setSubmitting(true);
    try {
      const payload = { ...formData, departmentId: Number(formData.departmentId) };
      if (editingEmp) {
        await employeeApi.update(editingEmp.id, payload);
        addToast?.('Employee updated', 'success');
      } else {
        await employeeApi.create(payload);
        addToast?.('Employee added', 'success');
      }
      setShowForm(false);
      loadEmployees();
    } catch (err) {
      addToast?.(err.message, 'error');
    } finally {
      setSubmitting(false);
    }
  }

  async function handleDeactivate(id) {
    if (!confirm('Deactivate this employee?')) return;
    try {
      await employeeApi.delete(id);
      addToast?.('Employee deactivated', 'success');
      loadEmployees();
    } catch (err) {
      addToast?.(err.message, 'error');
    }
  }

  return (
    <div className="slide-up">
      <div className="page-header">
        <div>
          <h2>Employees</h2>
          <p className="subtitle">Manage team members</p>
        </div>
        <button className="btn btn-primary" onClick={() => openForm()}>＋ Add Employee</button>
      </div>

      {/* Search */}
      <div className="filters-bar">
        <input
          type="text" className="form-control search-input" placeholder="🔍  Search employees..."
          value={filters.search} onChange={(e) => setFilters((p) => ({ ...p, search: e.target.value, page: 1 }))}
        />
      </div>

      {loading ? <Loading /> : error ? <ErrorMessage message={error} onRetry={loadEmployees} /> : employees.length === 0 ? (
        <div className="card"><EmptyState icon="👥" message="No employees found." /></div>
      ) : (
        <div className="card">
          <table className="data-table">
            <thead>
              <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Department</th>
                <th>Joined</th>
                <th>Status</th>
                <th>Tasks</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {employees.map((emp) => (
                <tr key={emp.id}>
                  <td style={{ fontWeight: 500 }}>{emp.firstName} {emp.lastName}</td>
                  <td style={{ color: 'var(--text-secondary)' }}>{emp.email}</td>
                  <td>{emp.departmentName}</td>
                  <td style={{ color: 'var(--text-secondary)' }}>
                    {new Date(emp.dateOfJoining).toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' })}
                  </td>
                  <td><span className={`badge ${emp.isActive ? 'active' : 'inactive'}`}>{emp.isActive ? 'Active' : 'Inactive'}</span></td>
                  <td>{emp.taskCount ?? '—'}</td>
                  <td>
                    <div style={{ display: 'flex', gap: 'var(--space-sm)' }}>
                      <button className="btn btn-secondary btn-sm" onClick={() => openForm(emp)}>✏️</button>
                      {emp.isActive && <button className="btn btn-danger btn-sm" onClick={() => handleDeactivate(emp.id)}>🚫</button>}
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
          <Pagination pagination={pagination} onPageChange={(p) => setFilters((prev) => ({ ...prev, page: p }))} />
        </div>
      )}

      {/* Employee Form Modal */}
      {showForm && (
        <div className="modal-overlay" onClick={() => setShowForm(false)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h3>{editingEmp ? '✏️ Edit Employee' : '👤 New Employee'}</h3>
              <button className="modal-close" onClick={() => setShowForm(false)}>×</button>
            </div>
            <form onSubmit={handleSubmit}>
              <div className="modal-body">
                <div className="form-row">
                  <div className="form-group">
                    <label>First Name <span className="required">*</span></label>
                    <input type="text" className="form-control" value={formData.firstName} onChange={(e) => setFormData((p) => ({ ...p, firstName: e.target.value }))} />
                    {formErrors.firstName && <div className="form-error">{formErrors.firstName}</div>}
                  </div>
                  <div className="form-group">
                    <label>Last Name <span className="required">*</span></label>
                    <input type="text" className="form-control" value={formData.lastName} onChange={(e) => setFormData((p) => ({ ...p, lastName: e.target.value }))} />
                    {formErrors.lastName && <div className="form-error">{formErrors.lastName}</div>}
                  </div>
                </div>
                <div className="form-group">
                  <label>Email <span className="required">*</span></label>
                  <input type="email" className="form-control" value={formData.email} onChange={(e) => setFormData((p) => ({ ...p, email: e.target.value }))} />
                  {formErrors.email && <div className="form-error">{formErrors.email}</div>}
                </div>
                <div className="form-group">
                  <label>Department <span className="required">*</span></label>
                  <select className="form-control" value={formData.departmentId} onChange={(e) => setFormData((p) => ({ ...p, departmentId: e.target.value }))}>
                    <option value="">Select department...</option>
                    {departments.map((d) => <option key={d.id} value={d.id}>{d.name}</option>)}
                  </select>
                  {formErrors.departmentId && <div className="form-error">{formErrors.departmentId}</div>}
                </div>
              </div>
              <div className="modal-footer">
                <button type="button" className="btn btn-secondary" onClick={() => setShowForm(false)}>Cancel</button>
                <button type="submit" className="btn btn-primary" disabled={submitting}>
                  {submitting ? 'Saving...' : editingEmp ? 'Update' : 'Add Employee'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
