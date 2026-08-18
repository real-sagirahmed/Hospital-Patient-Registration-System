-- ============================================================
-- Job 02: Part 4 - Database Objects
-- Database: PatientRegistrationDB
-- ============================================================

USE PatientRegistrationDB;
GO

-- ============================================================
-- VIEW: Patient registrations with department information
-- ============================================================
CREATE OR ALTER VIEW vw_PatientRegistrations AS
    SELECT
        r.RegistrationId,
        p.PatientCode,
        p.PatientName,
        p.Age,
        p.Gender,
        d.DepartmentName,
        r.ConsultationFee,
        r.AdmissionDate,
        CASE WHEN r.IsAdmitted = 1 THEN 'Admitted' ELSE 'Discharged' END AS Status,
        r.Priority,
        r.Notes
    FROM  Registration r
    JOIN  Patient    p ON r.PatientId    = p.PatientId
    JOIN  Department d ON r.DepartmentId = d.DepartmentId;
GO

-- Test the view
SELECT * FROM vw_PatientRegistrations;
GO

-- ============================================================
-- STORED PROCEDURE: Retrieve a patient's registration by PatientId
-- ============================================================
CREATE OR ALTER PROCEDURE sp_GetPatientByCode
    @PatientCode NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.PatientCode,
        p.PatientName,
        p.Age,
        p.Gender,
        d.DepartmentName,
        r.ConsultationFee,
        CASE WHEN r.IsAdmitted = 1 THEN 'Admitted' ELSE 'Discharged' END AS Status,
        r.Priority,
        r.AdmissionDate,
        r.Notes
    FROM  Registration r
    JOIN  Patient    p ON r.PatientId    = p.PatientId
    JOIN  Department d ON r.DepartmentId = d.DepartmentId
    WHERE p.PatientCode = @PatientCode;
END;
GO

-- Test the stored procedure
EXEC sp_GetPatientByCode @PatientCode = 'P001';
GO

-- ============================================================
-- SCALAR FUNCTION: Return a patient's priority based on fee
-- ============================================================
CREATE OR ALTER FUNCTION fn_GetPriorityByFee
    (@ConsultationFee DECIMAL(10,2))
RETURNS NVARCHAR(20)
AS
BEGIN
    DECLARE @Priority NVARCHAR(20);

    SET @Priority = CASE
        WHEN @ConsultationFee >= 2000 THEN 'Critical'
        WHEN @ConsultationFee >= 1500 THEN 'High'
        WHEN @ConsultationFee >= 800  THEN 'Medium'
        WHEN @ConsultationFee >= 400  THEN 'Low'
        ELSE 'Routine'
    END;

    RETURN @Priority;
END;
GO

-- Test the scalar function
SELECT dbo.fn_GetPriorityByFee(2500) AS Priority;
SELECT dbo.fn_GetPriorityByFee(700)  AS Priority;
GO

PRINT 'Database objects created successfully.';
GO
