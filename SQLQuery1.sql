IF DB_ID('StudentTestDb') IS NULL
    CREATE DATABASE StudentTestDb;
GO

USE StudentTestDb;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL
    DROP TABLE dbo.Students;
GO

CREATE TABLE dbo.Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName  NVARCHAR(100) NOT NULL,
    Course    NVARCHAR(20)  NOT NULL,
    YearLevel INT NOT NULL
        CONSTRAINT CK_Students_Year CHECK (YearLevel BETWEEN 1 AND 4)
);
GO

INSERT INTO dbo.Students (FullName, Course, YearLevel) VALUES
('Juan Dela Cruz', 'BSIT', 1),
('Maria Santos',   'BSCS', 2),
('Pedro Reyes',    'BSIT', 4);
GO