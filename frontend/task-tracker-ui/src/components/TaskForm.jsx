// =============================================================================
// TaskForm.jsx — Create/Edit task modal form
// =============================================================================
import { useState } from 'react';
import { taskApi } from '../services/api';

const PRIORITIES = ['Low', 'Medium', 'High', 'Critical'];

export default function TaskForm({ task, employees, onClose, onSuccess, addToast }) {
  const isEditing = !!task;
  const [formData, setFormData] = useState({
    title: task?.title || '',
    description: task?.description || '',
    priority: task?.priority || 'Medium',
    status: task?.status || 'NotStarted',
    dueDate: task?.dueDate ? task.dueDate.split('T')[0] : '',
    assignedToEmployeeId: task?.assignedToEmployeeId || '',
  });
  const [errors, setErrors] = useState({});
  const [submitting, setSubmitting] = useState(false);

  function validate() {
    const errs = {};
    if (!formData.title.trim()) errs.title = 'Title is required';
    if (!formData.dueDate) errs.dueDate = 'Due date is required';
    if (!formData.assignedToEmployeeId) errs.assignedToEmployeeId = 'Assignee is required';
    setErrors(errs);
    return Object.keys(errs).length === 0;
  }

  async function handleSubmit(e) {
    e.preventDefault();
    if (!validate()) return;

    setSubmitting(true);
    try {
      const payload = {
        ...formData,
        assignedToEmployeeId: Number(formData.assignedToEmployeeId),
        dueDate: new Date(formData.dueDate).toISOString(),
      };

      if (isEditing) {
        await taskApi.update(task.id, payload);
        addToast?.('Task updated successfully', 'success');
      } else {
        await taskApi.create(payload);
        addToast?.('Task created successfully', 'success');
      }
      onSuccess();
    } catch (err) {
      addToast?.(err.message, 'error');
    } finally {
      setSubmitting(false);
    }
  }

  function handleChange(field, value) {
    setFormData((prev) => ({ ...prev, [field]: value }));
    if (errors[field]) setErrors((prev) => ({ ...prev, [field]: null }));
  }

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h3>{isEditing ? '✏️ Edit Task' : '📋 New Task'}</h3>
          <button className="modal-close" onClick={onClose}>×</button>
        </div>
        <form onSubmit={handleSubmit}>
          <div className="modal-body">
            <div className="form-group">
              <label>Title <span className="required">*</span></label>
              <input
                type="text" className="form-control" placeholder="Enter task title"
                value={formData.title} onChange={(e) => handleChange('title', e.target.value)}
              />
              {errors.title && <div className="form-error">{errors.title}</div>}
            </div>

            <div className="form-group">
              <label>Description</label>
              <textarea
                className="form-control" placeholder="Describe the task..."
                value={formData.description} onChange={(e) => handleChange('description', e.target.value)}
              />
            </div>

            <div className="form-row">
              <div className="form-group">
                <label>Priority</label>
                <select className="form-control" value={formData.priority} onChange={(e) => handleChange('priority', e.target.value)}>
                  {PRIORITIES.map((p) => <option key={p} value={p}>{p}</option>)}
                </select>
              </div>
              <div className="form-group">
                <label>Due Date <span className="required">*</span></label>
                <input
                  type="date" className="form-control"
                  value={formData.dueDate} onChange={(e) => handleChange('dueDate', e.target.value)}
                />
                {errors.dueDate && <div className="form-error">{errors.dueDate}</div>}
              </div>
            </div>

            <div className="form-group">
              <label>Assign To <span className="required">*</span></label>
              <select className="form-control" value={formData.assignedToEmployeeId} onChange={(e) => handleChange('assignedToEmployeeId', e.target.value)}>
                <option value="">Select an employee...</option>
                {employees.map((emp) => (
                  <option key={emp.id} value={emp.id}>{emp.firstName} {emp.lastName} — {emp.departmentName}</option>
                ))}
              </select>
              {errors.assignedToEmployeeId && <div className="form-error">{errors.assignedToEmployeeId}</div>}
            </div>
          </div>
          <div className="modal-footer">
            <button type="button" className="btn btn-secondary" onClick={onClose}>Cancel</button>
            <button type="submit" className="btn btn-primary" disabled={submitting}>
              {submitting ? 'Saving...' : isEditing ? 'Update Task' : 'Create Task'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
