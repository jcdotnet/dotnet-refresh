# Dapper.Querying

## Objective

Understand how Dapper works as a lightweight micro-ORM and how to execute SQL queries and commands from .NET.

## Project Setup

### Step 1 – Create the project

- Create a .NET Console Application targeting .NET 11.
- Install the `Dapper` NuGet package.
- Install `Microsoft.Data.Sqlite` (JC: ADO.NET data provider for SQLite).
- Create a `Product` model with `Id`, `Name`, `Price` and `Stock` properties.

### Step 2 – Configure the database connection

- Create a SQLite database file using a connection string.
- Open a database connection using `SqliteConnection`.
- Create a `Products` table.
- Insert a few sample products.
- Make the database initialization safe to run multiple times.

## Exercise 1 – QueryAsync<T>()

### Step 1 – Retrieve all products

- Retrieve all products using `QueryAsync<Product>()`.
- Map the SQL query results to the `Product` model.
- Iterate through the returned products and display their properties.

### Step 2 – Filter results

- Retrieve products matching specific conditions.
- Pass values as SQL parameters.
- Inspect how Dapper maps the returned columns to model properties.

### Expected outcome

Understand how `QueryAsync<T>()` executes SQL queries, maps results to C# objects and returns a collection of results asynchronously.

## Exercise 2 – ExecuteAsync()

### Step 1 – Insert

- Insert a new product using `ExecuteAsync()`.
- Pass the product values as parameters.
- Check the number of affected rows.

### Step 2 – Update

- Update an existing product.
- Pass the product ID and new values as parameters.
- Check the number of affected rows.

### Step 3 – Delete

- Delete a product by its ID.
- Check the number of affected rows.

### Expected outcome

Understand how `ExecuteAsync()` executes SQL commands that do not return result sets and how it reports the number of affected rows.

## Exercise 3 – Parameters

- Pass parameters using anonymous objects.
- Use named SQL parameters.
- Apply parameters to SELECT, INSERT, UPDATE and DELETE statements.
- Understand how Dapper binds parameter values to SQL commands.
- Compare parameterized queries with SQL string concatenation or interpolation.

### Expected outcome

Understand how to pass parameters safely and correctly when executing SQL through Dapper.

## Exercise 4 – QueryAsync<T>() vs ExecuteAsync()

Compare both methods:

- What does each method do?
- What does each method return?
- When should each method be used?
- How does Dapper map query results to C# objects?
- How are affected rows reported by ExecuteAsync()?

### Expected outcome

Know when to use `QueryAsync<T>()` and `ExecuteAsync()` depending on whether the operation retrieves data or executes a command.

## Final Review

- Explain what Dapper is and how it differs from a full ORM.
- Retrieve and map query results using `QueryAsync<T>()`.
- Execute INSERT, UPDATE and DELETE commands using `ExecuteAsync()`.
- Pass SQL parameters correctly.
- Explain the differences between query operations and command operations.