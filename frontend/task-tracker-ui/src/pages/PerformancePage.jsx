// =============================================================================
// PerformancePage.jsx — Employee performance leaderboard
// =============================================================================
import { useState, useEffect } from 'react';
import { employeeApi } from '../services/api';
import { Loading, ErrorMessage, EmptyState } from '../components/Shared';

const RANK_EMOJI = ['🥇', '🥈', '🥉'];

function getScoreColor(score) {
  if (score >= 80) return 'var(--accent-green)';
  if (score >= 60) return 'var(--accent-blue)';
  if (score >= 40) return 'var(--accent-yellow)';
  return 'var(--accent-red)';
}

function getGradient(score) {
  if (score >= 80) return 'var(--gradient-green)';
  if (score >= 60) return 'var(--gradient-blue)';
  if (score >= 40) return 'var(--gradient-yellow)';
  return 'var(--gradient-red)';
}

export default function PerformancePage() {
  const [performances, setPerformances] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    loadPerformance();
  }, []);

  async function loadPerformance() {
    setLoading(true);
    try {
      const res = await employeeApi.getAllPerformance();
      setPerformances(res.data || []);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  if (loading) return <Loading message="Calculating performance..." />;
  if (error) return <ErrorMessage message={error} onRetry={loadPerformance} />;
  if (performances.length === 0) return <EmptyState icon="🏆" message="No performance data yet" />;

  // Summary stats
  const avg = performances.length > 0
    ? (performances.reduce((sum, p) => sum + p.performanceScore, 0) / performances.length).toFixed(1)
    : 0;
  const topPerformer = performances[0];
  const totalCompleted = performances.reduce((s, p) => s + p.completed, 0);

  return (
    <div className="slide-up">
      <div className="page-header">
        <div>
          <h2>Performance</h2>
          <p className="subtitle">Employee performance leaderboard & metrics</p>
        </div>
      </div>

      {/* Summary Cards */}
      <div className="stats-grid" style={{ gridTemplateColumns: 'repeat(3, 1fr)' }}>
        <div className="stat-card cyan">
          <div className="stat-icon">📈</div>
          <div className="stat-value">{avg}</div>
          <div className="stat-label">Average Score</div>
          <div className="stat-glow" />
        </div>
        <div className="stat-card green">
          <div className="stat-icon">🏆</div>
          <div className="stat-value">{topPerformer?.employeeName?.split(' ')[0] || '—'}</div>
          <div className="stat-label">Top Performer ({topPerformer?.performanceScore})</div>
          <div className="stat-glow" />
        </div>
        <div className="stat-card purple">
          <div className="stat-icon">✅</div>
          <div className="stat-value">{totalCompleted}</div>
          <div className="stat-label">Total Completed</div>
          <div className="stat-glow" />
        </div>
      </div>

      {/* Leaderboard Table */}
      <div className="card">
        <div className="card-header">
          <h3>🏆 Leaderboard</h3>
          <span style={{ fontSize: 'var(--font-size-xs)', color: 'var(--text-muted)' }}>
            Score = Completion Rate × 0.5 + On-Time Rate × 0.3 + Base × 0.2
          </span>
        </div>
        <table className="data-table">
          <thead>
            <tr>
              <th style={{ width: 60 }}>Rank</th>
              <th>Employee</th>
              <th>Department</th>
              <th>Tasks</th>
              <th>Completed</th>
              <th>On-Time Rate</th>
              <th>Completion</th>
              <th>Score</th>
            </tr>
          </thead>
          <tbody>
            {performances.map((perf, i) => (
              <tr key={perf.employeeId}>
                <td>
                  <span className="perf-rank">
                    {i < 3 ? RANK_EMOJI[i] : `#${i + 1}`}
                  </span>
                </td>
                <td style={{ fontWeight: 600 }}>{perf.employeeName}</td>
                <td style={{ color: 'var(--text-secondary)' }}>{perf.departmentName}</td>
                <td>{perf.totalAssigned}</td>
                <td>
                  <span style={{ color: 'var(--accent-green)', fontWeight: 600 }}>{perf.completed}</span>
                  {perf.overdue > 0 && (
                    <span style={{ color: 'var(--accent-red)', marginLeft: 8, fontSize: 'var(--font-size-xs)' }}>
                      {perf.overdue} overdue
                    </span>
                  )}
                </td>
                <td>
                  <div className="perf-bar">
                    <div className="progress-bar">
                      <div
                        className="progress-fill"
                        style={{ width: `${perf.onTimeRate}%`, background: getGradient(perf.onTimeRate) }}
                      />
                    </div>
                    <span className="perf-percent">{perf.onTimeRate}%</span>
                  </div>
                </td>
                <td>
                  <div className="perf-bar">
                    <div className="progress-bar">
                      <div
                        className="progress-fill"
                        style={{ width: `${perf.completionRate}%`, background: getGradient(perf.completionRate) }}
                      />
                    </div>
                    <span className="perf-percent">{perf.completionRate}%</span>
                  </div>
                </td>
                <td>
                  <span className="perf-score" style={{ color: getScoreColor(perf.performanceScore) }}>
                    {perf.performanceScore}
                  </span>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
