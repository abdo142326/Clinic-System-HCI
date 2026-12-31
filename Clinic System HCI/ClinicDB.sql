-- ClinicDB: creates the database, all tables and the seed data.
-- WARNING: running this file again deletes and rebuilds all the data.

IF DB_ID('ClinicDB') IS NULL
    CREATE DATABASE ClinicDB;
GO

USE ClinicDB;
GO

-- 1. Remove old copies (linked tables first)
DROP TABLE IF EXISTS Payments;
DROP TABLE IF EXISTS Appointments;
DROP TABLE IF EXISTS Patients;
DROP TABLE IF EXISTS Doctors;
DROP TABLE IF EXISTS Departments;
GO

-- 2. Tables
CREATE TABLE Departments (
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Doctors (
    DoctorID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL UNIQUE,
    ConsultationFee DECIMAL(10,2) NOT NULL CHECK (ConsultationFee >= 0),
    DepartmentID INT NOT NULL,
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);

CREATE TABLE Patients (
    PatientID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Gender NVARCHAR(10) NOT NULL CHECK (Gender IN ('Male', 'Female')),
    DateOfBirth DATE NOT NULL
);

CREATE TABLE Appointments (
    AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
    PatientID INT NOT NULL,
    DoctorID INT NOT NULL,
    AppointmentDate DATETIME NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Scheduled'
        CHECK (Status IN ('Scheduled', 'Completed', 'Cancelled')),
    Notes NVARCHAR(255) NULL,
    FOREIGN KEY (PatientID) REFERENCES Patients(PatientID),
    FOREIGN KEY (DoctorID) REFERENCES Doctors(DoctorID)
);

CREATE TABLE Payments (
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    AppointmentID INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL CHECK (Amount > 0),
    PaymentDate DATE NOT NULL,
    Method NVARCHAR(20) NOT NULL CHECK (Method IN ('Cash', 'Card')),
    FOREIGN KEY (AppointmentID) REFERENCES Appointments(AppointmentID)
);
GO

-- 3. Seed data
INSERT INTO Departments (Name) VALUES
('Cardiology'), ('Dermatology'), ('Pediatrics'), ('Orthopedics'), ('Neurology'),
('Dentistry'), ('Ophthalmology'), ('ENT'), ('Internal Medicine'), ('Gynecology'),
('Urology'), ('Psychiatry'), ('Radiology'), ('Physiotherapy'), ('Nutrition');

INSERT INTO Doctors (FullName, Phone, ConsultationFee, DepartmentID) VALUES
('Sara Mahmoud', '01000000001', 400, 1),
('Omar Khaled', '01000000002', 350, 1),
('Mona Adel', '01000000003', 300, 2),
('Youssef Nabil', '01000000004', 250, 3),
('Heba Samir', '01000000005', 250, 3),
('Karim Fathy', '01000000006', 350, 4),
('Nour Hassan', '01000000007', 450, 5),
('Tarek Ali', '01000000008', 300, 6),
('Dina Mostafa', '01000000009', 300, 7),
('Amr Saeed', '01000000010', 250, 8),
('Laila Ibrahim', '01000000011', 300, 9),
('Rania Fouad', '01000000012', 350, 10),
('Hany Gamal', '01000000013', 350, 11),
('Salma Refaat', '01000000014', 400, 12),
('Mostafa Zaki', '01000000015', 200, 14);

INSERT INTO Patients (FullName, Phone, Gender, DateOfBirth) VALUES
('Ahmed Hassan', '01100000001', 'Male', '1990-03-12'),
('Fatma Ali', '01100000002', 'Female', '1985-07-25'),
('Mahmoud Said', '01100000003', 'Male', '1978-11-02'),
('Aya Mohamed', '01100000004', 'Female', '2001-01-18'),
('Khaled Ibrahim', '01100000005', 'Male', '1969-05-30'),
('Mariam George', '01100000006', 'Female', '1995-09-14'),
('Hassan Omar', '01100000007', 'Male', '2015-04-08'),
('Nada Tarek', '01100000008', 'Female', '1999-12-21'),
('Ali Mostafa', '01100000009', 'Male', '1982-02-17'),
('Yasmin Adel', '01100000010', 'Female', '1993-06-06'),
('Mina Samy', '01100000011', 'Male', '1988-10-27'),
('Reem Ashraf', '01100000012', 'Female', '2018-08-15'),
('Sherif Kamal', '01100000013', 'Male', '1974-03-03'),
('Hana Wael', '01100000014', 'Female', '2004-07-11'),
('Ibrahim Yehia', '01100000015', 'Male', '1960-01-29');

-- 120 appointments: 110 past (Sep-Dec 2026) and 10 scheduled (Jan 2027)
DECLARE @i INT = 1, @seed FLOAT = RAND(42);
DECLARE @PatientID INT, @DoctorID INT, @Day INT, @Hour INT;

WHILE @i <= 120
BEGIN
    SET @PatientID = 1 + FLOOR(RAND() * 15);
    SET @DoctorID = 1 + FLOOR(RAND() * 15);
    SET @Day = FLOOR(RAND() * 118);
    SET @Hour = 9 + FLOOR(RAND() * 8);

    IF @i <= 110
        INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, Status)
        VALUES (@PatientID, @DoctorID,
                DATEADD(HOUR, @Hour, DATEADD(DAY, @Day, '20260901')),
                CASE WHEN @i % 6 = 0 THEN 'Cancelled' ELSE 'Completed' END);
    ELSE
        INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, Status)
        VALUES (@PatientID, @DoctorID,
                DATEADD(HOUR, @Hour, DATEADD(DAY, @i - 110, '20270101')),
                'Scheduled');

    SET @i = @i + 1;
END;

-- One payment for each completed appointment, using the doctor's fee
INSERT INTO Payments (AppointmentID, Amount, PaymentDate, Method)
SELECT a.AppointmentID, d.ConsultationFee, CAST(a.AppointmentDate AS DATE),
       CASE WHEN a.AppointmentID % 3 = 0 THEN 'Card' ELSE 'Cash' END
FROM Appointments a
JOIN Doctors d ON d.DoctorID = a.DoctorID
WHERE a.Status = 'Completed';
GO

-- 4. Check: expected 15, 15, 15, 120, 92
SELECT
    (SELECT COUNT(*) FROM Departments) AS Departments,
    (SELECT COUNT(*) FROM Doctors) AS Doctors,
    (SELECT COUNT(*) FROM Patients) AS Patients,
    (SELECT COUNT(*) FROM Appointments) AS Appointments,
    (SELECT COUNT(*) FROM Payments) AS Payments;
