USE Northwind
GO

-- tip: use joins rather than subqueries as they are faster

-- subquery as a derived table
SELECT T.OrderID, T.CustomerID
FROM (SELECT OrderID, CustomerID FROM Orders) AS T

SELECT T.OrderID, T.TotalAmount
FROM (
    SELECT OrderID, SUM(UnitPrice * Quantity * (1 - Discount)) AS TotalAmount
    FROM [Order Details]
    GROUP BY OrderID
) AS T
WHERE T.TotalAmount > 2500;

-- subquery as an expression
SELECT ProductName, UnitPrice
FROM Products
WHERE UnitPrice > (SELECT AVG(UnitPrice) FROM Products)

-- subquery to correlate data
SELECT OrderID, CustomerID
FROM Orders AS o
WHERE 20 < (SELECT Quantity 
			FROM [Order Details] AS od
			WHERE o.OrderID = od.OrderID AND od.ProductID = 23)

-- EXIST clause
SELECT LastName, EmployeeID
FROM Employees AS e
WHERE EXISTS (SELECT * FROM Orders AS o
			  WHERE e.EmployeeID = o.EmployeeID AND o.OrderDate = '19970509')

-- equivalent query using INNER JOIN
SELECT DISTINCT e.LastName, e.EmployeeID
FROM Orders AS o
INNER JOIN Employees AS e
    ON e.EmployeeID = o.EmployeeID
WHERE o.OrderDate = '19970509'

GO