-- ============================================
-- Hospital Configuration (SQL Server)
-- ============================================
-- SQL Server equivalent of Database/16_AddHospitalConfiguration.sql (SQLite-only).
-- Required by ConfigurationController and BedFormatterService (bed naming).
-- BedFormatterService.GetConfigurationAsync() queries this table with no
-- try/catch, so the table must exist or bed-naming calls throw. Idempotent.
-- ============================================

IF OBJECT_ID('dbo.HospitalConfiguration', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HospitalConfiguration (
        ConfigID    INT IDENTITY(1,1) PRIMARY KEY,
        ConfigKey   NVARCHAR(100) NOT NULL UNIQUE,
        ConfigValue NVARCHAR(MAX) NOT NULL,
        Description NVARCHAR(500) NULL,
        IsActive    BIT NOT NULL DEFAULT 1,
        CreatedAt   DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt   DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
    PRINT 'HospitalConfiguration table created.';
END
ELSE
BEGIN
    PRINT 'HospitalConfiguration already exists, skipping.';
END
GO

-- Seed default bed-naming configuration (each row inserted only if missing)
IF NOT EXISTS (SELECT 1 FROM dbo.HospitalConfiguration WHERE ConfigKey = 'BedNamingPattern')
    INSERT INTO dbo.HospitalConfiguration (ConfigKey, ConfigValue, Description)
    VALUES ('BedNamingPattern', 'NUMERIC', 'Bed naming format: NUMERIC, PREFIXED_NUMERIC, ALPHA_NUMERIC, ALPHABETIC, CUSTOM');

IF NOT EXISTS (SELECT 1 FROM dbo.HospitalConfiguration WHERE ConfigKey = 'BedPrefix')
    INSERT INTO dbo.HospitalConfiguration (ConfigKey, ConfigValue, Description)
    VALUES ('BedPrefix', 'Bed', 'Prefix for bed names (used with PREFIXED_NUMERIC or CUSTOM)');

IF NOT EXISTS (SELECT 1 FROM dbo.HospitalConfiguration WHERE ConfigKey = 'BedsPerGroup')
    INSERT INTO dbo.HospitalConfiguration (ConfigKey, ConfigValue, Description)
    VALUES ('BedsPerGroup', '5', 'Number of beds per letter group (used with ALPHA_NUMERIC pattern)');

IF NOT EXISTS (SELECT 1 FROM dbo.HospitalConfiguration WHERE ConfigKey = 'BedCustomFormat')
    INSERT INTO dbo.HospitalConfiguration (ConfigKey, ConfigValue, Description)
    VALUES ('BedCustomFormat', 'Bed {n}', 'Custom format string: {n}=number, {a}=letter, {g}=group');
GO

PRINT 'HospitalConfiguration defaults ensured.';
GO
