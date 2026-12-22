/* ==========================================================================
   Smart Library Management System - SQL Server database script
   Creates SmartLibraryDB, all tables (matching the UML class diagram),
   constraints, default policy, demo data and the demo accounts.
   WARNING: if SmartLibraryDB already exists, this script DROPS it first.
   Run in SQL Server Management Studio, or with:
     sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i SmartLibraryDB.sql
   ========================================================================== */

USE master;
GO

IF DB_ID(N'SmartLibraryDB') IS NOT NULL
BEGIN
    ALTER DATABASE SmartLibraryDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SmartLibraryDB;
END
GO

CREATE DATABASE SmartLibraryDB;
GO

USE SmartLibraryDB;
GO

-- ---------------------------------------------------------------
-- University roster: Verify University ID step of registration
-- ---------------------------------------------------------------
CREATE TABLE UniversityRoster (
    UniversityID NVARCHAR(20) NOT NULL PRIMARY KEY
);

-- ---------------------------------------------------------------
-- User (base class) and its subtypes Student, Librarian, LibraryOwner
-- (UML generalization: each subtype shares the UserID primary key)
-- ---------------------------------------------------------------
CREATE TABLE Users (
    UserID    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,
    Email     NVARCHAR(150) NOT NULL UNIQUE,
    Password  NVARCHAR(100) NOT NULL,   -- plain text for this academic demo (see README)
    CONSTRAINT CK_Users_Email CHECK (Email LIKE '%_@_%._%'),
    CONSTRAINT CK_Users_Password CHECK (LEN(Password) >= 6)
);

CREATE TABLE Student (
    UserID       INT NOT NULL PRIMARY KEY
                 CONSTRAINT FK_Student_Users REFERENCES Users(UserID),
    UniversityID NVARCHAR(20) NOT NULL UNIQUE,
    IsVerified   BIT NOT NULL DEFAULT 0,
    IsSuspended  BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Student_Roster FOREIGN KEY (UniversityID) REFERENCES UniversityRoster(UniversityID)
);

CREATE TABLE Librarian (
    UserID     INT NOT NULL PRIMARY KEY
               CONSTRAINT FK_Librarian_Users REFERENCES Users(UserID),
    EmployeeID INT NOT NULL UNIQUE,
    CONSTRAINT CK_Librarian_EmployeeID CHECK (EmployeeID > 0)
);

CREATE TABLE LibraryOwner (
    UserID  INT NOT NULL PRIMARY KEY
            CONSTRAINT FK_Owner_Users REFERENCES Users(UserID),
    OwnerID INT NOT NULL UNIQUE,
    CONSTRAINT CK_Owner_OwnerID CHECK (OwnerID > 0)
);

-- ---------------------------------------------------------------
-- LibraryPolicy: configured by the Library Owner (one row, PolicyID = 1)
-- ---------------------------------------------------------------
CREATE TABLE LibraryPolicy (
    PolicyID       INT NOT NULL PRIMARY KEY CONSTRAINT CK_Policy_Single CHECK (PolicyID = 1),
    MaxLoans       INT NOT NULL CONSTRAINT CK_Policy_MaxLoans CHECK (MaxLoans > 0),
    LoanPeriodDays INT NOT NULL CONSTRAINT CK_Policy_Period CHECK (LoanPeriodDays > 0),
    FinePerDay     DECIMAL(10,2) NOT NULL CONSTRAINT CK_Policy_Fine CHECK (FinePerDay >= 0),
    MaxRenewals    INT NOT NULL CONSTRAINT CK_Policy_Renewals CHECK (MaxRenewals >= 0),
    UpdatedDate    DATETIME NOT NULL DEFAULT GETDATE()
);

