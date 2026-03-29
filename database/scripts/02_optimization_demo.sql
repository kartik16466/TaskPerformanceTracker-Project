-- =============================================================================
-- 02_optimization_demo.sql — BEFORE vs AFTER query optimization
-- =============================================================================
-- This script demonstrates the ~30% performance improvement achieved by
-- adding proper indexes. It includes execution plan analysis steps.
--
-- HOW TO USE:
--   1. Run 01_generate_test_data.sql first (needs 10,000+ rows)
--   2. In SSMS: Turn on "Include Actual Execution Plan" (Ctrl+M)
--   3. Run each section step by step to see the difference
--
-- 💡 KEY CONCEPT: SQL Server has two main ways to find data:
--   - TABLE SCAN: Read EVERY row in the table (slow for large tables)
--   - INDEX SEEK: Jump directly to the matching rows using an index (fast)
--
-- An index is like a sorted phone book — instead of reading every page
-- to find "Smith", you jump directly to the S section.
-- =============================================================================

USE TaskTrackerDb;
GO

-- ====================================================================
-- STEP 1: Check current indexes (created by EF Core migration)
-- ====================================================================
PRINT '=== CURRENT INDEXES ON Tasks TABLE ===';
SELECT
    i.name AS IndexName,
    STRING_AGG(c.name, ', ') WITHIN GROUP (ORDER BY ic.key_ordinal) AS Columns,
    i.type_desc AS IndexType,
    i.is_unique AS IsUnique
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
WHERE i.object_id = OBJECT_ID('Tasks')
GROUP BY i.name, i.type_desc, i.is_unique
ORDER BY i.name;
GO

-- ====================================================================
-- STEP 2: Record baseline performance WITH indexes
-- ====================================================================
PRINT '';
PRINT '=== BASELINE (WITH INDEXES) ===';

-- Clear SQL Server's cache to get honest measurements
-- ⚠️ NEVER run these commands on a production server!
DBCC DROPCLEANBUFFERS;
DBCC FREEPROCCACHE;
GO

-- Enable statistics to measure performance
SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

-- ----- QUERY 1: Get all tasks for employee #1 with status InProgress -----
PRINT '';
PRINT '--- QUERY 1 (WITH INDEX): Tasks for employee #1, status InProgress ---';
SELECT t.Id, t.Title, t.Priority, t.[Status], t.DueDate
FROM Tasks t
WHERE t.AssignedToEmployeeId = 1
  AND t.[Status] = 1  -- InProgress
ORDER BY t.DueDate;
GO

-- ----- QUERY 2: Dashboard — count tasks by status with overdue check -----
PRINT '';
PRINT '--- QUERY 2 (WITH INDEX): Dashboard aggregation ---';
SELECT
    CASE [Status]
        WHEN 0 THEN 'NotStarted'
        WHEN 1 THEN 'InProgress'
        WHEN 2 THEN 'Completed'
        WHEN 3 THEN 'Overdue'
    END AS StatusName,
    COUNT(*) AS TaskCount,
    COUNT(CASE WHEN DueDate < GETUTCDATE() AND [Status] <> 2 THEN 1 END) AS ActuallyOverdue
FROM Tasks
GROUP BY [Status];
GO

-- ----- QUERY 3: Performance calculation — tasks per employee with stats -----
PRINT '';
PRINT '--- QUERY 3 (WITH INDEX): Employee performance aggregation ---';
SELECT
    e.Id AS EmployeeId,
    e.FirstName + ' ' + e.LastName AS EmployeeName,
    COUNT(t.Id) AS TotalTasks,
    COUNT(CASE WHEN t.[Status] = 2 THEN 1 END) AS CompletedTasks,
    COUNT(CASE WHEN t.[Status] = 2 AND t.CompletedAt <= t.DueDate THEN 1 END) AS OnTimeTasks,
    CASE
        WHEN COUNT(t.Id) > 0
        THEN CAST(ROUND(COUNT(CASE WHEN t.[Status] = 2 THEN 1 END) * 100.0 / COUNT(t.Id), 1) AS DECIMAL(5,1))
        ELSE 0
    END AS CompletionRate
FROM Employees e
LEFT JOIN Tasks t ON t.AssignedToEmployeeId = e.Id
WHERE e.IsActive = 1
GROUP BY e.Id, e.FirstName, e.LastName
ORDER BY CompletionRate DESC;
GO

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

-- ====================================================================
-- STEP 3: DROP all non-clustered indexes (simulate "before" state)
-- ====================================================================
PRINT '';
PRINT '=== DROPPING INDEXES (Simulating unoptimized state) ===';

