-- ============================================
-- Add PreferredSlotID to Patients (SQL Server)
-- ============================================
-- Mirrors Database/add-preferred-slot-column.sql. Idempotent and additive.
-- Required by PatientRepository (GetAll/Update/Search all SELECT p.PreferredSlotID);
-- its absence causes GET /api/Patients to fail with "Invalid column name".
-- ============================================

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Patients' AND COLUMN_NAME = 'PreferredSlotID'
)
BEGIN
    ALTER TABLE dbo.Patients ADD PreferredSlotID INT NULL;
    PRINT 'PreferredSlotID column added to Patients.';
END
ELSE
BEGIN
    PRINT 'PreferredSlotID already exists, skipping.';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Patients_PreferredSlotID')
BEGIN
    ALTER TABLE dbo.Patients
        ADD CONSTRAINT CK_Patients_PreferredSlotID
        CHECK (PreferredSlotID IS NULL OR (PreferredSlotID >= 1 AND PreferredSlotID <= 4));
    PRINT 'CK_Patients_PreferredSlotID constraint added.';
END
ELSE
BEGIN
    PRINT 'CK_Patients_PreferredSlotID already exists, skipping.';
END
GO
