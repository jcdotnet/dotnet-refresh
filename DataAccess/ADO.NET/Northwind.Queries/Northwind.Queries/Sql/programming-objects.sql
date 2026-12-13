USE Northwind
GO

-- sp_helptext displays the definition of an existing database object
-- EXEC sp_helptext 'dbo.ViewName'

-- a view is a virtual table based on a SELECT statement.
-- they can simplify queries, hide db complexity and restrict access to selected data

DROP VIEW IF EXISTS dbo.vw_OrderOverview
GO

CREATE VIEW dbo.vw_OrderOverview
AS
SELECT
    o.OrderID,
    o.OrderDate,
    c.CompanyName AS Customer,
    CONCAT(e.FirstName, ' ', e.LastName) AS Employee,
    s.CompanyName AS Shipper,
    o.ShippedDate
FROM Orders AS o
INNER JOIN Customers AS c
    ON o.CustomerID = c.CustomerID
INNER JOIN Employees AS e
    ON o.EmployeeID = e.EmployeeID
LEFT JOIN Shippers AS s
    ON o.ShipVia = s.ShipperID
GO

-- querying the view (as if it were a table)
SELECT *
FROM dbo.vw_OrderOverview
GO

EXEC sp_helptext 'dbo.vw_OrderOverview'
GO

-- a store procedure is a named collection of precompiled T-SQL statements
-- they encapsulate repetitive tasks and can contain statements that perform operations,
-- accept input params and return status value o multiple output params

DROP PROCEDURE IF EXISTS dbo.GetAllOrders
DROP PROCEDURE IF EXISTS dbo.GetOrdersByCustomer
DROP PROCEDURE IF EXISTS dbo.GetCustomerOrderCount
GO

CREATE PROCEDURE dbo.GetAllOrders
AS
BEGIN
    SELECT OrderID, CustomerID, OrderDate
    FROM Orders
END
GO

EXEC dbo.GetAllOrders
GO

CREATE PROCEDURE dbo.GetOrdersByCustomer
    @CustomerID NCHAR(5)
AS
BEGIN
    SELECT OrderID, CustomerID, OrderDate
    FROM Orders
    WHERE CustomerID = @CustomerID
END
GO

EXEC dbo.GetOrdersByCustomer @CustomerID = 'HANAR'
GO

CREATE PROCEDURE dbo.GetCustomerOrderCount
    @CustomerID NCHAR(5),
    @OrderCount INT OUTPUT
AS
BEGIN
    SELECT @OrderCount = COUNT(*)
    FROM Orders
    WHERE CustomerID = @CustomerID
END
GO

DECLARE @TotalOrders INT

EXEC dbo.GetCustomerOrderCount
    @CustomerID = 'HANAR',
    @OrderCount = @TotalOrders OUTPUT

SELECT @TotalOrders AS TotalOrders
GO

-- a trigger is a sp that is associated with a table
-- and is invoked automatically (not called directly)

DROP TABLE IF EXISTS dbo.trg_Orders_Insert;
GO

CREATE TABLE dbo.OrderHistory
(
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
)
GO

DROP TRIGGER IF EXISTS dbo.trg_Orders_Insert;
GO

CREATE TRIGGER dbo.trg_Orders_Insert
ON dbo.Orders
AFTER INSERT
AS
BEGIN
    INSERT INTO dbo.OrderHistory (OrderID)
    SELECT OrderID
    FROM inserted;
END
GO

INSERT INTO Orders (CustomerID, EmployeeID, OrderDate)
VALUES ('ALFKI', 1, GETDATE())

-- checking whether the trigger recorded the new order.
SELECT * FROM dbo.OrderHistory;

-- user-defined functions: 
-- custom functions that extends the system built-in functions
DROP FUNCTION IF EXISTS dbo.fn_NewRegion
GO

CREATE FUNCTION dbo.fn_NewRegion (@myinput nvarchar(30)) RETURNS nvarchar(30) 
BEGIN
   IF @myinput IS NULL SET @myinput = 'Not Applicable'
   RETURN @myinput
END
GO

SELECT LastName, City, dbo.fn_NewRegion(Region) AS Region, Country
FROM Employees
GO