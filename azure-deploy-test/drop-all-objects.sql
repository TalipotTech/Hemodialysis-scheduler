-- ============================================================
-- Empties the CURRENT database: drops every user foreign key, view,
-- procedure, function and table. Used only by 09-restore-database.ps1
-- (Azure target) right before importing a .bacpac, which needs an
-- empty database. The database itself and its settings are kept.
-- ============================================================
SET NOCOUNT ON;

DECLARE @sql nvarchar(max);

-- 1. Foreign keys (so tables can be dropped in any order)
SET @sql = N'';
SELECT @sql += N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name)
             + N' DROP CONSTRAINT ' + QUOTENAME(f.name) + N';' + CHAR(10)
FROM sys.foreign_keys f JOIN sys.tables t ON t.object_id = f.parent_object_id;
EXEC sp_executesql @sql;

-- 2. Views, procedures, functions
SET @sql = N'';
SELECT @sql += N'DROP ' + CASE o.type WHEN 'V' THEN N'VIEW' WHEN 'P' THEN N'PROCEDURE' ELSE N'FUNCTION' END
             + N' ' + QUOTENAME(SCHEMA_NAME(o.schema_id)) + N'.' + QUOTENAME(o.name) + N';' + CHAR(10)
FROM sys.objects o
WHERE o.is_ms_shipped = 0 AND o.type IN ('V', 'P', 'FN', 'IF', 'TF');
EXEC sp_executesql @sql;

-- 3. Tables
SET @sql = N'';
SELECT @sql += N'DROP TABLE ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name) + N';' + CHAR(10)
FROM sys.tables t WHERE t.is_ms_shipped = 0;
EXEC sp_executesql @sql;

DECLARE @left int = (SELECT COUNT(*) FROM sys.objects WHERE is_ms_shipped = 0 AND type IN ('U', 'V', 'P', 'FN', 'IF', 'TF'));
PRINT CONCAT('Objects remaining: ', @left);
IF @left > 0 RAISERROR('Database is not empty after cleanup.', 16, 1);
