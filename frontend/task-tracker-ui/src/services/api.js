// =============================================================================
// api.js — Centralized Axios service for ALL backend API calls
// =============================================================================
// 💡 WHY CENTRALIZE: Instead of calling axios.get() in every component,
// we create a single service that handles:
//   1. Base URL configuration
//   2. Request/response interceptors (error handling)
//   3. All API methods in one place
//
// ⚠️ COMMON MISTAKE: Scattering fetch/axios calls across components.
// This makes it impossible to change the API URL or add auth headers
// without modifying every component.
// =============================================================================
import axios from 'axios';

const API_BASE = import.meta.env.VITE_API_BASE_URL || 'https://localhost:5001/api';

// Create a configured axios instance
const api = axios.create({
  baseURL: API_BASE,
  timeout: 15000,
  headers: { 'Content-Type': 'application/json' },
});

// ---- Response Interceptor: unwrap data and handle errors ----
api.interceptors.response.use(
  (response) => response.data, // Unwrap: return data directly, not { data, status, ... }
  (error) => {
    const message =
      error.response?.data?.message ||
      error.response?.data?.title ||
      error.message ||
      'An unexpected error occurred';
    console.error('[API Error]', error.response?.status, message);
    return Promise.reject({ message, status: error.response?.status });
  }
);

// ==================== DASHBOARD ====================
export const dashboardApi = {
  getSummary: () => api.get('/dashboard/summary'),
  getDepartmentStats: () => api.get('/dashboard/department-stats'),
  getRecentActivity: () => api.get('/dashboard/recent-activity'),
};

// ==================== DEPARTMENTS ====================
export const departmentApi = {
  getAll: () => api.get('/departments'),
  getById: (id) => api.get(`/departments/${id}`),
  create: (data) => api.post('/departments', data),
  update: (id, data) => api.put(`/departments/${id}`, data),
  delete: (id) => api.delete(`/departments/${id}`),
};

// ==================== EMPLOYEES ====================
export const employeeApi = {
  getAll: (params) => api.get('/employees', { params }),
  getById: (id) => api.get(`/employees/${id}`),
  create: (data) => api.post('/employees', data),
  update: (id, data) => api.put(`/employees/${id}`, data),
  delete: (id) => api.delete(`/employees/${id}`),
  getPerformance: (id) => api.get(`/employees/${id}/performance`),
  getAllPerformance: () => api.get('/employees/performance'),
};

// ==================== TASKS ====================
export const taskApi = {
  getAll: (params) => api.get('/tasks', { params }),
  getById: (id) => api.get(`/tasks/${id}`),
  create: (data) => api.post('/tasks', data),
  update: (id, data) => api.put(`/tasks/${id}`, data),
  updateStatus: (id, status) => api.patch(`/tasks/${id}/status`, { status }),
  delete: (id) => api.delete(`/tasks/${id}`),
  getByEmployee: (empId) => api.get(`/tasks/employee/${empId}`),
  getOverdue: () => api.get('/tasks/overdue'),
};

export default api;
