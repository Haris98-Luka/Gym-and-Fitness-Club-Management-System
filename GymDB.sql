/* =====================================================================
   GYM AND FITNESS CLUB MANAGEMENT SYSTEM - DATABASE SCRIPT (SQL Server)

   Tables: MembershipPlans, Trainers, Members, Fees, Equipment, Attendance, GymClasses

   HOW TO RUN
   1) Open this file in SQL Server Management Studio (SSMS).
   2) Press F5 (Execute). The whole file runs top to bottom.

   If GymDB already exists, delete it first (close the app before that):
       USE master;
       DROP DATABASE GymDB;

   About "GO": it is not SQL. It is just a word that tells SSMS
   "run everything above this line first, then continue". Leave it as it is.
   ===================================================================== */

CREATE DATABASE GymDB;
GO

USE GymDB;
GO


/* ---------------------------------------------------------------------
   1) TABLES
   PRIMARY KEY  = the unique id of a row
   IDENTITY     = the id is generated automatically (1, 2, 3 ...)
   FOREIGN KEY  = connects a table to another table
   --------------------------------------------------------------------- */

-- Login users (the app creates this table and the first user by itself)
CREATE TABLE Users (
    UserId          INT IDENTITY(1,1) PRIMARY KEY,
    UserName        VARCHAR(50)   NOT NULL UNIQUE,
    PasswordSalt    VARCHAR(50)   NOT NULL,
    PasswordHash    VARCHAR(100)  NOT NULL,
    AnswerSalt      VARCHAR(50)   NULL,
    AnswerHash      VARCHAR(100)  NULL
);

CREATE TABLE MembershipPlans (
    PlanId          INT IDENTITY(1,1) PRIMARY KEY,
    PlanName        VARCHAR(50)   NOT NULL,
    DurationMonths  INT           NOT NULL,
    Price           DECIMAL(10,2) NOT NULL,
    Description     VARCHAR(200)  NOT NULL
);

CREATE TABLE Trainers (
    TrainerId       INT IDENTITY(1,1) PRIMARY KEY,
    FullName        VARCHAR(100)  NOT NULL,
    Phone           VARCHAR(20)   NOT NULL,
    Specialization  VARCHAR(100)  NOT NULL,
    Salary          DECIMAL(10,2) NOT NULL,
    JoinDate        DATE          NOT NULL
);

CREATE TABLE Members (
    MemberId        INT IDENTITY(1,1) PRIMARY KEY,
    FullName        VARCHAR(100)  NOT NULL,
    Gender          VARCHAR(10)   NOT NULL,
    Age             INT           NOT NULL,
    Phone           VARCHAR(20)   NOT NULL,
    Email           VARCHAR(100)  NOT NULL,
    JoinDate        DATE          NOT NULL,
    PlanId          INT           NOT NULL,
    TrainerId       INT           NOT NULL,
    Status          VARCHAR(20)   NOT NULL,
    FOREIGN KEY (PlanId)    REFERENCES MembershipPlans(PlanId),
    FOREIGN KEY (TrainerId) REFERENCES Trainers(TrainerId)
);

-- ON DELETE CASCADE: when a member is deleted, his fees / attendance rows are deleted too.
CREATE TABLE Fees (
    FeeId           INT IDENTITY(1,1) PRIMARY KEY,
    MemberId        INT           NOT NULL,
    Amount          DECIMAL(10,2) NOT NULL,
    PaymentDate     DATE          NOT NULL,
    PaymentMethod   VARCHAR(30)   NOT NULL,
    Status          VARCHAR(20)   NOT NULL,
    ForMonth        VARCHAR(30)   NOT NULL,
    FOREIGN KEY (MemberId) REFERENCES Members(MemberId) ON DELETE CASCADE
);

CREATE TABLE Equipment (
    EquipmentId     INT IDENTITY(1,1) PRIMARY KEY,
    EquipmentName   VARCHAR(100)  NOT NULL,
    Category        VARCHAR(30)   NOT NULL,
    Quantity        INT           NOT NULL,
    PurchaseDate    DATE          NOT NULL,
    Cost            DECIMAL(10,2) NOT NULL,
    Status          VARCHAR(20)   NOT NULL
);

CREATE TABLE Attendance (
    AttendanceId    INT IDENTITY(1,1) PRIMARY KEY,
    MemberId        INT           NOT NULL,
    AttendDate      DATE          NOT NULL,
    CheckIn         VARCHAR(10)   NOT NULL,
    CheckOut        VARCHAR(10)   NOT NULL,
    FOREIGN KEY (MemberId) REFERENCES Members(MemberId) ON DELETE CASCADE
);

