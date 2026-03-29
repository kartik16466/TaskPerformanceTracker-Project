-- =============================================================================
-- 03_benchmark.sql — Measure actual performance difference
-- =============================================================================
USE TaskTrackerDb;
GO

PRINT '============================================';
PRINT 'BENCHMARK: BEFORE vs AFTER Index Optimization';
PRINT 'Total rows in Tasks: ' + CAST((SELECT COUNT(*) FROM Tasks) AS VARCHAR(10));
PRINT '============================================';
PRINT '';

-- ====================================================================
-- TEST 1: DROP indexes and measure WITHOUT
-- ====================================================================
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tasks_AssignedToEmployeeId' AND object_id = OBJECT_ID('Tasks'))
    DROP INDEX IX_Tasks_AssignedToEmployeeId ON Tasks;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tasks_Status' AND object_id = OBJECT_ID('Tasks'))
    DROP INDEX IX_Tasks_Status ON Tasks;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tasks_Status_DueDate' AND object_id = OBJECT_ID('Tasks'))
    DROP INDEX IX_Tasks_Status_DueDate ON Tasks;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tasks_AssignedTo_Status' AND object_id = OBJECT_ID('Tasks'))
    DROP INDEX IX_Tasks_AssignedTo_Status ON Tasks;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tasks_DueDate' AND object_id = OBJECT_ID('Tasks'))
    DROP INDEX IX_Tasks_DueDate ON Tasks;

PRINT '>>> Indexes DROPPED. Running queries WITHOUT indexes...';
PRINT '';

DBCC DROPCLEANBUFFERS WITH NO_INFOMSGS;
DBCC FREEPROCCACHE WITH NO_INFOMSGS;
GO

SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

PRINT '--- [NO INDEX] Query 1: Tasks for employee #1 with InProgress status ---';
SELECT t.Id, t.Title, t.Priority, t.[Status], t.DueDate
FROM Tasks t
WHERE t.AssignedToEmployeeId = 1 AND t.[Status] = 1
ORDER BY t.DueDate;
GO

PRINT '--- [NO INDEX] Query 2: Dashboard status counts ---';
SELECT [Status], COUNT(*) AS Cnt,
    COUNT(CASE WHEN DueDate < GETUTCDATE() AND [Status] <> 2 THEN 1 END) AS OverdueCnt
FROM Tasks GROUP BY [Status];
GO

PRINT '--- [NO INDEX] Query 3: Performance aggregation per employee ---';
SELECT e.Id, e.FirstName + '' '' + e.LastName AS Name,
    COUNT(t.Id) AS Total,
    COUNT(CASE WHEN t.[Status] = 2 THEN 1 END) AS Done
FROM Employees e
LEFT JOIN Tasks t ON t.AssignedToEmployeeId = e.Id
WHERE e.IsActive = 1
GROUP BY e.Id, e.FirstName, e.LastName
ORDER BY Done DESC;
GO

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

-- ====================================================================
-- TEST 2: CREATE indexes and measure WITH
-- ====================================================================
PRINT '';
PRINT '>>> Creating OPTIMIZED indexes...';

CREATE NONCLUSTERED INDEX IX_Tasks_AssignedToEmployeeId ON Tasks (AssignedToEmployeeId);
CREATE NONCLUSTERED INDEX IX_Tasks_Status ON Tasks ([Status]);
CREATE NONCLUSTERED INDEX IX_Tasks_Status_DueDate ON Tasks ([Status], DueDate) INCLUDE (AssignedToEmployeeId);
CREATE NONCLUSTERED INDEX IX_Tasks_AssignedTo_Status ON Tasks (AssignedToEmployeeId, [Status]) INCLUDE (Title, Priority, DueDate, CompletedAt);
CREATE NONCLUSTERED INDEX IX_Tasks_DueDate ON Tasks (DueDate);

PRINT '>>> Indexes CREATED. Running queries WITH indexes...';
PRINT '';

DBCC DROPCLEANBUFFERS WITH NO_INFOMSGS;
DBCC FREEPROCCACHE WITH NO_INFOMSGS;
GO

SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

PRINT '--- [WITH INDEX] Query 1: Tasks for employee #1 with InProgress status ---';
SELECT t.Id, t.Title, t.Priority, t.[Status], t.DueDate
FROM Tasks t
WHERE t.AssignedToEmployeeId = 1 AND t.[Status] = 1
ORDER BY t.DueDate;
GO

PRINT '--- [WITH INDEX] Query 2: Dashboard status counts ---';
SELECT [Status], COUNT(*) AS Cnt,
    COUNT(CASE WHEN DueDate < GETUTCDATE() AND [Status] <> 2 THEN 1 END) AS OverdueCnt
FROM Tasks GROUP BY [Status];
GO

PRINT '--- [WITH INDEX] Query 3: Performance aggregation per employee ---';
SELECT e.Id, e.FirstName + ' ' + e.LastName AS Name,
    COUNT(t.Id) AS Total,
    COUNT(CASE WHEN t.[Status] = 2 THEN 1 END) AS Done
FROM Employees e
LEFT JOIN Tasks t ON t.AssignedToEmployeeId = e.Id
WHERE e.IsActive = 1
GROUP BY e.Id, e.FirstName, e.LastName
ORDER BY Done DESC;
GO

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

PRINT '';
PRINT '============================================';
PRINT 'BENCHMARK COMPLETE';
PRINT 'Compare "logical reads" numbers above.';
PRINT 'Lower logical reads = fewer disk pages read = FASTER';
PRINT '============================================';
GO
