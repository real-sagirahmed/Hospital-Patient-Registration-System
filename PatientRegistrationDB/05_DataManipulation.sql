-- ============================================================
-- Job 02: Part 5 - Data Manipulation
-- Database: PatientRegistrationDB
-- ============================================================

USE PatientRegistrationDB;
GO

-- ============================================================
-- UPDATE: Update a patient's consultation fee
-- ============================================================
UPDATE Registration
SET    ConsultationFee = 2200.00
WHERE  PatientId = (SELECT PatientId FROM Patient WHERE PatientCode = 'P001');
GO

PRINT 'Consultation fee updated for P001.';
GO

-- ============================================================
-- DELETE: Delete a patient's record
-- (Delete registration first due to FK constraint, then patient)
-- ============================================================
DELETE FROM Registration
WHERE PatientId = (SELECT PatientId FROM Patient WHERE PatientCode = 'P011');

DELETE FROM Patient
WHERE PatientCode = 'P011';
GO

PRINT 'Patient P011 deleted.';
GO

-- ============================================================
-- RETRIEVE: Display updated records using the View
-- ============================================================
SELECT * FROM vw_PatientRegistrations
ORDER BY ConsultationFee DESC;
GO

-- Use stored procedure to verify the update
EXEC sp_GetPatientByCode @PatientCode = 'P001';
GO

PRINT 'Data manipulation complete.';
GO
