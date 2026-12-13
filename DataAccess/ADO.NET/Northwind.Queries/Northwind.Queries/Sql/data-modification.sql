USE Northwind;
GO

-- explicit transactions
-- BEGIN TRANSACTION starts a transaction.
-- COMMIT TRANSACTION saves the changes.
-- ROLLBACK TRANSACTION undoes the changes.
BEGIN TRANSACTION;

UPDATE Products
SET UnitPrice = UnitPrice + 1
WHERE ProductID = 1;

COMMIT TRANSACTION;

BEGIN TRANSACTION;

UPDATE Products
SET UnitPrice = UnitPrice + 1
WHERE ProductID = 1;

ROLLBACK TRANSACTION;

SELECT ProductID, ProductName, UnitPrice
FROM Products
WHERE ProductID = 1;

-- error handling
BEGIN TRY
    SELECT 1 / 0 AS Result;
END TRY
BEGIN CATCH
    SELECT
        ERROR_NUMBER() AS ErrorNumber,
        ERROR_MESSAGE() AS ErrorMessage;
END CATCH;

BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE Products
    SET UnitPrice = UnitPrice + 1
    WHERE ProductID = 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;

-- legacy error handling
BEGIN TRANSACTION;

UPDATE Products
SET UnitPrice = UnitPrice + 1
WHERE ProductID = 1;

IF @@ERROR <> 0
BEGIN
    ROLLBACK TRANSACTION;
END
ELSE
BEGIN
    COMMIT TRANSACTION;
END;

SELECT ProductID, ProductName, UnitPrice
FROM Products
WHERE ProductID = 1;

-- inserting a new customer
IF NOT EXISTS (
    SELECT 1
    FROM Customers
    WHERE CustomerID = 'TEST'
)
INSERT INTO Customers (CustomerID, CompanyName, ContactName, Country)
    VALUES ('TEST', 'Test Company', 'John Doe', 'Spain');

SELECT CompanyName, ContactName 
FROM Customers
WHERE CustomerID = 'TEST'

-- inserting a new customer using data selected from Employees
INSERT INTO Customers
    (CustomerID, CompanyName, ContactName, ContactTitle,
     Address, City, Region, PostalCode, Country, Phone, Fax)
SELECT
    SUBSTRING(FirstName, 1, 3) + SUBSTRING(LastName, 1, 2),
    LastName,
    FirstName,
    NULL,
    Address,
    City,
    Region,
    PostalCode,
    Country,
    HomePhone,
    NULL
FROM Employees

SELECT CustomerID, CompanyName, ContactName, City, Country
FROM Customers
WHERE CustomerID IN (
    SELECT SUBSTRING(FirstName, 1, 3) + SUBSTRING(LastName, 1, 2)
    FROM Employees
)

-- insert a supplier 
INSERT INTO Suppliers (CompanyName, ContactName, Country)
VALUES ('Test Supplier', 'John Doe', 'Spain')

SELECT * FROM Suppliers WHERE CompanyName = 'Test Supplier'

-- insert a supplier using the default value for Fax
INSERT INTO Suppliers (CompanyName, ContactName, Country, Fax)
VALUES ('Test Supplier', 'John Doe', 'Spain', DEFAULT)

SELECT CompanyName, ContactName, Country, Fax
FROM Suppliers
WHERE CompanyName = 'Test Supplier'

GO

-- deleting rows added to Customers and Suppliers
DELETE FROM Customers
WHERE CustomerID = 'TEST'

DELETE FROM Customers
WHERE CustomerID IN (
    SELECT SUBSTRING(FirstName, 1, 3) + SUBSTRING(LastName, 1, 2)
    FROM Employees
)

DELETE FROM Suppliers
WHERE CompanyName = 'Test Supplier'

-- deleting orders older than six months
-- note: this may fail due to the FK constraint between Order and Order Details
--DELETE FROM Orders
--WHERE DATEDIFF(MONTH, ShippedDate, GETDATE()) >= 6
----WHERE ShippedDate <= DATEADD(MONTH, -6, GETDATE())

GO

-- deleting all rows from a table
-- note: TRUNCATE resets the IDENTITY seed value
-- note: this will throw an error due to a FK constraint bw Orders and Order Details
--TRUNCATE TABLE Orders

GO

-- updating all products
--UPDATE Products
--SET UnitPrice = UnitPrice * 1.1;

-- updating product with ID 1 (seen in the transactions above)
-- updating products based on other tables
UPDATE Products
SET UnitPrice = UnitPrice + 1
FROM Products
INNER JOIN Suppliers
ON Products.SupplierID = Suppliers.SupplierID
WHERE Suppliers.Country = 'USA'

-- same update using a subquery
--UPDATE Products
--SET UnitPrice = UnitPrice + 1
--WHERE SupplierID IN (
--                    SELECT SupplierID   
--                    FROM Suppliers
--                    WHERE Country = 'USA'
--                    )

GO