-- ---------------------------------------------------------------
-- Book (one row per physical copy) and QRBarcode (Book 1..1 QRBarcode)
-- ---------------------------------------------------------------
CREATE TABLE Book (
    BookID  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title   NVARCHAR(200) NOT NULL,
    Author  NVARCHAR(150) NOT NULL,
    ISBN    NVARCHAR(20) NULL,
    Shelf   NVARCHAR(20) NOT NULL,
    Aisle   NVARCHAR(20) NOT NULL,
    Status  NVARCHAR(20) NOT NULL DEFAULT N'Available',
    CONSTRAINT CK_Book_Status CHECK (Status IN (N'Available', N'Borrowed', N'Reserved', N'Damaged', N'Lost'))
);

CREATE TABLE QRBarcode (
    BarcodeID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    BookID    INT NOT NULL UNIQUE,
    Code      NVARCHAR(50) NOT NULL UNIQUE,
    CONSTRAINT FK_Barcode_Book FOREIGN KEY (BookID) REFERENCES Book(BookID)
);

-- ---------------------------------------------------------------
-- Loan: Student borrows Book; Librarian processes the return
-- ---------------------------------------------------------------
CREATE TABLE Loan (
    LoanID           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentUserID    INT NOT NULL CONSTRAINT FK_Loan_Student REFERENCES Student(UserID),
    BookID           INT NOT NULL CONSTRAINT FK_Loan_Book REFERENCES Book(BookID),
    LibrarianUserID  INT NULL CONSTRAINT FK_Loan_Librarian REFERENCES Users(UserID),
    BorrowDate       DATE NOT NULL,
    DueDate          DATE NOT NULL,
    ReturnDate       DATE NULL,
    RenewCount       INT NOT NULL DEFAULT 0 CONSTRAINT CK_Loan_Renewals CHECK (RenewCount >= 0),
    IsOverdue        BIT NOT NULL DEFAULT 0,
    CONSTRAINT CK_Loan_Dates CHECK (DueDate >= BorrowDate AND (ReturnDate IS NULL OR ReturnDate >= BorrowDate))
);
-- A physical copy can have only one active (not returned) loan at a time.
CREATE UNIQUE INDEX UX_Loan_ActiveBook ON Loan(BookID) WHERE ReturnDate IS NULL;

-- ---------------------------------------------------------------
-- Reservation: queue for a borrowed copy
-- ---------------------------------------------------------------
CREATE TABLE Reservation (
    ReservationID   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentUserID   INT NOT NULL CONSTRAINT FK_Res_Student REFERENCES Student(UserID),
    BookID          INT NOT NULL CONSTRAINT FK_Res_Book REFERENCES Book(BookID),
    ReservationDate DATE NOT NULL,
    QueuePosition   INT NOT NULL CONSTRAINT CK_Res_Queue CHECK (QueuePosition > 0),
    Status          NVARCHAR(20) NOT NULL DEFAULT N'Waiting',
    CONSTRAINT CK_Res_Status CHECK (Status IN (N'Waiting', N'Notified', N'Fulfilled', N'Cancelled'))
);

-- ---------------------------------------------------------------
-- Fine: created when a loan is returned late (Loan 1..1 Fine at most)
-- ---------------------------------------------------------------
CREATE TABLE Fine (
    FineID        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    LoanID        INT NOT NULL UNIQUE,
    StudentUserID INT NOT NULL CONSTRAINT FK_Fine_Student REFERENCES Student(UserID),
    Amount        DECIMAL(10,2) NOT NULL CONSTRAINT CK_Fine_Amount CHECK (Amount >= 0),
    IsPaid        BIT NOT NULL DEFAULT 0,
    FineDate      DATE NOT NULL,
    CONSTRAINT FK_Fine_Loan FOREIGN KEY (LoanID) REFERENCES Loan(LoanID)
);