CREATE TABLE GymClasses (
    ClassId         INT IDENTITY(1,1) PRIMARY KEY,
    ClassName       VARCHAR(60)   NOT NULL,
    TrainerId       INT           NOT NULL,
    ClassDay        VARCHAR(12)   NOT NULL,
    StartTime       VARCHAR(10)   NOT NULL,
    DurationMin     INT           NOT NULL,
    Capacity        INT           NOT NULL,
    FOREIGN KEY (TrainerId) REFERENCES Trainers(TrainerId)
);


/* ---------------------------------------------------------------------
   2) SAMPLE DATA
   --------------------------------------------------------------------- */

INSERT INTO MembershipPlans (PlanName, DurationMonths, Price, Description) VALUES
('Basic',    1,  3000,  'Gym access + locker (1 month)'),
('Silver',   3,  8000,  'Gym + cardio zone (3 months)'),
('Gold',     6, 15000,  'Gym + cardio + trainer guidance (6 months)'),
('Platinum', 12, 27000, 'All access + diet plan + personal training (12 months)');

INSERT INTO Trainers (FullName, Phone, Specialization, Salary, JoinDate) VALUES
('Kamran Butt',     '0300-1112233', 'Bodybuilding',          60000, '2024-02-01'),
('Rizwan Saeed',    '0321-2223344', 'Strength & Powerlifting', 65000, '2023-08-15'),
('Mehwish Anwar',   '0333-3334455', 'Yoga & Cardio',         50000, '2024-05-20'),
('Faisal Chaudhry', '0345-4445566', 'CrossFit',              58000, '2025-01-10'),
('Naveed Akhtar',   '0312-5556677', 'Weight Loss & Fitness', 55000, '2025-06-01');

INSERT INTO Members (FullName, Gender, Age, Phone, Email, JoinDate, PlanId, TrainerId, Status) VALUES
('Ali Raza',        'Male',   25, '0300-7000001', 'ali.raza@gmail.com',       '2026-06-10', 3, 1, 'Active'),
('Ayesha Khan',     'Female', 23, '0301-7000002', 'ayesha.khan@gmail.com',    '2026-09-01', 2, 3, 'Active'),
('Hamza Tariq',     'Male',   28, '0302-7000003', 'hamza.tariq@gmail.com',    '2026-02-15', 4, 2, 'Active'),
('Sana Malik',      'Female', 30, '0303-7000004', 'sana.malik@gmail.com',     '2026-03-05', 1, 3, 'Expired'),
('Usman Ghani',     'Male',   32, '0304-7000005', 'usman.ghani@gmail.com',    '2026-07-20', 3, 1, 'Active'),
('Fatima Noor',     'Female', 21, '0305-7000006', 'fatima.noor@gmail.com',    '2026-10-02', 2, 4, 'Active'),
('Bilal Ahmed',     'Male',   27, '0306-7000007', 'bilal.ahmed@gmail.com',    '2026-05-12', 1, 5, 'Frozen'),
('Zainab Ali',      'Female', 26, '0307-7000008', 'zainab.ali@gmail.com',     '2026-01-25', 4, 4, 'Active'),
('Hassan Mehmood',  'Male',   35, '0308-7000009', 'hassan.mehmood@gmail.com', '2026-11-03', 2, 2, 'Active'),
('Danish Iqbal',    'Male',   24, '0309-7000010', 'danish.iqbal@gmail.com',   '2026-08-18', 3, 5, 'Active');

INSERT INTO Fees (MemberId, Amount, PaymentDate, PaymentMethod, Status, ForMonth) VALUES
(1,  15000, '2026-06-10', 'Cash',          'Paid',    'June 2026'),
(2,   8000, '2026-09-01', 'EasyPaisa',     'Paid',    'September 2026'),
(3,  27000, '2026-02-15', 'Bank Transfer', 'Paid',    'February 2026'),
(4,   3000, '2026-03-05', 'Cash',          'Pending', 'March 2026'),
(5,  15000, '2026-07-20', 'Card',          'Paid',    'July 2026'),
(6,   8000, '2026-10-02', 'JazzCash',      'Paid',    'October 2026'),
(7,   3000, '2026-05-12', 'Cash',          'Pending', 'May 2026'),
(8,  27000, '2026-01-25', 'Card',          'Paid',    'January 2026'),
(9,   8000, '2026-11-03', 'EasyPaisa',     'Pending', 'November 2026'),
(10, 15000, '2026-08-18', 'Cash',          'Paid',    'August 2026');

