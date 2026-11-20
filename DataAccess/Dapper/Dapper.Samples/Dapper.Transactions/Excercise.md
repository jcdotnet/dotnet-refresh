# Dapper.Transactions

## Objective

Learn how to execute multiple database operations as a single atomic unit using transactions with Dapper.

The exercise uses the existing `Products` table and simulates transferring stock from one product to another.

Either both stock updates succeed, or neither update is persisted.

## Context

Use the same SQLite database and `Products` table as in `Dapper.Queries`.

The table contains:

- `Id`
- `Name`
- `Description` (nullable)
- `Price`
- `Stock`

The `Product` model should represent the nullable description using `string?`.

Make sure at least one product has a `NULL` description. This also provides an opportunity to verify that Dapper correctly maps database `NULL` values to nullable properties.

Make sure this project connects to the intended database file. A relative connection-string path such as `Data Source=products.db` may point to a different file depending on the application's working directory.

Keep the database connection open while executing the transaction.

## Exercise 1 — Create the transaction class

1. Create a `ProductTransactions` class.
2. Add a method named `TransferStockAsync` that receives:
   - The open database connection.
   - The source product ID.
   - The destination product ID.
   - The quantity to transfer.
3. Validate the input before starting the transaction:
   - The quantity must be greater than zero.
   - The source and destination products must be different.

## Exercise 2 — Start a transaction

1. Start a transaction using the connection's `BeginTransaction()` method.
2. Keep the transaction object so it can be passed to every Dapper command involved in the operation.
3. Use `using` to ensure the transaction is disposed of.

## Exercise 3 — Decrease the source product's stock

Execute an `UPDATE` statement that decreases the source product's stock by the requested quantity.

The update must only succeed when the product has enough stock. Use a condition in the `WHERE` clause to prevent the stock from becoming negative.

Pass the transaction to `ExecuteAsync()`.

Check the number of affected rows:

- Exactly one row means the source product was updated.
- Zero rows means the product does not exist or does not have enough stock. Treat this as a failed transfer.

## Exercise 4 — Increase the destination product's stock

Execute a second `UPDATE` statement that increases the destination product's stock by the same quantity.

Pass the same transaction to `ExecuteAsync()` and check that exactly one row was affected.

If the destination product does not exist, treat the transfer as failed.

## Exercise 5 — Commit or roll back

Complete the transaction handling:

1. If both updates succeed, call `Commit()` to persist both changes.
2. If either update fails or an exception occurs, call `Rollback()` so that no partial change remains.
3. Do not swallow the exception. After rolling back, propagate it to the caller.

The important point is that every Dapper command that belongs to the transaction must receive the same transaction object.

## Exercise 6 — Test a successful transfer

1. Select two existing products and record their stock values.
2. Transfer a quantity that the source product has available.
3. Read both products again.
4. Verify that the source stock decreased and the destination stock increased by exactly the transferred quantity.

## Exercise 7 — Test rollback

Force a failure after the source update has succeeded:

1. Use a valid source product ID with enough stock.
2. Use a destination product ID that does not exist.
3. Attempt the transfer.
4. The destination update should affect zero rows and cause the operation to fail.
5. Read the source product again and verify that its stock is unchanged from before the attempted transfer.

This test demonstrates why the two updates must belong to the same transaction: the first update must be undone when the second one fails.

## Review

Make sure you can explain:

- What problem a database transaction solves.
- What `BeginTransaction()`, `Commit()` and `Rollback()` do.
- Why the same transaction object must be passed to each Dapper command.
- What `ExecuteAsync()` returns and why checking affected rows matters.
- What happens when a transaction is disposed without being committed.