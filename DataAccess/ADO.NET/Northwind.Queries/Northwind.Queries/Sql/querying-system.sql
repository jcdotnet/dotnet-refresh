
USE Northwind
GO

/*
 * METADATA
 */

-- tables and views in the current database
SELECT TABLE_SCHEMA, TABLE_NAME, TABLE_TYPE
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';
-- WHERE TABLE_TYPE = 'BASE VIEW';

-- columns belonging to the orders table
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Orders';

-- primary key and foreign key information for the orders table
SELECT CONSTRAINT_NAME, COLUMN_NAME, TABLE_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_NAME = 'Orders';

-- constraint types defined for the orders table
SELECT CONSTRAINT_NAME, CONSTRAINT_TYPE
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
WHERE TABLE_NAME = 'Orders';

GO

/* 
 * DATABASE AND SERVER INFORMATION
 */

SELECT '--- DB AND SERVER INFO ---' AS [Section];

-- current database.
SELECT DB_NAME() AS CurrentDatabase;

-- SQL Server version
SELECT @@VERSION;

-- server properties such as version, edition and collation
SELECT
    SERVERPROPERTY('ProductVersion') AS ProductVersion,
    SERVERPROPERTY('Edition') AS Edition,
    SERVERPROPERTY('Collation') AS ServerCollation;

-- current session settings (language, date format, etc)
DBCC USEROPTIONS;

GO

/* 
 * SESSIONS AND DIAGNOSTICS
 */

SELECT '--- SESSIONS AND DIAGNOSTICS ---' AS [Section];

-- current SQL Server sessions and processes.
EXEC sp_who;

-- information about a specific database object.
EXEC sp_help 'Orders';

-- indexes defined on a specific table.
EXEC sp_helpindex 'Orders';