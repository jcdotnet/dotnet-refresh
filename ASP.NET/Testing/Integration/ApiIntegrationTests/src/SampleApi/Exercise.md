# Sample API — Integration Testing Lab

## Goal

Build a RESTful ASP.NET Core Web API that manages a product catalog.

The API will be developed incrementally and will later be used 
to implement integration tests using `WebApplicationFactory`.

## Step 1 — Create the Product model

Create a `Models` folder and implement a `Product` model.

Requirements:

- `Id`: integer identifier.
- `Name`: product name.
- `Description`: optional product description.
- `Price`: product price.
- `Stock`: available stock quantity.

Use appropriate C# types and nullable reference types.

Do not add validation attributes or business logic yet.

## Step 2 — Define the Product service contract

Create a `Services` folder and define an `IProductService` interface.

The interface must expose the following operations:

- GetAll: retrieve all products.
- GetById: retrieve a product by its identifier.
- Create: add a new product.
- Update: modify an existing product.
- Delete: remove a product by its identifier.

Requirements:

- Use appropriate return types.
- Use asynchronous methods (`Task`).
- Do not implement the service yet.
- Do not introduce Entity Framework Core or a database at this stage.

## Step 3 — Implement the Product service

Create a `ProductService` class implementing `IProductService`.

For this first implementation, use an in-memory collection to store products.

Requirements:

- Initialize the collection with a few sample products.
- Implement all five interface operations.
- Generate a unique identifier when creating a product.
- Return null when a product does not exist.
- Return false when an update or deletion cannot be performed.
- Use asynchronous method signatures.
- Do not introduce a database or Entity Framework Core yet.

Keep the implementation simple. Do not add validation or business rules at this stage.

## Step 4 — Register the Product service

Register `IProductService` and `ProductService` in the ASP.NET Core dependency injection container.

Requirements:

- Use the appropriate service lifetime (JC: Singleton to preserve the in-memory collection across requests)
- Register the interface against its implementation.
- Do not instantiate ProductService manually.

## Step 5 — Implement the Product controller

Create a `ProductsController` inside the `Controllers` folder.

Requirements:

- Use `ControllerBase` and the `[ApiController]` attribute.
- Define the route as `api/[controller]`.
- Inject `IProductService` through constructor injection.
- Implement the following endpoints:

| HTTP Method | Route | Operation |
|---|---|---|
| GET | /api/products | Retrieve all products |
| GET | /api/products/{id} | Retrieve a product by ID |
| POST | /api/products | Create a new product |
| PUT | /api/products/{id} | Update an existing product |
| DELETE | /api/products/{id} | Delete a product |

HTTP response requirements:

- GET all: 200 OK.
- GET by ID: 200 OK or 404 Not Found.
- POST: 201 Created, including the location of the created resource.
- PUT: 204 No Content or 404 Not Found.
- DELETE: 204 No Content or 404 Not Found.

Additional requirements:

- Use the appropriate HTTP attributes.
- Return appropriate ActionResult types.
- Do not implement validation yet.
- Do not access the in-memory collection directly from the controller.
- Delegate all operations to IProductService.

## Step 6 — Introduce Entity Framework Core

Replace the in-memory product collection with database persistence using Entity Framework Core.

Requirements:

- Install the required EF Core packages.
- Create an `AppDbContext` class.
- Register `AppDbContext` in the dependency injection container using SQLite as the database provider.
- Replace the in-memory collection in `ProductService` with EF Core operations.
- Use asynchronous database operations.
- Configure the appropriate service lifetime (JC: Scoped to match the DBContext lifetime)

Do not introduce DTOs, validation or additional business logic yet.


## Step 7 – Create and apply EF Core migrations

**Objective:** Create the database schema based on the current EF Core model.

1. Install the EF Core CLI tools, if they are not already installed:

   ```powershell
   dotnet tool install --global dotnet-ef
   ```

2. Create the initial migration:

   ```powershell
   dotnet ef migrations add InitialCreate --output-dir Data/Migrations
   ```

3. Apply the migration to the database:

   ```powershell
   dotnet ef database update
   ```

4. Verify that the SQLite database file has been created and contains the `Products` table.

**Notes:**
- `migrations add` generates the migration files describing the changes required in the database schema.
- `database update` applies those changes to the database.