-- ---------------------------------------------------------------
-- Membership: one per student (Student has 1 Membership)
-- ---------------------------------------------------------------
CREATE TABLE Membership (
    MembershipID  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentUserID INT NOT NULL UNIQUE,
    StartDate     DATE NOT NULL,
    EndDate       DATE NOT NULL,
    Fee           DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT CK_Membership_Dates CHECK (EndDate >= StartDate),
    CONSTRAINT FK_Membership_Student FOREIGN KEY (StudentUserID) REFERENCES Student(UserID)
);

-- ---------------------------------------------------------------
-- Resource: study rooms and digital resources
-- ---------------------------------------------------------------
CREATE TABLE Resource (
    ResourceID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL UNIQUE,
    Type       NVARCHAR(20) NOT NULL,
    AccessInfo NVARCHAR(300) NULL,
    CONSTRAINT CK_Resource_Type CHECK (Type IN (N'StudyRoom', N'DigitalResource'))
);

-- ---------------------------------------------------------------
-- Booking: a student's booking of a resource (conflicts are blocked in code)
-- ---------------------------------------------------------------
CREATE TABLE Booking (
    BookingID     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentUserID INT NOT NULL CONSTRAINT FK_Booking_Student REFERENCES Student(UserID),
    ResourceID    INT NOT NULL CONSTRAINT FK_Booking_Resource REFERENCES Resource(ResourceID),
    StartTime     DATETIME NOT NULL,
    EndTime       DATETIME NOT NULL,
    Status        NVARCHAR(20) NOT NULL DEFAULT N'Confirmed',
    CONSTRAINT CK_Booking_Time CHECK (EndTime > StartTime),
    CONSTRAINT CK_Booking_Status CHECK (Status IN (N'Confirmed', N'Cancelled'))
);

-- ---------------------------------------------------------------
-- Notification: stored messages shown inside the application
-- ---------------------------------------------------------------
CREATE TABLE Notification (
    NotificationID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentUserID  INT NOT NULL CONSTRAINT FK_Notif_Student REFERENCES Student(UserID),
    Message        NVARCHAR(500) NOT NULL,
    SentDate       DATETIME NOT NULL DEFAULT GETDATE(),
    IsRead         BIT NOT NULL DEFAULT 0
);

