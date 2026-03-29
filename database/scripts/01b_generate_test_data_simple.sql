-- =============================================================================
-- 01b_generate_test_data_simple.sql — Insert test data (sqlcmd compatible)
-- =============================================================================
USE TaskTrackerDb;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- Add more employees (7-18)
INSERT INTO Employees (FirstName, LastName, Email, DepartmentId, DateOfJoining, IsActive, CreatedAt)
VALUES
    ('Michael', 'Johnson',  'michael.johnson@company.com',  1, '2023-05-10', 1, GETUTCDATE()),
    ('Lisa',    'Wang',     'lisa.wang@company.com',        1, '2023-07-22', 1, GETUTCDATE()),
    ('David',   'Brown',    'david.brown@company.com',      2, '2023-09-01', 1, GETUTCDATE()),
    ('Maria',   'Garcia',   'maria.garcia@company.com',     2, '2023-11-15', 1, GETUTCDATE()),
    ('James',   'Wilson',   'james.wilson@company.com',     3, '2024-01-10', 1, GETUTCDATE()),
    ('Anna',    'Taylor',   'anna.taylor@company.com',      3, '2024-02-20', 1, GETUTCDATE()),
    ('Robert',  'Lee',      'robert.lee@company.com',       4, '2024-03-05', 1, GETUTCDATE()),
    ('Sophie',  'Martin',   'sophie.martin@company.com',    4, '2024-04-15', 1, GETUTCDATE()),
    ('Thomas',  'Anderson', 'thomas.anderson@company.com',  1, '2024-05-01', 1, GETUTCDATE()),
    ('Emma',    'Thomas',   'emma.thomas@company.com',      2, '2024-06-10', 1, GETUTCDATE()),
    ('Daniel',  'Jackson',  'daniel.jackson@company.com',   3, '2024-07-22', 1, GETUTCDATE()),
    ('Olivia',  'White',    'olivia.white@company.com',     4, '2024-08-15', 1, GETUTCDATE());
GO

PRINT 'Employees added. Generating tasks...';
GO

-- Generate 10,000 tasks using a loop (more compatible than CTE for sqlcmd)
DECLARE @i INT = 1;
DECLARE @title NVARCHAR(200);
DECLARE @priority INT;
DECLARE @status INT;
DECLARE @empId INT;
DECLARE @dueDate DATETIME2;
DECLARE @createdAt DATETIME2;
DECLARE @completedAt DATETIME2;

WHILE @i <= 10000
BEGIN
    -- Rotate through task titles
    SET @title = CASE (@i % 20)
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
    END + ' #' + CAST(@i AS VARCHAR(10));

    -- Priority: 30% Low, 35% Medium, 25% High, 10% Critical
    SET @priority = CASE
        WHEN @i % 100 < 30 THEN 0
        WHEN @i % 100 < 65 THEN 1
        WHEN @i % 100 < 90 THEN 2
        ELSE 3
    END;

    -- Status: 20% NotStarted, 25% InProgress, 40% Completed, 15% Overdue
    SET @status = CASE
        WHEN @i % 100 < 20 THEN 0
        WHEN @i % 100 < 45 THEN 1
        WHEN @i % 100 < 85 THEN 2
        ELSE 3
    END;

    -- Assign to employees 1-18
    SET @empId = ((@i - 1) % 18) + 1;

    SET @createdAt = DATEADD(DAY, -1 * (@i % 180) - 1, GETUTCDATE());
    SET @dueDate = DATEADD(DAY, -90 + (@i % 180), GETUTCDATE());

    -- CompletedAt only for Completed tasks
    SET @completedAt = CASE
        WHEN @status = 2 THEN DATEADD(DAY, (@i % 5) + 1, @createdAt)
        ELSE NULL
    END;

    INSERT INTO Tasks (Title, Description, Priority, [Status], DueDate, AssignedToEmployeeId, CreatedAt, CompletedAt)
    VALUES (@title, 'Auto-generated task #' + CAST(@i AS VARCHAR(10)), @priority, @status, @dueDate, @empId, @createdAt, @completedAt);

    -- Progress indicator every 2000 rows
    IF @i % 2000 = 0
        PRINT 'Inserted ' + CAST(@i AS VARCHAR(10)) + ' tasks...';

    SET @i = @i + 1;
END;
GO

PRINT 'Done! Checking totals...';
SELECT COUNT(*) AS TotalTasks FROM Tasks;
SELECT [Status], COUNT(*) AS Cnt FROM Tasks GROUP BY [Status] ORDER BY [Status];
GO
