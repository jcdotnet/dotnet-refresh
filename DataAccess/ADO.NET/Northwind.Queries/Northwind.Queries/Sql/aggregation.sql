USE Northwind
GO

-- five products with the highest quantities
-- TOP limits the result set; ORDER BY determines which rows are returned 
SELECT TOP 5 OrderID, ProductID, Quantity 
FROM [Order Details]
ORDER BY Quantity DESC

-- we can also return tied rows (rows with the same value)
SELECT TOP 5 WITH TIES OrderID, ProductID, Quantity 
FROM [Order Details]
ORDER BY Quantity DESC

-- number of employes (* includes NULL)
SELECT COUNT(*)
FROM Employees

-- number of employes who do not have a NULL value in the ReportsTo column
SELECT COUNT(ReportsTo)
FROM Employees

-- number of products
SELECT COUNT(*) AS [Total Products]
FROM Products;

-- number of products by category
SELECT CategoryID, COUNT(*) AS [Total Products]
FROM Products
GROUP BY CategoryID
--ORDER BY CategoryID;

-- average unit price
SELECT AVG(UnitPrice) AS [Average Price]
FROM Products

-- total quantity of products
SELECT SUM(Quantity) AS [Total Quantity]
FROM [Order Details]

-- total quantity ordered by product
SELECT ProductID, SUM(Quantity) AS TotalQuantity
FROM [Order Details]
GROUP BY ProductID

-- total quantity ordered by product with id 2
SELECT ProductID, SUM(Quantity) AS TotalQuantity
FROM [Order Details]
WHERE ProductID = 2
GROUP BY ProductID

-- total quantity ordered by product with total quantity > 1000
-- HAVING filters groups after they are created by GROUP BY
SELECT ProductID, SUM(Quantity) AS TotalQuantity
FROM [Order Details]
GROUP BY ProductID
HAVING SUM(Quantity) > 1000

-- GROUP BY ROLLUP with a single column
-- total quantity ordered by product, including grand total
SELECT ProductID, SUM(Quantity) AS TotalQuantity
FROM [Order Details]
GROUP BY ROLLUP (ProductID)
-- Output:
-- NULL ProductID: grand total

-- GROUP BY ROLLUP with multiple columns
-- total quantity ordered by category and product, including subtotals and grand total
SELECT p.CategoryID, od.ProductID, SUM(od.Quantity) AS TotalQuantity
FROM [Order Details] od INNER JOIN Products p ON od.ProductID = p.ProductID
GROUP BY ROLLUP (p.CategoryID, od.ProductID)
-- Output:
-- NULL ProductID: category subtotal
-- NULL CategoryID and ProductID: grand total

-- GROUP BY CUBE with multiple columns (less useful in this example)
-- total quantity ordered by category and product, including all possible subtotals and grand total
SELECT p.CategoryID, od.ProductID, SUM(od.Quantity) AS TotalQuantity
FROM [Order Details] od INNER JOIN Products p ON od.ProductID = p.ProductID
GROUP BY CUBE (p.CategoryID, od.ProductID)

GO