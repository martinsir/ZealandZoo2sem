/* Zealand Zoo Event App — test data for the core tables (MSSQL)
   Run 01-create-tables.sql first. Re-runnable: clears the tables and inserts fixed IDs.
   Event and opening-hour dates are relative to today, so "upcoming" events stay upcoming.

   Covered cases:
   - Staff and students (Role)
   - Events with no limit (MaxParticipants NULL), with free spots, and one that is full
   - Past events (for "can't sign up after start" and history)
   - A closed day and an extended-hours day in SpecialOpeningHours

   PasswordHash values are placeholders, not real hashes: login won't work until
   they are replaced with output from PasswordHasher<User>. */

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

DELETE FROM dbo.Registration;
DELETE FROM dbo.Event;
DELETE FROM dbo.EventCategory;
DELETE FROM dbo.SpecialOpeningHours;
DELETE FROM dbo.OpeningHours;
DELETE FROM dbo.[User];

DECLARE @Today DATE = CAST(SYSDATETIME() AS DATE);

-- Users: 1–3 Staff, 4–11 Student
SET IDENTITY_INSERT dbo.[User] ON;
INSERT INTO dbo.[User] (UserId, Name, Email, PasswordHash, Role) VALUES
    (1,  N'Mette Holm',       N'meho@zealand.dk',         N'TEST-HASH-staff-1',   'Staff'),
    (2,  N'Jonas Krogh',      N'jokr@zealand.dk',         N'TEST-HASH-staff-2',   'Staff'),
    (3,  N'Sara Lind',        N'sali@zealand.dk',         N'TEST-HASH-staff-3',   'Staff'),
    (4,  N'Emil Hansen',      N'emil0001@edu.zealand.dk', N'TEST-HASH-student-4', 'Student'),
    (5,  N'Freja Nielsen',    N'frej0002@edu.zealand.dk', N'TEST-HASH-student-5', 'Student'),
    (6,  N'Oliver Jensen',    N'oliv0003@edu.zealand.dk', N'TEST-HASH-student-6', 'Student'),
    (7,  N'Ida Pedersen',     N'ida00004@edu.zealand.dk', N'TEST-HASH-student-7', 'Student'),
    (8,  N'Noah Larsen',      N'noah0005@edu.zealand.dk', N'TEST-HASH-student-8', 'Student'),
    (9,  N'Clara Sørensen',   N'clar0006@edu.zealand.dk', N'TEST-HASH-student-9', 'Student'),
    (10, N'William Rasmussen',N'will0007@edu.zealand.dk', N'TEST-HASH-student-10','Student'),
    (11, N'Alma Christensen', N'alma0008@edu.zealand.dk', N'TEST-HASH-student-11','Student');
SET IDENTITY_INSERT dbo.[User] OFF;

SET IDENTITY_INSERT dbo.EventCategory ON;
INSERT INTO dbo.EventCategory (CategoryId, Name, Color) VALUES
    (1, N'Football',    '#2E7D32'),
    (2, N'PC games',    '#1565C0'),
    (3, N'Board games', '#EF6C00'),
    (4, N'Quiz',        '#6A1B9A'),
    (5, N'Social',      '#C62828');
SET IDENTITY_INSERT dbo.EventCategory OFF;

-- DayOffset is relative to today; negative = past event.
SET IDENTITY_INSERT dbo.Event ON;
INSERT INTO dbo.Event (EventId, Title, Description, StartTime, EndTime, MaxParticipants, CategoryId, CreatedByUserId, CreatedAt)
SELECT  e.EventId, e.Title, e.Description,
        DATEADD(MINUTE, e.StartMinute, CAST(DATEADD(DAY, e.DayOffset, @Today) AS DATETIME2(0))),
        DATEADD(MINUTE, e.StartMinute + e.DurationMinutes, CAST(DATEADD(DAY, e.DayOffset, @Today) AS DATETIME2(0))),
        e.MaxParticipants, e.CategoryId, e.CreatedByUserId,
        DATEADD(DAY, e.DayOffset - 14, CAST(@Today AS DATETIME2(0)))