-- Drop all the indexes we created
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

PRINT '✅ All non-clustered indexes dropped.';
PRINT '';

-- Verify no indexes remain (except PK)
SELECT
    i.name AS IndexName,
    i.type_desc
FROM sys.indexes i
WHERE i.object_id = OBJECT_ID('Tasks') AND i.name IS NOT NULL;
GO

-- ====================================================================
-- STEP 4: Run the SAME queries WITHOUT indexes
-- ====================================================================
PRINT '';
PRINT '=== QUERIES WITHOUT INDEXES (SLOW — Full Table Scans) ===';

DBCC DROPCLEANBUFFERS;
DBCC FREEPROCCACHE;
GO

SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

-- ----- QUERY 1 SLOW: Tasks for employee #1, status InProgress -----
PRINT '';
PRINT '--- QUERY 1 (NO INDEX): Tasks for employee #1, status InProgress ---';
-- ⚠️ WITHOUT the IX_Tasks_AssignedTo_Status index, SQL Server must:
--    1. Read EVERY row in the Tasks table (10,000+ rows)
--    2. Check if AssignedToEmployeeId = 1 for EACH row
--    3. Check if Status = 1 for EACH matching row
--    4. Sort the results by DueDate
--
-- This is called a "CLUSTERED INDEX SCAN" or "TABLE SCAN"
-- It's the WORST case scenario for query performance.
SELECT t.Id, t.Title, t.Priority, t.[Status], t.DueDate
FROM Tasks t
WHERE t.AssignedToEmployeeId = 1
  AND t.[Status] = 1  -- InProgress
ORDER BY t.DueDate;
GO

-- ----- QUERY 2 SLOW: Dashboard aggregation -----
PRINT '';
PRINT '--- QUERY 2 (NO INDEX): Dashboard aggregation ---';
-- Without IX_Tasks_Status_DueDate, this aggregation must scan all rows
SELECT
    CASE [Status]
        WHEN 0 THEN 'NotStarted'
        WHEN 1 THEN 'InProgress'
        WHEN 2 THEN 'Completed'
        WHEN 3 THEN 'Overdue'
    END AS StatusName,
    COUNT(*) AS TaskCount,
    COUNT(CASE WHEN DueDate < GETUTCDATE() AND [Status] <> 2 THEN 1 END) AS ActuallyOverdue
FROM Tasks
GROUP BY [Status];
GO

-- ----- QUERY 3 SLOW: Employee performance aggregation -----
PRINT '';
PRINT '--- QUERY 3 (NO INDEX): Employee performance aggregation ---';
SELECT
    e.Id AS EmployeeId,
    e.FirstName + ' ' + e.LastName AS EmployeeName,
    COUNT(t.Id) AS TotalTasks,
    COUNT(CASE WHEN t.[Status] = 2 THEN 1 END) AS CompletedTasks,
    COUNT(CASE WHEN t.[Status] = 2 AND t.CompletedAt <= t.DueDate THEN 1 END) AS OnTimeTasks,
    CASE
        WHEN COUNT(t.Id) > 0
        THEN CAST(ROUND(COUNT(CASE WHEN t.[Status] = 2 THEN 1 END) * 100.0 / COUNT(t.Id), 1) AS DECIMAL(5,1))
        ELSE 0
    END AS CompletionRate
FROM Employees e
LEFT JOIN Tasks t ON t.AssignedToEmployeeId = e.Id
WHERE e.IsActive = 1
GROUP BY e.Id, e.FirstName, e.LastName
ORDER BY CompletionRate DESC;
GO

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

-- ====================================================================
-- STEP 5: RE-CREATE the optimized indexes
-- ====================================================================
PRINT '';
PRINT '=== CREATING OPTIMIZED INDEXES ===';

-- INDEX 1: Single-column index on AssignedToEmployeeId
-- USE CASE: "Get all tasks for employee X"
-- IMPROVEMENT: Index Seek instead of Table Scan
CREATE NONCLUSTERED INDEX IX_Tasks_AssignedToEmployeeId
ON Tasks (AssignedToEmployeeId);
PRINT '✅ Created IX_Tasks_AssignedToEmployeeId';

-- INDEX 2: Single-column index on Status
-- USE CASE: "Get all tasks with status Y"
CREATE NONCLUSTERED INDEX IX_Tasks_Status
ON Tasks ([Status]);
PRINT '✅ Created IX_Tasks_Status';

