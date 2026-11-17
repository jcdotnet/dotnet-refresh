# EFCore.Querying

## Objective

Practice Entity Framework Core query methods and understand their behavioral differences.

## Exercise 1. First, FirstOrDefault, Single and SingleOrDefault

Study and practice the four methods using a collection of products stored in a SQLite database through EF Core.

### Concepts to master

- Differences between `First()` and `FirstOrDefault()`.
- Differences between `Single()` and `SingleOrDefault()`.
- Behavior when no results are found.
- Behavior when multiple results are found.
- When to use each method.

### Step 1 – Project setup

- Create a `Product` model.
- Create an `AppDbContext`.
- Configure SQLite as the database provider.
- Configure the database connection.

### Step 2 – Seed data

- Insert several products into the database.
- Include data that allows testing:
  - Queries that return multiple results.
  - Queries that return exactly one result.
  - Queries that return no results.

### Step 3 – First() and FirstOrDefault()

- Query products using `First()`.
- Repeat using `FirstOrDefault()`.
- Test what happens when no products match the condition.

### Step 4 – Single() and SingleOrDefault()

- Query products using `Single()`.
- Repeat using `SingleOrDefault()`.
- Test what happens when no products match.
- Test what happens when multiple products match.

### Step 5 – Comparison

Compare the four methods:

- What happens when a result is found?
- What happens when no result is found?
- What happens when multiple results are found?
- When should each method be used?

### Expected outcome

Understand the behavioral differences between the four methods and be able to choose the appropriate one depending on the query requirements.

# Exercise 2 – Find()

## Objective

Understand how `Find()` retrieves entities by their primary key and how its behavior differs from LINQ query methods.

### Step 1 – Find()

- Retrieve a product using its primary key.
- Try retrieving a product using an ID that does not exist.
- Observe what happens when the entity is already being tracked by the context.

### Expected outcome

Understand how `Find()` works, how it uses the primary key to locate entities, and how the change tracker affects its behavior.

# Exercise 3 – Any() and Count()

## Objective

Understand how Any() and Count() work in EF Core, how they are translated into SQL, and when to use each method.

### Step 1 – Any()

- Check whether the Products table contains any records.
- Check whether products exist that match specific conditions.
- Test conditions that return true and false.
- Inspect the generated SQL queries.
- Understand how Any() is translated into SQL EXISTS.

### Step 2 – Count()

- Count all products.
- Count products matching specific conditions.
- Compare Count() with CountAsync().
- Inspect the generated SQL queries.
- Understand how Count() is translated into SQL COUNT.

### Step 3 – Comparison

Compare Any() and Count():

- What does each method return?
- How are they translated into SQL?
- What is the difference in their execution?
- Why is Any() generally preferable when checking whether records exist?
- When would Count() be more appropriate?

### Expected outcome

Understand the behavior, SQL translation and performance implications of Any() and Count(), and know when to use each method.