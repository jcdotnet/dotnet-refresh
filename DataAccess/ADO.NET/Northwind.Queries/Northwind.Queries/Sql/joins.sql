USE Northwind
GO

-- customers and their orders
SELECT Customers.CompanyName, Orders.OrderID
FROM Customers
INNER JOIN Orders
    ON Customers.CustomerID = Orders.CustomerID

-- using table aliases
SELECT c.CompanyName, o.OrderID
FROM Customers AS c
INNER JOIN Orders AS o
    ON c.CustomerID = o.CustomerID

-- legacy (implicit JOIN syntax using WHERE)
--SELECT c.CompanyName, o.OrderID
--FROM Customers c, Orders o
--WHERE c.CustomerID = o.CustomerID

-- products and their categories
SELECT p.ProductName, c.CategoryName
FROM Products p
INNER JOIN Categories c
    ON p.CategoryID = c.CategoryID

-- left join: all customers, including those without orders
SELECT c.CompanyName, o.OrderID
FROM Customers c
LEFT JOIN Orders o
    ON c.CustomerID = o.CustomerID

-- right join: all orders, including those without a matching customer
SELECT c.CompanyName, o.OrderID
FROM Customers c
RIGHT JOIN Orders o
    ON c.CustomerID = o.CustomerID

-- CROSS JOIN: all possible combinations of categories and products
SELECT c.CategoryName, p.ProductName
FROM Categories c
CROSS JOIN Products p

-- joining multiple tables
SELECT o.OrderID, c.CompanyName, e.FirstName, e.LastName
FROM Orders o
INNER JOIN Customers c
    ON o.CustomerID = c.CustomerID
INNER JOIN Employees e
    ON o.EmployeeID = e.EmployeeID;

GO