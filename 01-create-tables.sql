/* Zealand Zoo Event App — core tables (MSSQL)
   Source: [[zealand-zoo-design-models]] → ER Diagram, "Core" package.
   Re-runnable: drops the core tables (in FK order) before creating them. */

-- IF DB_ID('ZealandZoo') IS NULL CREATE DATABASE ZealandZoo;
-- GO
-- USE ZealandZoo;
-- GO

DROP TABLE IF EXISTS dbo.Registration;
DROP TABLE IF EXISTS dbo.Event;
DROP TABLE IF EXISTS dbo.EventCategory;
DROP TABLE IF EXISTS dbo.SpecialOpeningHours;
DROP TABLE IF EXISTS dbo.OpeningHours;
DROP TABLE IF EXISTS dbo.[User];
GO

-- "User" is a reserved word in SQL Server, so it is always written [User].
CREATE TABLE dbo.[User] (
    UserId       INT IDENTITY(1,1) NOT NULL,
    Name         NVARCHAR(100)     NOT NULL,
    Email        NVARCHAR(255)     NOT NULL,
    PasswordHash NVARCHAR(255)     NOT NULL,
    Role         NVARCHAR(20)      NOT NULL,
    CONSTRAINT PK_User       PRIMARY KEY (UserId),
    CONSTRAINT UQ_User_Email UNIQUE (Email),
    CONSTRAINT CK_User_Role  CHECK (Role IN ('Student', 'Staff'))
);

CREATE TABLE dbo.EventCategory (
    CategoryId INT IDENTITY(1,1) NOT NULL,
    Name       NVARCHAR(50)      NOT NULL,
    Color      NVARCHAR(7)       NULL,
    CONSTRAINT PK_EventCategory      PRIMARY KEY (CategoryId),
    CONSTRAINT UQ_EventCategory_Name UNIQUE (Name),
    CONSTRAINT CK_EventCategory_Color CHECK (Color IS NULL OR Color LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]')
);

CREATE TABLE dbo.Event (
    EventId         INT IDENTITY(1,1) NOT NULL,
    Title           NVARCHAR(100)     NOT NULL,
    Description     NVARCHAR(MAX)     NULL,
    StartTime       DATETIME2(0)      NOT NULL,
    EndTime         DATETIME2(0)      NOT NULL,
    MaxParticipants INT               NULL,          -- NULL = no limit (R18)
    CategoryId      INT               NOT NULL,
    CreatedByUserId INT               NOT NULL,
    CreatedAt       DATETIME2(0)      NOT NULL CONSTRAINT DF_Event_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Event PRIMARY KEY (EventId),
    CONSTRAINT FK_Event_Category FOREIGN KEY (CategoryId)
        REFERENCES dbo.EventCategory (CategoryId),
    CONSTRAINT FK_Event_CreatedBy FOREIGN KEY (CreatedByUserId)
        REFERENCES dbo.[User] (UserId) ON DELETE NO ACTION,
    CONSTRAINT CK_Event_Time CHECK (EndTime > StartTime),
    CONSTRAINT CK_Event_MaxParticipants CHECK (MaxParticipants IS NULL OR MaxParticipants > 0)
);

CREATE INDEX IX_Event_StartTime ON dbo.Event (StartTime);

-- Composite PK prevents a student signing up twice for the same event.
CREATE TABLE dbo.Registration (
    UserId       INT          NOT NULL,
    EventId      INT          NOT NULL,
    RegisteredAt DATETIME2(0) NOT NULL CONSTRAINT DF_Registration_RegisteredAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Registration PRIMARY KEY (UserId, EventId),
    CONSTRAINT FK_Registration_User FOREIGN KEY (UserId)
        REFERENCES dbo.[User] (UserId) ON DELETE CASCADE,
    CONSTRAINT FK_Registration_Event FOREIGN KEY (EventId)
        REFERENCES dbo.Event (EventId) ON DELETE CASCADE
);

-- Supports COUNT(*) per event in the overbooking guard (TryAdd).
CREATE INDEX IX_Registration_EventId ON dbo.Registration (EventId);

-- Weekday follows C# DayOfWeek: 0 = Sunday ... 6 = Saturday.
CREATE TABLE dbo.OpeningHours (
    OpeningHoursId INT IDENTITY(1,1) NOT NULL,
    Weekday        TINYINT           NOT NULL,
    Opens          TIME(0)           NOT NULL,
    Closes         TIME(0)           NOT NULL,
    CONSTRAINT PK_OpeningHours         PRIMARY KEY (OpeningHoursId),
    CONSTRAINT UQ_OpeningHours_Weekday UNIQUE (Weekday),
    CONSTRAINT CK_OpeningHours_Weekday CHECK (Weekday BETWEEN 0 AND 6),
    CONSTRAINT CK_OpeningHours_Time    CHECK (Closes > Opens)
);

CREATE TABLE dbo.SpecialOpeningHours (
    SpecialId INT IDENTITY(1,1) NOT NULL,
    [Date]    DATE              NOT NULL,
    Opens     TIME(0)           NULL,
    Closes    TIME(0)           NULL,
    IsClosed  BIT               NOT NULL CONSTRAINT DF_SpecialOpeningHours_IsClosed DEFAULT 0,
    Note      NVARCHAR(200)     NULL,
    CONSTRAINT PK_SpecialOpeningHours      PRIMARY KEY (SpecialId),
    CONSTRAINT UQ_SpecialOpeningHours_Date UNIQUE ([Date]),
    -- Closed days have no times; open days need both times in the right order.
    CONSTRAINT CK_SpecialOpeningHours_Time CHECK (
        (IsClosed = 1 AND Opens IS NULL AND Closes IS NULL)
     OR (IsClosed = 0 AND Opens IS NOT NULL AND Closes IS NOT NULL AND Closes > Opens)
    )
);
GO