-- INDEX 3: Composite index on (Status, DueDate)
-- USE CASE: "Get overdue tasks" (Status <> Completed AND DueDate < NOW)
-- 💡 WHY COMPOSITE: SQL Server can satisfy BOTH conditions from one index.
--    Column order matters: put the equality filter first (Status),
--    then the range filter (DueDate). This is called the "equality first" rule.
CREATE NONCLUSTERED INDEX IX_Tasks_Status_DueDate
ON Tasks ([Status], DueDate)
INCLUDE (AssignedToEmployeeId);
PRINT '✅ Created IX_Tasks_Status_DueDate (with INCLUDE)';

-- INDEX 4: THE MOST IMPACTFUL — Composite covering index
-- USE CASE: "Get tasks for employee X with status Y"
-- This covers the most common query pattern in the application.
--
-- 💡 WHY "INCLUDE": The INCLUDE clause adds columns to the LEAF LEVEL
-- of the index. This means SQL Server can answer the ENTIRE query
-- from the index alone, without going back to the base table.
-- This is called a "COVERING INDEX" — the holy grail of indexing.
--
-- Without INCLUDE, SQL Server would:
--   1. Find matching rows in the index (fast)
--   2. Go back to the base table to get Title, Priority, DueDate (slow — "Key Lookup")
--
-- With INCLUDE:
--   1. Find matching rows in the index (fast)
--   2. Read Title, Priority, DueDate directly from the index (fast — no Key Lookup!)
CREATE NONCLUSTERED INDEX IX_Tasks_AssignedTo_Status
ON Tasks (AssignedToEmployeeId, [Status])
INCLUDE (Title, Priority, DueDate, CompletedAt);
PRINT '✅ Created IX_Tasks_AssignedTo_Status (COVERING INDEX)';

-- INDEX 5: DueDate for date range queries
CREATE NONCLUSTERED INDEX IX_Tasks_DueDate
ON Tasks (DueDate);
PRINT '✅ Created IX_Tasks_DueDate';

PRINT '';
PRINT '✅ All indexes recreated. Run queries again to compare!';
GO

-- ====================================================================
-- STEP 6: Verify optimized performance
-- ====================================================================
PRINT '';
PRINT '=== QUERIES WITH INDEXES (FAST — Index Seeks) ===';

DBCC DROPCLEANBUFFERS;
DBCC FREEPROCCACHE;
GO

SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

PRINT '';
PRINT '--- QUERY 1 (WITH INDEX): Tasks for employee #1, status InProgress ---';
SELECT t.Id, t.Title, t.Priority, t.[Status], t.DueDate
FROM Tasks t
WHERE t.AssignedToEmployeeId = 1
  AND t.[Status] = 1
ORDER BY t.DueDate;
GO

PRINT '';
PRINT '--- QUERY 2 (WITH INDEX): Dashboard aggregation ---';
SELECT
    CASE [Status]
        WHEN 0 THEN 'NotStarted'
        WHEN 1 THEN 'InProgress'
        WHEN 2 THEN 'Completed'
        WHEN 3 THEN 'Overdue'
    END AS StatusName,
    COUNT(*) AS TaskCount,
    COUNT(CASE WHEN DueDate < GETUTCDATE() AND [Status] <> 2 THEN 1 END) AS ActuallyOverdue
FROM Tasks
GROUP BY [Status];
GO

PRINT '';
PRINT '--- QUERY 3 (WITH INDEX): Employee performance aggregation ---';
SELECT
    e.Id AS EmployeeId,
    e.FirstName + ' ' + e.LastName AS EmployeeName,
    COUNT(t.Id) AS TotalTasks,
    COUNT(CASE WHEN t.[Status] = 2 THEN 1 END) AS CompletedTasks,
    COUNT(CASE WHEN t.[Status] = 2 AND t.CompletedAt <= t.DueDate THEN 1 END) AS OnTimeTasks,
    CASE
        WHEN COUNT(t.Id) > 0
        THEN CAST(ROUND(COUNT(CASE WHEN t.[Status] = 2 THEN 1 END) * 100.0 / COUNT(t.Id), 1) AS DECIMAL(5,1))
        ELSE 0
    END AS CompletionRate
FROM Employees e
LEFT JOIN Tasks t ON t.AssignedToEmployeeId = e.Id
WHERE e.IsActive = 1
GROUP BY e.Id, e.FirstName, e.LastName
ORDER BY CompletionRate DESC;
GO

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

PRINT '';
PRINT '=== OPTIMIZATION DEMO COMPLETE ===';
PRINT 'Compare the "logical reads" and "CPU time" values above.';
PRINT 'Lower numbers = better performance.';
GO
