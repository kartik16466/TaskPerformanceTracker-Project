-- =============================================================================
-- 01_generate_test_data.sql — Insert 10,000 tasks for performance testing
-- =============================================================================
-- 💡 WHY WE DO THIS: With only 15 rows, ALL queries are fast regardless of
-- indexes. SQL Server can scan 15 rows in microseconds. But at 10,000+ rows,
-- the difference between a full table scan and an index seek becomes dramatic.
--
-- In a real internal tool over 6 weeks with multiple teams, you'd easily
-- accumulate thousands of task records. This script simulates that volume.
-- =============================================================================

USE TaskTrackerDb;
GO

-- First, let's add more employees to make the data realistic
-- (We already have 6 employees with IDs 1-6 from seed data)

SET IDENTITY_INSERT Employees ON;

-- Add employees 7-20 across departments
INSERT INTO Employees (Id, FirstName, LastName, Email, DepartmentId, DateOfJoining, IsActive, CreatedAt)
VALUES
    (7,  'Michael', 'Johnson',  'michael.johnson@company.com',  1, '2023-05-10', 1, GETUTCDATE()),
    (8,  'Lisa',    'Wang',     'lisa.wang@company.com',        1, '2023-07-22', 1, GETUTCDATE()),
    (9,  'David',   'Brown',    'david.brown@company.com',      2, '2023-09-01', 1, GETUTCDATE()),
    (10, 'Maria',   'Garcia',   'maria.garcia@company.com',     2, '2023-11-15', 1, GETUTCDATE()),
    (11, 'James',   'Wilson',   'james.wilson@company.com',     3, '2024-01-10', 1, GETUTCDATE()),
    (12, 'Anna',    'Taylor',   'anna.taylor@company.com',      3, '2024-02-20', 1, GETUTCDATE()),
    (13, 'Robert',  'Lee',      'robert.lee@company.com',       4, '2024-03-05', 1, GETUTCDATE()),
    (14, 'Sophie',  'Martin',   'sophie.martin@company.com',    4, '2024-04-15', 1, GETUTCDATE()),
    (15, 'Thomas',  'Anderson', 'thomas.anderson@company.com',  1, '2024-05-01', 1, GETUTCDATE()),
    (16, 'Emma',    'Thomas',   'emma.thomas@company.com',      2, '2024-06-10', 1, GETUTCDATE()),
    (17, 'Daniel',  'Jackson',  'daniel.jackson@company.com',   3, '2024-07-22', 1, GETUTCDATE()),
    (18, 'Olivia',  'White',    'olivia.white@company.com',     4, '2024-08-15', 1, GETUTCDATE()),
    (19, 'Chris',   'Harris',   'chris.harris@company.com',     1, '2024-09-01', 0, GETUTCDATE()), -- Inactive
    (20, 'Rachel',  'Clark',    'rachel.clark@company.com',     2, '2024-10-15', 0, GETUTCDATE()); -- Inactive

SET IDENTITY_INSERT Employees OFF;
GO

-- Now generate 10,000 tasks with realistic distribution
-- This uses a recursive CTE (Common Table Expression) to generate rows

PRINT '⏳ Generating 10,000 tasks... This may take a few seconds.';