-- ---------------------------------------------------------------
-- Report: a record each time the Library Owner generates a report
-- ---------------------------------------------------------------
CREATE TABLE Report (
    ReportID      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    OwnerID       INT NOT NULL CONSTRAINT FK_Report_Owner REFERENCES LibraryOwner(UserID),
    ReportType    NVARCHAR(100) NOT NULL,
    GeneratedDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ==========================================================================
-- DEMO DATA
-- ==========================================================================

-- Default library policy
INSERT INTO LibraryPolicy (PolicyID, MaxLoans, LoanPeriodDays, FinePerDay, MaxRenewals)
VALUES (1, 5, 14, 2.00, 2);

-- University roster (valid IDs for registration). ST1006 is free for testing registration.
INSERT INTO UniversityRoster (UniversityID) VALUES
 (N'ST1001'), (N'ST1002'), (N'ST1003'), (N'ST1004'), (N'ST1005'), (N'ST1006'), (N'ST1007');

-- Accounts (plain-text passwords for the academic demo)
INSERT INTO Users (Name, Email, Password) VALUES
 (N'Laila Hassan (Librarian)', N'librarian@smartlib.com', N'librarian123'),
 (N'Karim Nour (Library Owner)', N'owner@smartlib.com', N'owner123'),
 (N'Mohamed Ali (Student)', N'student@smartlib.com', N'student123'),
 (N'Omar Adel (Student)', N'omar@smartlib.com', N'student123'),
 (N'Sara Mostafa (Student)', N'sara@smartlib.com', N'student123');

INSERT INTO Librarian (UserID, EmployeeID)
SELECT UserID, 1001 FROM Users WHERE Email = N'librarian@smartlib.com';

INSERT INTO LibraryOwner (UserID, OwnerID)
SELECT UserID, 1 FROM Users WHERE Email = N'owner@smartlib.com';

-- Students: Sara is suspended to demonstrate suspension (a librarian can restore her).
INSERT INTO Student (UserID, UniversityID, IsVerified, IsSuspended)
SELECT UserID, N'ST1001', 1, 0 FROM Users WHERE Email = N'student@smartlib.com'
UNION ALL
SELECT UserID, N'ST1002', 1, 0 FROM Users WHERE Email = N'omar@smartlib.com'
UNION ALL
SELECT UserID, N'ST1003', 1, 1 FROM Users WHERE Email = N'sara@smartlib.com';

-- Memberships (one year each)
INSERT INTO Membership (StudentUserID, StartDate, EndDate, Fee)
SELECT UserID, DATEADD(DAY, -60, CAST(GETDATE() AS DATE)), DATEADD(DAY, 305, CAST(GETDATE() AS DATE)), 150.00
FROM Users WHERE Email = N'student@smartlib.com';

INSERT INTO Membership (StudentUserID, StartDate, EndDate, Fee)
SELECT UserID, DATEADD(DAY, -100, CAST(GETDATE() AS DATE)), DATEADD(DAY, 265, CAST(GETDATE() AS DATE)), 150.00
FROM Users WHERE Email = N'omar@smartlib.com';

INSERT INTO Membership (StudentUserID, StartDate, EndDate, Fee)
SELECT UserID, DATEADD(DAY, -30, CAST(GETDATE() AS DATE)), DATEADD(DAY, 335, CAST(GETDATE() AS DATE)), 150.00
FROM Users WHERE Email = N'sara@smartlib.com';

-- Books (one row per copy)
INSERT INTO Book (Title, Author, ISBN, Shelf, Aisle, Status) VALUES
 (N'Introduction to Algorithms',                        N'Cormen, Leiserson, Rivest, Stein', N'9780262046305', N'A1', N'1', N'Available'),  -- 1
 (N'Clean Code',                                        N'Robert C. Martin',                 N'9780132350884', N'A1', N'2', N'Available'),  -- 2
 (N'Artificial Intelligence: A Modern Approach',        N'Russell and Norvig',               N'9780134610993', N'B2', N'1', N'Available'),  -- 3
 (N'Artificial Intelligence: A Modern Approach',        N'Russell and Norvig',               N'9780134610993', N'B2', N'1', N'Available'),  -- 4
 (N'Python Crash Course',                               N'Eric Matthes',                     N'9781593279288', N'C1', N'3', N'Borrowed'),   -- 5 (Mohamed, active)
 (N'Database System Concepts',                          N'Silberschatz, Korth, Sudarshan',   N'9780078022159', N'C2', N'1', N'Borrowed'),   -- 6 (Omar, overdue)
 (N'Computer Networks',                                 N'Andrew S. Tanenbaum',              N'9780132126953', N'D1', N'2', N'Available'),  -- 7
 (N'Operating System Concepts',                         N'Silberschatz, Galvin, Gagne',      N'9781118063330', N'D2', N'1', N'Available'),  -- 8
 (N'Robotics: Modelling, Planning and Control',         N'Siciliano, Sciavicco, Villani',    N'9781846286414', N'E1', N'1', N'Available'),  -- 9 (returned late earlier)
 (N'The Pragmatic Programmer',                          N'Hunt and Thomas',                  N'9780135957059', N'E2', N'3', N'Available');  -- 10
GO

-- One QR/Barcode per copy. Code format: LIB + 6-digit BookID (unique).
INSERT INTO QRBarcode (BookID, Code)
SELECT BookID, N'LIB' + RIGHT(N'000000' + CAST(BookID AS NVARCHAR(6)), 6)
FROM Book;

-- Active loans
INSERT INTO Loan (StudentUserID, BookID, LibrarianUserID, BorrowDate, DueDate, ReturnDate, RenewCount, IsOverdue)
SELECT s.UserID, 5, l.UserID, DATEADD(DAY, -4, CAST(GETDATE() AS DATE)), DATEADD(DAY, 10, CAST(GETDATE() AS DATE)), NULL, 0, 0
FROM Users s CROSS JOIN Users l
WHERE s.Email = N'student@smartlib.com' AND l.Email = N'librarian@smartlib.com';

INSERT INTO Loan (StudentUserID, BookID, LibrarianUserID, BorrowDate, DueDate, ReturnDate, RenewCount, IsOverdue)
SELECT s.UserID, 6, l.UserID, DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), DATEADD(DAY, -6, CAST(GETDATE() AS DATE)), NULL, 0, 0
FROM Users s CROSS JOIN Users l
WHERE s.Email = N'omar@smartlib.com' AND l.Email = N'librarian@smartlib.com';

