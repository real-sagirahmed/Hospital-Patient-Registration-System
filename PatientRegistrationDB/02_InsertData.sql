-- ============================================================
-- Job 02: Part 2 - Data Entry
-- Database: PatientRegistrationDB
-- ============================================================

USE PatientRegistrationDB;
GO

-- ============================================================
-- Insert at least 5 Departments
-- ============================================================
INSERT INTO Department (DepartmentName, Location, HeadDoctor) VALUES
    ('Cardiology',    'Block A, Floor 2', 'Dr. Rahman'),
    ('Neurology',     'Block B, Floor 3', 'Dr. Hossain'),
    ('Orthopedics',   'Block C, Floor 1', 'Dr. Karim'),
    ('Pediatrics',    'Block D, Floor 2', 'Dr. Akter'),
    ('General',       'Block A, Floor 1', 'Dr. Islam'),
    ('Emergency',     'Block E, Ground',  'Dr. Chowdhury');
GO

-- ============================================================
-- Insert at least 10 Patients
-- ============================================================
INSERT INTO Patient (PatientCode, PatientName, Age, Gender, Phone, Address) VALUES
    ('P001', 'Ahmed Ali',       45, 'Male',   '01711000001', 'Dhaka, Mirpur'),
    ('P002', 'Fatema Begum',    32, 'Female', '01711000002', 'Dhaka, Dhanmondi'),
    ('P003', 'Karim Uddin',     60, 'Male',   '01711000003', 'Chittagong'),
    ('P004', 'Nasrin Akter',    28, 'Female', '01711000004', 'Sylhet'),
    ('P005', 'Jamal Hossain',   55, 'Male',   '01711000005', 'Rajshahi'),
    ('P006', 'Ruma Khatun',     40, 'Female', '01711000006', 'Dhaka, Gulshan'),
    ('P007', 'Rafiq Islam',     70, 'Male',   '01711000007', 'Khulna'),
    ('P008', 'Shirin Sultana',  35, 'Female', '01711000008', 'Comilla'),
    ('P009', 'Mizanur Rahman',  50, 'Male',   '01711000009', 'Barisal'),
    ('P010', 'Laila Begum',     22, 'Female', '01711000010', 'Dhaka, Uttara'),
    ('P011', 'Farhan Ahmed',    15, 'Male',   '01711000011', 'Mymensingh');
GO

-- ============================================================
-- Insert Registration records for each patient
-- ============================================================
INSERT INTO Registration (PatientId, DepartmentId, ConsultationFee, IsAdmitted, Priority, Notes) VALUES
    (1,  1, 1500.00, 1, 'Critical', 'Heart condition'),
    (2,  3, 800.00,  1, 'Medium',   'Knee injury'),
    (3,  2, 2000.00, 1, 'High',     'Brain scan required'),
    (4,  4, 500.00,  0, 'Routine',  'Regular checkup'),
    (5,  1, 1800.00, 1, 'High',     'Chest pain'),
    (6,  5, 400.00,  0, 'Low',      'Minor fever'),
    (7,  2, 2500.00, 1, 'Critical', 'Stroke patient'),
    (8,  3, 700.00,  0, 'Medium',   'Back pain'),
    (9,  1, 1200.00, 1, 'High',     'Blood pressure'),
    (10, 4, 300.00,  0, 'Routine',  'Vaccine'),
    (11, 6, 5000.00, 1, 'Critical', 'Accident emergency');
GO

PRINT 'Data inserted successfully.';
GO
