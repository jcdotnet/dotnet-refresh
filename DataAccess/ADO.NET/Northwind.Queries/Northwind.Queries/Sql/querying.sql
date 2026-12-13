-- SQL Server is case-insensitive by default
USE northwind
GO

-- avoid retrieve all columns (*)
SELECT *
FROM Employees

-- use projections instead 
-- note: column names displayed in the result match the casing used in the SELECT list
-- this will display employeeId | lastname | firstname | Title
SELECT employeeId, lastname, firstname, Title
FROM employees

-- we can use aliases to rename column names in the result.
SELECT Employeeid AS [Employee Id], Lastname AS [Last Name], Firstname as [First Name], Title
FROM employees

-- we can use quotes instead as long as the SET_QUOTED_IDENTIFIER option is on (default)
SELECT Employeeid AS "Employee Id"
FROM Employees

-- filtering by user id
SELECT employeeid, lastname, firstname, title
FROM employees
WHERE EmployeeID = 5

-- filtering by country (and concatenating first and last name)
-- note: CONCAT() handles null values
SELECT firstname + ' ' + lastname AS Name , City
FROM employees
WHERE country = 'USA'

-- we can use a list of values
SELECT companyname, country
FROM suppliers
-- WHERE country = 'Japan' OR country = 'Italy'
WHERE country IN ('Japan', 'Italy')

-- filtering order by date (using ISO 8601 date format to avoid ambiguity)
SELECT orderid, customerid, orderdate
FROM orders
WHERE orderDate >= '19960701' AND orderDate < '19960801'

-- we can also use BETWEEN for inclusive ranges
SELECT orderid
FROM orders
WHERE Orderid BETWEEN 10250 AND 10260

-- searching with wildcards (if may affect performance)
-- % any string of zero or more characters (* in regex)
-- _ any single character (. in regex)
SELECT companyname 
FROM customers
WHERE companyname LIKE '%Restaurant%'

-- retrieing NULL (IS NULL / IS NOT NULL)
SELECT companyname, fax
FROM suppliers
WHERE fax IS NULL

-- ordering
SELECT productname, categoryid, unitprice
FROM products
ORDER BY categoryid, unitprice DESC
-- we can also indicate the position in the select list
-- ORDER BY 2, 3 DESC

-- retrieving unique values
SELECT DISTINCT country
FROM suppliers
-- ORDER BY country

-- using literals
SELECT FirstName, LastName, 'ID Number:', EmployeeID
FROM employees

-- we can also assign a column name (alias) to a literal.
--SELECT FirstName, LastName, 'ID Number:' AS [Label goes here], EmployeeID
--FROM employees

GO