INSERT INTO Equipment (EquipmentName, Category, Quantity, PurchaseDate, Cost, Status) VALUES
('Treadmill Pro 3000',      'Cardio',       6,  '2024-03-10', 540000, 'Working'),
('Spin Bike',               'Cardio',       8,  '2024-03-10', 240000, 'Working'),
('Elliptical Cross Trainer','Cardio',       4,  '2024-06-22', 320000, 'Maintenance'),
('Olympic Barbell Set',     'Free Weights', 10, '2023-09-05', 180000, 'Working'),
('Dumbbell Rack (5-50 kg)', 'Free Weights', 2,  '2023-09-05', 260000, 'Working'),
('Smith Machine',           'Strength',     2,  '2024-01-18', 410000, 'Working'),
('Leg Press Machine',       'Strength',     2,  '2024-01-18', 380000, 'Out of Order'),
('Cable Crossover',         'Strength',     1,  '2025-02-12', 450000, 'Working'),
('Battle Ropes & Kettlebells','Functional', 12, '2025-04-03', 95000,  'Working'),
('Yoga Mats & Resistance Bands','Accessories', 40, '2025-05-15', 60000, 'Working');

INSERT INTO Attendance (MemberId, AttendDate, CheckIn, CheckOut) VALUES
(1,  '2026-12-07', '06:30 AM', '08:00 AM'),
(2,  '2026-12-07', '05:00 PM', '06:15 PM'),
(3,  '2026-12-07', '07:00 PM', '08:30 PM'),
(5,  '2026-12-08', '06:00 AM', '07:20 AM'),
(6,  '2026-12-08', '06:30 PM', '07:45 PM'),
(8,  '2026-12-08', '08:00 PM', '09:30 PM'),
(1,  '2026-12-09', '06:30 AM', '07:50 AM'),
(9,  '2026-12-09', '05:30 PM', '07:00 PM'),
(10, '2026-12-09', '07:15 PM', '08:20 PM'),
(3,  '2026-12-10', '07:00 PM', '08:40 PM'),
(2,  '2026-12-10', '05:10 PM', '06:20 PM'),
(6,  '2026-12-10', '06:40 PM', '');

INSERT INTO GymClasses (ClassName, TrainerId, ClassDay, StartTime, DurationMin, Capacity) VALUES
('Morning Yoga',       3, 'Monday',    '06:00 AM', 60, 20),
('CrossFit WOD',       4, 'Tuesday',   '07:00 AM', 60, 15),
('Powerlifting Basics',2, 'Wednesday', '06:00 PM', 75, 12),
('Cardio Blast',       3, 'Thursday',  '06:30 AM', 45, 25),
('Bodybuilding Split', 1, 'Friday',    '07:00 PM', 90, 15),
('Weight Loss Camp',   5, 'Saturday',  '08:00 AM', 60, 30),
('HIIT Circuit',       4, 'Saturday',  '05:00 PM', 45, 20),
('Stretch & Recovery', 3, 'Sunday',    '10:00 AM', 40, 20);


/* ---------------------------------------------------------------------
   3) PRACTICE QUERIES (run one at a time: select the lines, then press F5)
   --------------------------------------------------------------------- */

-- Show all rows of a table
SELECT * FROM Members;

-- Only some columns
SELECT FullName, Phone FROM Members;

-- Filter rows with WHERE
SELECT * FROM Members WHERE Status = 'Active';
SELECT * FROM Fees WHERE Status = 'Pending';

-- Sort the result
SELECT * FROM Trainers ORDER BY Salary DESC;

-- Count rows
SELECT COUNT(*) FROM Members;

-- Add up a column
SELECT SUM(Amount) FROM Fees WHERE Status = 'Paid';

-- Equipment that needs attention
SELECT EquipmentName, Status FROM Equipment WHERE Status <> 'Working';

-- JOIN: show the plan name instead of the PlanId number
SELECT Members.FullName, MembershipPlans.PlanName
FROM Members
JOIN MembershipPlans ON Members.PlanId = MembershipPlans.PlanId;

-- Insert, update and delete one row
INSERT INTO Trainers (FullName, Phone, Specialization, Salary, JoinDate)
VALUES ('Test Trainer', '0300-0000000', 'Yoga', 40000, '2026-12-01');

UPDATE Trainers SET Salary = 45000 WHERE FullName = 'Test Trainer';

DELETE FROM Trainers WHERE FullName = 'Test Trainer';
