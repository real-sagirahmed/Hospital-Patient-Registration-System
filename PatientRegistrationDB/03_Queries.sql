-- ============================================================
-- Job 02: Part 3 - SQL Queries
-- Database: PatientRegistrationDB
-- ============================================================

USE PatientRegistrationDB;
GO

-- Query 1: Display all patient information
SELECT p.PatientCode, p.PatientName, p.Age, p.Gender, p.Phone, p.Address
FROM   Patient p
ORDER BY p.PatientName;
GO

-- Query 2: Display patients with their department names
SELECT p.PatientName, p.Age, d.DepartmentName, r.ConsultationFee, r.Priority,
       CASE WHEN r.IsAdmitted = 1 THEN 'Admitted' ELSE 'Discharged' END AS Status
FROM   Registration r
JOIN   Patient    p ON r.PatientId    = p.PatientId
JOIN   Department d ON r.DepartmentId = d.DepartmentId
ORDER BY p.PatientName;
GO

-- Query 3: Display patients who are Admitted
SELECT p.PatientName, d.DepartmentName, r.ConsultationFee, r.Priority, r.AdmissionDate
FROM   Registration r
JOIN   Patient    p ON r.PatientId    = p.PatientId
JOIN   Department d ON r.DepartmentId = d.DepartmentId
WHERE  r.IsAdmitted = 1;
GO

-- Query 4: Display patients who are Discharged
SELECT p.PatientName, d.DepartmentName, r.ConsultationFee, r.Priority
FROM   Registration r
JOIN   Patient    p ON r.PatientId    = p.PatientId
JOIN   Department d ON r.DepartmentId = d.DepartmentId
WHERE  r.IsAdmitted = 0;
GO

-- Query 5: Display patients with Priority 'Critical'
SELECT p.PatientName, d.DepartmentName, r.ConsultationFee, r.Notes
FROM   Registration r
JOIN   Patient    p ON r.PatientId    = p.PatientId
JOIN   Department d ON r.DepartmentId = d.DepartmentId
WHERE  r.Priority = 'Critical';
GO

-- Query 6: Display patients sorted by Patient Name
SELECT p.PatientName, d.DepartmentName, r.ConsultationFee, r.Priority
FROM   Registration r
JOIN   Patient    p ON r.PatientId    = p.PatientId
JOIN   Department d ON r.DepartmentId = d.DepartmentId
ORDER BY p.PatientName ASC;
GO

-- Query 7: Display patients sorted by Consultation Fee
SELECT p.PatientName, d.DepartmentName, r.ConsultationFee, r.Priority
FROM   Registration r
JOIN   Patient    p ON r.PatientId    = p.PatientId
JOIN   Department d ON r.DepartmentId = d.DepartmentId
ORDER BY r.ConsultationFee DESC;
GO

PRINT 'All queries executed successfully.';
GO