-- Generate task data
;WITH Numbers AS (
    -- Generate numbers 1 to 10000
    SELECT 1 AS n
    UNION ALL
    SELECT n + 1 FROM Numbers WHERE n < 10000
),
TaskData AS (
    SELECT
        n,
        -- Random title from a pool of realistic task names
        CASE (n % 20)
            WHEN 0  THEN 'Fix authentication bug'
            WHEN 1  THEN 'Update user documentation'
            WHEN 2  THEN 'Review pull request'
            WHEN 3  THEN 'Implement API endpoint'
            WHEN 4  THEN 'Write unit tests'
            WHEN 5  THEN 'Database schema migration'
            WHEN 6  THEN 'Performance optimization'
            WHEN 7  THEN 'UI component redesign'
            WHEN 8  THEN 'Code review feedback'
            WHEN 9  THEN 'Deploy to staging'
            WHEN 10 THEN 'Client meeting preparation'
            WHEN 11 THEN 'Create marketing report'
            WHEN 12 THEN 'Sales pipeline update'
            WHEN 13 THEN 'Customer support ticket'
            WHEN 14 THEN 'Infrastructure monitoring'
            WHEN 15 THEN 'Security audit review'
            WHEN 16 THEN 'Team sprint planning'
            WHEN 17 THEN 'Bug triage session'
            WHEN 18 THEN 'Feature specification'
            WHEN 19 THEN 'Release notes drafting'
        END + ' #' + CAST(n AS VARCHAR(10)) AS Title,

        'Auto-generated task for performance testing. Task number: ' + CAST(n AS VARCHAR(10)) AS Description,

        -- Priority distribution: 30% Low, 35% Medium, 25% High, 10% Critical
        CASE
            WHEN n % 100 < 30 THEN 0  -- Low
            WHEN n % 100 < 65 THEN 1  -- Medium
            WHEN n % 100 < 90 THEN 2  -- High
            ELSE 3                     -- Critical
        END AS Priority,

        -- Status distribution: 20% NotStarted, 25% InProgress, 40% Completed, 15% Overdue
        CASE
            WHEN n % 100 < 20 THEN 0  -- NotStarted
            WHEN n % 100 < 45 THEN 1  -- InProgress
            WHEN n % 100 < 85 THEN 2  -- Completed
            ELSE 3                     -- Overdue
        END AS [Status],

        -- Due dates spread over 6 months (past and future)
        DATEADD(DAY, -90 + (n % 180), GETUTCDATE()) AS DueDate,

        -- Assign to employees 1-18 (not 19-20, they're inactive)
        ((n - 1) % 18) + 1 AS AssignedToEmployeeId,

        -- Created date: 1-180 days ago
        DATEADD(DAY, -1 * (n % 180) - 1, GETUTCDATE()) AS CreatedAt,

        -- CompletedAt: only for Completed tasks, 1-5 days after creation
        CASE
            WHEN n % 100 >= 45 AND n % 100 < 85 -- Completed status
            THEN DATEADD(DAY, -1 * (n % 180) - 1 + (n % 5) + 1, GETUTCDATE())
            ELSE NULL
        END AS CompletedAt

    FROM Numbers
)
INSERT INTO Tasks (Title, Description, Priority, [Status], DueDate, AssignedToEmployeeId, CreatedAt, CompletedAt)
SELECT Title, Description, Priority, [Status], DueDate, AssignedToEmployeeId, CreatedAt, CompletedAt
FROM TaskData
OPTION (MAXRECURSION 10000);

PRINT '✅ 10,000 tasks generated successfully!';
PRINT '';

-- Show the distribution
SELECT '📊 Task Distribution' AS [Report];
SELECT
    CASE [Status]
        WHEN 0 THEN 'NotStarted'
        WHEN 1 THEN 'InProgress'
        WHEN 2 THEN 'Completed'
        WHEN 3 THEN 'Overdue'
    END AS [Status],
    COUNT(*) AS [Count],
    CAST(ROUND(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM Tasks), 1) AS VARCHAR(10)) + '%' AS [Percentage]
FROM Tasks
GROUP BY [Status]
ORDER BY [Status];

SELECT
    CASE Priority
        WHEN 0 THEN 'Low'
        WHEN 1 THEN 'Medium'
        WHEN 2 THEN 'High'
        WHEN 3 THEN 'Critical'
    END AS Priority,
    COUNT(*) AS [Count]
FROM Tasks
GROUP BY Priority
ORDER BY Priority;

SELECT 'Total Tasks: ' + CAST(COUNT(*) AS VARCHAR(10)) AS Summary FROM Tasks;
GO