FROM (VALUES
    (1,  N'Champions League on the big TV', N'Watch the match on the big screen. Snacks for sale in the bar.',   2,  20*60+45, 135, NULL, 1, 1),
    (2,  N'FIFA tournament',                N'1v1 knockout on the Zoo''s PlayStations. Sign-up required.',       4,  16*60,    240, 8,    2, 2),
    (3,  N'Board game night: Catan',        N'Two tables of Catan. Limited to four players.',                    5,  18*60,    180, 4,    3, 3),
    (4,  N'Friday quiz',                    N'Teams of up to four. Prizes for the top three.',                   9,  19*60,    120, 30,   4, 1),
    (5,  N'CS2 LAN evening',                N'Bring your own laptop or use the Zoo PCs.',                        12, 17*60,    300, NULL, 2, 2),
    (6,  N'Board game night: Ticket to Ride', N'Beginner friendly. Rules explained at the start.',              -3, 18*60,    180, 6,    3, 3),
    (7,  N'Superliga on the big TV',        N'FCK vs Brøndby.',                                                 -7, 18*60,    120, NULL, 1, 1),
    (8,  N'Christmas party',                N'Christmas lunch and party for all students.',                      16, 17*60,    360, 50,   5, 1),
    (9,  N'Dungeons & Dragons one-shot',    N'A three-hour adventure for new players. Characters provided.',     7,  17*60,    180, 5,    3, 3),
    (10, N'Movie night',                    N'Vote for the film in the Zoo on the day.',                         3,  19*60,    150, NULL, 5, 2)
) AS e (EventId, Title, Description, DayOffset, StartMinute, DurationMinutes, MaxParticipants, CategoryId, CreatedByUserId);
SET IDENTITY_INSERT dbo.Event OFF;

-- Event 3 is full (4/4). Event 2 has 3 spots left (5/8). Event 6 is in the past.
INSERT INTO dbo.Registration (UserId, EventId, RegisteredAt)
SELECT r.UserId, r.EventId, DATEADD(HOUR, -r.HoursBeforeNow, CAST(SYSUTCDATETIME() AS DATETIME2(0)))
FROM (VALUES
    (4, 2, 30), (5, 2, 28), (6, 2, 20), (8, 2, 10), (10, 2, 2),
    (4, 3, 50), (7, 3, 40), (9, 3, 35), (11, 3, 5),
    (5, 4, 12), (6, 4, 12),
    (7, 6, 200), (8, 6, 180), (9, 6, 150),
    (10, 8, 24), (11, 8, 24), (4, 8, 6),
    (6, 9, 3)
) AS r (UserId, EventId, HoursBeforeNow);

-- Weekday follows C# DayOfWeek (0 = Sunday). No row = closed (weekends).
SET IDENTITY_INSERT dbo.OpeningHours ON;
INSERT INTO dbo.OpeningHours (OpeningHoursId, Weekday, Opens, Closes) VALUES
    (1, 1, '10:00', '22:00'),
    (2, 2, '10:00', '22:00'),
    (3, 3, '10:00', '22:00'),
    (4, 4, '10:00', '22:00'),
    (5, 5, '10:00', '23:00');
SET IDENTITY_INSERT dbo.OpeningHours OFF;

SET IDENTITY_INSERT dbo.SpecialOpeningHours ON;
INSERT INTO dbo.SpecialOpeningHours (SpecialId, [Date], Opens, Closes, IsClosed, Note) VALUES
    (1, DATEADD(DAY, 10, @Today), NULL,    NULL,    1, N'Closed — staff training day'),
    (2, DATEADD(DAY, 16, @Today), '10:00', '23:59', 0, N'Open late for the Christmas party'),
    (3, DATEADD(DAY, 1,  @Today), '12:00', '18:00', 0, N'Short day — exam week');
SET IDENTITY_INSERT dbo.SpecialOpeningHours OFF;

COMMIT TRANSACTION;
GO

-- Quick check: upcoming events with spots left (NULL = no limit).
SELECT  e.EventId, e.Title, c.Name AS Category, e.StartTime, e.MaxParticipants,
        COUNT(r.UserId) AS Registered,
        e.MaxParticipants - COUNT(r.UserId) AS SpotsLeft
FROM dbo.Event e
JOIN dbo.EventCategory c ON c.CategoryId = e.CategoryId
LEFT JOIN dbo.Registration r ON r.EventId = e.EventId
WHERE e.StartTime >= SYSDATETIME()
GROUP BY e.EventId, e.Title, c.Name, e.StartTime, e.MaxParticipants
ORDER BY e.StartTime;
