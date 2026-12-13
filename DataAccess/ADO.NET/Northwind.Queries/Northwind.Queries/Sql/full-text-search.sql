USE Northwind
GO

-- Microsoft Full-Text Search provides more powerful text searches than LIKE and wildcards
-- it uses a Full-Text Index to efficiently search words and phrases in text columns

-- checking whether the Full-Text Search component is installed on the SQL Server instance
SELECT FULLTEXTSERVICEPROPERTY('IsFullTextInstalled')

-- checking whether Full-Text Search is enabled for the current database
SELECT DATABASEPROPERTYEX('Northwind', 'IsFullTextEnabled')

-- information about Full-Text catalogs
EXEC sp_help_fulltext_catalogs;

-- tables enabled for Full-Text indexing
EXEC sp_help_fulltext_tables

-- columns enabled for Full-Text indexing
EXEC sp_help_fulltext_columns
GO

-- create a Full-Text Catalog
CREATE FULLTEXT CATALOG NorthwindCatalog AS DEFAULT

SELECT * FROM sys.fulltext_catalogs

-- create a Full-Text Index on the ProductName column.
CREATE FULLTEXT INDEX ON Products
(
    ProductName LANGUAGE 1033 -- English
)
KEY INDEX PK_Products
ON NorthwindCatalog;

-- Full-Text queries (to be tested):

-- searching for products containing the "Tofu"
SELECT ProductID, ProductName, QuantityPerUnit
FROM Products
WHERE CONTAINS(ProductName, '"Tofu"')

SELECT ProductID, ProductName
FROM Products
WHERE FREETEXT(ProductName, 'Tofu')

GO