-- ============================================================
-- HD Scheduler sample test data: 10 patients + 10 HD sessions
-- ============================================================
-- Generated once from Backend/HDScheduler.db (the old SQLite dev DB).
-- Run by 07-load-test-data.ps1 (needs QUOTED_IDENTIFIER ON: sqlcmd -I).
-- Idempotent: a row is inserted only when its ID (or MRN) is not there
-- yet, so existing data is never overwritten. Session dates/flags are
-- reset afterwards by the .ps1, not here.
-- ============================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @p int = 0, @s int = 0;

SET IDENTITY_INSERT [Patients] ON;
IF NOT EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 1 OR [MRN] = N'MRN001')
BEGIN INSERT INTO [Patients] ([PatientID], [MRN], [Name], [Age], [Gender], [ContactNumber], [Address], [DialyserCount], [BloodTubingCount], [TotalDialysisCompleted], [DialysersPurchased], [BloodTubingPurchased], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'MRN001', N'John Doe', 45, N'Male', N'555-0101', N'123 Main St', 0, 0, 0, 0, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @p += 1; END
IF NOT EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 2 OR [MRN] = N'MRN002')
BEGIN INSERT INTO [Patients] ([PatientID], [MRN], [Name], [Age], [Gender], [ContactNumber], [Address], [DialyserCount], [BloodTubingCount], [TotalDialysisCompleted], [DialysersPurchased], [BloodTubingPurchased], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'MRN002', N'Jane Smith', 52, N'Female', N'555-0102', N'456 Oak Ave', 0, 0, 0, 0, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @p += 1; END
IF NOT EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 3 OR [MRN] = N'MRN003')
BEGIN INSERT INTO [Patients] ([PatientID], [MRN], [Name], [Age], [Gender], [ContactNumber], [Address], [DialyserCount], [BloodTubingCount], [TotalDialysisCompleted], [DialysersPurchased], [BloodTubingPurchased], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (3, N'MRN003', N'Robert Johnson', 38, N'Male', N'555-0103', N'789 Pine Rd', 0, 0, 0, 0, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @p += 1; END
IF NOT EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 4 OR [MRN] = N'MRN004')
BEGIN INSERT INTO [Patients] ([PatientID], [MRN], [Name], [Age], [Gender], [ContactNumber], [Address], [DialyserCount], [BloodTubingCount], [TotalDialysisCompleted], [DialysersPurchased], [BloodTubingPurchased], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (4, N'MRN004', N'Mary Williams', 61, N'Female', N'555-0104', N'321 Elm St', 0, 0, 0, 0, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @p += 1; END
IF NOT EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 5 OR [MRN] = N'MRN005')
BEGIN INSERT INTO [Patients] ([PatientID], [MRN], [Name], [Age], [Gender], [ContactNumber], [Address], [DialyserCount], [BloodTubingCount], [TotalDialysisCompleted], [DialysersPurchased], [BloodTubingPurchased], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (5, N'MRN005', N'James Brown', 47, N'Male', N'555-0105', N'654 Maple Dr', 0, 0, 0, 0, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @p += 1; END
IF NOT EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 6 OR [MRN] = N'MRN006')
BEGIN INSERT INTO [Patients] ([PatientID], [MRN], [Name], [Age], [Gender], [ContactNumber], [Address], [DialyserCount], [BloodTubingCount], [TotalDialysisCompleted], [DialysersPurchased], [BloodTubingPurchased], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (6, N'MRN006', N'Patricia Davis', 55, N'Female', N'555-0106', N'987 Cedar Ln', 0, 0, 0, 0, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @p += 1; END
IF NOT EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 7 OR [MRN] = N'MRN007')
BEGIN INSERT INTO [Patients] ([PatientID], [MRN], [Name], [Age], [Gender], [ContactNumber], [Address], [DialyserCount], [BloodTubingCount], [TotalDialysisCompleted], [DialysersPurchased], [BloodTubingPurchased], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (7, N'MRN007', N'Michael Wilson', 42, N'Male', N'555-0107', N'147 Birch Ave', 0, 0, 0, 0, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @p += 1; END
IF NOT EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 8 OR [MRN] = N'MRN008')
BEGIN INSERT INTO [Patients] ([PatientID], [MRN], [Name], [Age], [Gender], [ContactNumber], [Address], [DialyserCount], [BloodTubingCount], [TotalDialysisCompleted], [DialysersPurchased], [BloodTubingPurchased], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (8, N'MRN008', N'Linda Martinez', 59, N'Female', N'555-0108', N'258 Spruce St', 0, 0, 0, 0, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @p += 1; END
IF NOT EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 9 OR [MRN] = N'MRN009')
BEGIN INSERT INTO [Patients] ([PatientID], [MRN], [Name], [Age], [Gender], [ContactNumber], [Address], [DialyserCount], [BloodTubingCount], [TotalDialysisCompleted], [DialysersPurchased], [BloodTubingPurchased], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (9, N'MRN009', N'dhuva', 55, N'Female', N'555-0109', N'City Center', 0, 0, 0, 0, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @p += 1; END
IF NOT EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 10 OR [MRN] = N'MRN010')
BEGIN INSERT INTO [Patients] ([PatientID], [MRN], [Name], [Age], [Gender], [ContactNumber], [Address], [DialyserCount], [BloodTubingCount], [TotalDialysisCompleted], [DialysersPurchased], [BloodTubingPurchased], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (10, N'MRN010', N'sana', 48, N'Female', N'555-0110', N'Downtown', 0, 0, 0, 0, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @p += 1; END
SET IDENTITY_INSERT [Patients] OFF;

SET IDENTITY_INSERT [HDSchedule] ON;
IF NOT EXISTS (SELECT 1 FROM [HDSchedule] WHERE [ScheduleID] = 1) AND EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 1)
BEGIN INSERT INTO [HDSchedule] ([ScheduleID], [PatientID], [SessionDate], [DryWeight], [DialyserType], [DialyserReuseCount], [BloodTubingReuse], [BloodPressure], [BloodTestDone], [SlotID], [BedNumber], [IsMovedToHistory], [IsDischarged], [CreatedAt], [UpdatedAt]) VALUES (1, 1, N'2025-12-06', 65.5, N'HI', 0, 0, N'120/80', 0, 1, 1, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @s += 1; END
IF NOT EXISTS (SELECT 1 FROM [HDSchedule] WHERE [ScheduleID] = 2) AND EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 2)
BEGIN INSERT INTO [HDSchedule] ([ScheduleID], [PatientID], [SessionDate], [DryWeight], [DialyserType], [DialyserReuseCount], [BloodTubingReuse], [BloodPressure], [BloodTestDone], [SlotID], [BedNumber], [IsMovedToHistory], [IsDischarged], [CreatedAt], [UpdatedAt]) VALUES (2, 2, N'2025-12-06', 58.2, N'LO', 0, 0, N'130/85', 0, 1, 2, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @s += 1; END
IF NOT EXISTS (SELECT 1 FROM [HDSchedule] WHERE [ScheduleID] = 3) AND EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 3)
BEGIN INSERT INTO [HDSchedule] ([ScheduleID], [PatientID], [SessionDate], [DryWeight], [DialyserType], [DialyserReuseCount], [BloodTubingReuse], [BloodPressure], [BloodTestDone], [SlotID], [BedNumber], [IsMovedToHistory], [IsDischarged], [CreatedAt], [UpdatedAt]) VALUES (3, 3, N'2025-12-06', 72.0, N'HI', 0, 0, N'125/82', 0, 1, 3, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @s += 1; END
IF NOT EXISTS (SELECT 1 FROM [HDSchedule] WHERE [ScheduleID] = 4) AND EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 4)
BEGIN INSERT INTO [HDSchedule] ([ScheduleID], [PatientID], [SessionDate], [DryWeight], [DialyserType], [DialyserReuseCount], [BloodTubingReuse], [BloodPressure], [BloodTestDone], [SlotID], [BedNumber], [IsMovedToHistory], [IsDischarged], [CreatedAt], [UpdatedAt]) VALUES (4, 4, N'2025-12-06', 54.8, N'LO', 0, 0, N'118/75', 0, 2, 1, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @s += 1; END
IF NOT EXISTS (SELECT 1 FROM [HDSchedule] WHERE [ScheduleID] = 5) AND EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 5)
BEGIN INSERT INTO [HDSchedule] ([ScheduleID], [PatientID], [SessionDate], [DryWeight], [DialyserType], [DialyserReuseCount], [BloodTubingReuse], [BloodPressure], [BloodTestDone], [SlotID], [BedNumber], [IsMovedToHistory], [IsDischarged], [CreatedAt], [UpdatedAt]) VALUES (5, 5, N'2025-12-06', 68.5, N'HI', 0, 0, N'135/90', 0, 2, 2, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @s += 1; END
IF NOT EXISTS (SELECT 1 FROM [HDSchedule] WHERE [ScheduleID] = 6) AND EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 6)
BEGIN INSERT INTO [HDSchedule] ([ScheduleID], [PatientID], [SessionDate], [DryWeight], [DialyserType], [DialyserReuseCount], [BloodTubingReuse], [BloodPressure], [BloodTestDone], [SlotID], [BedNumber], [IsMovedToHistory], [IsDischarged], [CreatedAt], [UpdatedAt]) VALUES (6, 6, N'2025-12-06', 61.3, N'LO', 0, 0, N'128/84', 0, 2, 4, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @s += 1; END
IF NOT EXISTS (SELECT 1 FROM [HDSchedule] WHERE [ScheduleID] = 7) AND EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 7)
BEGIN INSERT INTO [HDSchedule] ([ScheduleID], [PatientID], [SessionDate], [DryWeight], [DialyserType], [DialyserReuseCount], [BloodTubingReuse], [BloodPressure], [BloodTestDone], [SlotID], [BedNumber], [IsMovedToHistory], [IsDischarged], [CreatedAt], [UpdatedAt]) VALUES (7, 7, N'2025-12-06', 70.2, N'HI', 0, 0, N'122/78', 0, 3, 1, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @s += 1; END
IF NOT EXISTS (SELECT 1 FROM [HDSchedule] WHERE [ScheduleID] = 8) AND EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 8)
BEGIN INSERT INTO [HDSchedule] ([ScheduleID], [PatientID], [SessionDate], [DryWeight], [DialyserType], [DialyserReuseCount], [BloodTubingReuse], [BloodPressure], [BloodTestDone], [SlotID], [BedNumber], [IsMovedToHistory], [IsDischarged], [CreatedAt], [UpdatedAt]) VALUES (8, 8, N'2025-12-06', 56.7, N'LO', 0, 0, N'132/88', 0, 3, 2, 0, 1, N'2025-12-06 15:51:52', N'2025-12-06 15:51:52'); SET @s += 1; END
IF NOT EXISTS (SELECT 1 FROM [HDSchedule] WHERE [ScheduleID] = 9) AND EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 9)
BEGIN INSERT INTO [HDSchedule] ([ScheduleID], [PatientID], [SessionDate], [DryWeight], [DialyserType], [DialyserReuseCount], [BloodTubingReuse], [BloodPressure], [BloodTestDone], [SlotID], [BedNumber], [IsMovedToHistory], [IsDischarged], [CreatedAt], [UpdatedAt]) VALUES (9, 9, N'2025-12-06', 58.0, N'LO', 0, 0, N'128/82', 0, 2, 3, 1, 1, N'2025-12-06 15:51:52', N'2025-12-06 16:00:38'); SET @s += 1; END
IF NOT EXISTS (SELECT 1 FROM [HDSchedule] WHERE [ScheduleID] = 10) AND EXISTS (SELECT 1 FROM [Patients] WHERE [PatientID] = 10)
BEGIN INSERT INTO [HDSchedule] ([ScheduleID], [PatientID], [SessionDate], [DryWeight], [DialyserType], [DialyserReuseCount], [BloodTubingReuse], [BloodPressure], [BloodTestDone], [SlotID], [BedNumber], [IsMovedToHistory], [IsDischarged], [CreatedAt], [UpdatedAt]) VALUES (10, 10, N'2025-12-06', 62.0, N'HI', 0, 0, N'125/80', 0, 2, 5, 1, 1, N'2025-12-06 15:51:52', N'2025-12-06 16:00:38'); SET @s += 1; END
SET IDENTITY_INSERT [HDSchedule] OFF;

COMMIT TRANSACTION;
PRINT CONCAT('Patients inserted: ', @p, '   HDSchedule rows inserted: ', @s);
