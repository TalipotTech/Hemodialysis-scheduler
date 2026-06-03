-- ============================================
-- Add Missed Appointment Tracking to HDSchedule (SQL Server)
-- ============================================
-- Mirrors Database/add-missed-appointment-columns.sql. Idempotent and additive.
-- Required by the missed-appointment tracking feature and Reports.
-- ============================================

-- Filtered index below requires QUOTED_IDENTIFIER ON; sqlcmd defaults it OFF.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.HDSchedule') AND name = 'IsMissed')
BEGIN
    ALTER TABLE dbo.HDSchedule
        ADD IsMissed BIT NOT NULL DEFAULT 0,
            MissedReason NVARCHAR(50) NULL,        -- 'Sick','Emergency','Transportation','Unknown','Other'
            MissedNotes NVARCHAR(500) NULL,
            MissedDateTime DATETIME NULL,
            MissedMarkedByUserID INT NULL,
            MissedResolvedDateTime DATETIME NULL,
            MissedResolvedByUserID INT NULL,
            MissedResolutionNotes NVARCHAR(500) NULL;
    PRINT 'Missed appointment tracking columns added.';
END
ELSE
BEGIN
    PRINT 'Missed appointment columns already exist, skipping.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_HDSchedule_IsMissed' AND object_id = OBJECT_ID('dbo.HDSchedule'))
BEGIN
    CREATE INDEX IX_HDSchedule_IsMissed ON dbo.HDSchedule(IsMissed, SessionDate) WHERE IsMissed = 1;
    PRINT 'Index IX_HDSchedule_IsMissed created.';
END
ELSE
BEGIN
    PRINT 'Index IX_HDSchedule_IsMissed already exists, skipping.';
END
GO