-- A past loan returned 6 days late; its fine (6 days x 2.00 EGP) is unpaid, so Omar is blocked from borrowing.
INSERT INTO Loan (StudentUserID, BookID, LibrarianUserID, BorrowDate, DueDate, ReturnDate, RenewCount, IsOverdue)
SELECT s.UserID, 9, l.UserID, DATEADD(DAY, -30, CAST(GETDATE() AS DATE)), DATEADD(DAY, -16, CAST(GETDATE() AS DATE)), DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), 0, 1
FROM Users s CROSS JOIN Users l
WHERE s.Email = N'omar@smartlib.com' AND l.Email = N'librarian@smartlib.com';

INSERT INTO Fine (LoanID, StudentUserID, Amount, IsPaid, FineDate)
SELECT LoanID, StudentUserID, 12.00, 0, DATEADD(DAY, -10, CAST(GETDATE() AS DATE))
FROM Loan WHERE BookID = 9 AND ReturnDate IS NOT NULL;

-- Reservation: Mohamed queued for "Database System Concepts" (currently on loan to Omar)
INSERT INTO Reservation (StudentUserID, BookID, ReservationDate, QueuePosition, Status)
SELECT s.UserID, 6, CAST(GETDATE() AS DATE), 1, N'Waiting'
FROM Users s WHERE s.Email = N'student@smartlib.com';

-- Resources
INSERT INTO Resource (Name, Type, AccessInfo) VALUES
 (N'Study Room A', N'StudyRoom', NULL),
 (N'Study Room B', N'StudyRoom', NULL),
 (N'Study Room C (group, up to 8)', N'StudyRoom', NULL),
 (N'IEEE Xplore Digital Library', N'DigitalResource', N'Open from the library portal (demo link: library portal > Databases).'),
 (N'SpringerLink eBooks', N'DigitalResource', N'Open from the library portal (demo link: library portal > eBooks).');

-- Sample booking for Mohamed tomorrow 10:00 to 12:00 in Study Room A
INSERT INTO Booking (StudentUserID, ResourceID, StartTime, EndTime, Status)
SELECT s.UserID, r.ResourceID,
       DATEADD(HOUR, 10, CAST(DATEADD(DAY, 1, CAST(GETDATE() AS DATE)) AS DATETIME)),
       DATEADD(HOUR, 12, CAST(DATEADD(DAY, 1, CAST(GETDATE() AS DATE)) AS DATETIME)),
       N'Confirmed'
FROM Users s CROSS JOIN Resource r
WHERE s.Email = N'student@smartlib.com' AND r.Name = N'Study Room A';

-- Welcome notifications
INSERT INTO Notification (StudentUserID, Message)
SELECT UserID, N'Welcome to the Smart Library! Your membership is active.'
FROM Users WHERE Email IN (N'student@smartlib.com', N'omar@smartlib.com', N'sara@smartlib.com');
GO

PRINT 'SmartLibraryDB created with demo data.';
PRINT 'Demo logins: student@smartlib.com / student123 | librarian@smartlib.com / librarian123 | owner@smartlib.com / owner123';
GO
