-- ============================================
-- Patient Activity Log (SQL Server)
-- ============================================
-- SQL Server equivalent of add-patient-activity-log.sql (which is SQLite-only).
-- Required by PatientActivityController / PatientActivityRepository and the
-- patient history timeline. Idempotent and additive.
-- Column types match Backend/Models/PatientActivityLog.cs (DateTime -> DATETIME2).
-- ============================================

IF OBJECT_ID('dbo.PatientActivityLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PatientActivityLog (
        ActivityID    INT IDENTITY(1,1) PRIMARY KEY,
        PatientID     INT NOT NULL,
        ScheduleID    INT NULL,
        ActivityDate  DATETIME2 NOT NULL,
        ActivityType  NVARCHAR(50) NOT NULL,   -- LATE, MISSED, RESCHEDULED, DISCHARGED, NOTE
        Reason        NVARCHAR(MAX) NULL,
        Details       NVARCHAR(MAX) NULL,
        RecordedBy    NVARCHAR(100) NULL,
        OldDateTime   DATETIME2 NULL,
        NewDateTime   DATETIME2 NULL,
        CreatedAt     DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_PatientActivityLog_Patients
            FOREIGN KEY (PatientID) REFERENCES dbo.Patients(PatientID),
        CONSTRAINT FK_PatientActivityLog_HDSchedule
            FOREIGN KEY (ScheduleID) REFERENCES dbo.HDSchedule(ScheduleID)
    );

    CREATE INDEX idx_patient_activity_patientid ON dbo.PatientActivityLog(PatientID);
    CREATE INDEX idx_patient_activity_date      ON dbo.PatientActivityLog(ActivityDate);
    CREATE INDEX idx_patient_activity_type      ON dbo.PatientActivityLog(ActivityType);

    PRINT 'PatientActivityLog table created.';
END
ELSE
BEGIN
    PRINT 'PatientActivityLog already exists, skipping.';
END
GO
