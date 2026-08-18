

CREATE DATABASE PatientRegistrationDB;
GO

USE PatientRegistrationDB;
GO

-- Table 1: Department
CREATE TABLE Department (
    DepartmentId   INT           PRIMARY KEY IDENTITY(1,1),
    DepartmentName NVARCHAR(100) NOT NULL,
    Location       NVARCHAR(100),
    HeadDoctor     NVARCHAR(100)
);
GO

-- Table 2: Patient
CREATE TABLE Patient (
    PatientId   INT           PRIMARY KEY IDENTITY(1,1),
    PatientCode NVARCHAR(20)  NOT NULL UNIQUE,
    PatientName NVARCHAR(100) NOT NULL,
    Age         INT           NOT NULL CHECK (Age > 0 AND Age <= 150),
    Gender      NVARCHAR(10),
    Phone       NVARCHAR(20),
    Address     NVARCHAR(200)
);
GO

-- Table 3: Registration (FK to Department and Patient)
CREATE TABLE Registration (
    RegistrationId   INT           PRIMARY KEY IDENTITY(1,1),
    PatientId        INT           NOT NULL,
    DepartmentId     INT           NOT NULL,
    ConsultationFee  DECIMAL(10,2) NOT NULL CHECK (ConsultationFee > 0),
    AdmissionDate    DATETIME      DEFAULT GETDATE(),
    IsAdmitted       BIT           NOT NULL DEFAULT 1,
    DischargeDate    DATETIME      NULL,
    Priority         NVARCHAR(20)  NOT NULL CHECK (Priority IN ('Critical','High','Medium','Low','Routine')),
    Notes            NVARCHAR(500),

    CONSTRAINT FK_Registration_Patient    FOREIGN KEY (PatientId)    REFERENCES Patient(PatientId),
    CONSTRAINT FK_Registration_Department FOREIGN KEY (DepartmentId) REFERENCES Department(DepartmentId)
);
GO
