# API Integration Testing

## Step 1 — Configure WebApplicationFactory

Prepare the infrastructure required to run the ASP.NET Core API in memory during integration tests.

### Requirements

1. Create a class named `CustomWebApplicationFactory`.
2. Inherit from `WebApplicationFactory<Program>`.
3. Use the appropriate namespace from `Microsoft.AspNetCore.Mvc.Testing`.
4. Do not override any methods or add custom configuration yet.

### Objectives

- Understand the purpose of `WebApplicationFactory<TEntryPoint>`.
- Learn how to start an ASP.NET Core application in memory.
- Prepare a reusable factory for subsequent integration tests.

### Expected result

A custom factory capable of hosting the SampleApi application in the test environment.

## Step 2 — Expose the application entry point

Make the API entry point accessible from the integration test project.

### Requirements

1. Modify the API's `Program.cs`.
2. Expose the generated `Program` class using a public partial declaration.
3. Do not modify the existing application configuration.

### Objectives

- Understand how top-level statements generate the `Program` class.
- Understand why the integration test project needs access to the application entry point.
- Allow `WebApplicationFactory<Program>` to reference the API application.

### Expected result

The test project can compile and reference `Program` through `WebApplicationFactory<Program>`.

### Technical note

In .NET 10 and later, explicitly declaring `public partial class Program { }` to expose the generated `Program` class is no longer required in ASP.NET Core applications.

The generated `Program` class is already public, so `WebApplicationFactory<Program>` can access it directly.

This differs from earlier versions of ASP.NET Core, where adding the public partial declaration was a common workaround.

## Step 3 — Create the first integration test

Create a test class named `ProductsControllerTests`.

### Requirements

1. Create an instance of `CustomWebApplicationFactory`.
2. Use the factory to create an `HttpClient`.
3. Send an HTTP GET request to `/api/products`.
4. Verify that the response status code is 200 OK.

### Objectives

- Understand how to create an HTTP client using WebApplicationFactory.
- Learn how to send HTTP requests to the application in memory.
- Understand how to verify HTTP responses using xUnit.

### Expected result

A passing integration test that sends a real HTTP request to the API and verifies its response.

## Step 4 — Get product by ID

Create an integration test that verifies retrieving an existing product.

### Requirements

1. Create an HTTP client using `CustomWebApplicationFactory`.
2. Send a GET request to `/api/products/1`.
3. Verify that the response status code is 200 OK.
4. Read and deserialize the JSON response into a `Product` object.
5. Verify that the returned product has:
   - Id: 1
   - Name: "Product 1"

### Objectives

- Deserialize HTTP JSON responses.
- Use assertions to verify returned data.
- Understand how integration tests validate API responses.

### Expected result

A passing integration test that verifies both the HTTP status code and the returned product data.

## Step 5 — Get product by ID (Not Found)

Create an integration test that verifies the API response when a product does not exist.

### Requirements

1. Use the existing HttpClient.
2. Send a GET request to `/api/products/999`.
3. Verify that the response status code is 404 Not Found.

### Objectives

- Test API error responses.
- Verify that the controller correctly handles missing resources.

### Expected result

A passing integration test that confirms the API returns HTTP 404 when the requested product does not exist.

## Step 6 — Create and retrieve a product

Create an integration test that verifies the complete creation flow of a product.

### Requirements

1. Create a new product with the following data:
   - Name: "Laptop"
   - Description: "Development laptop"
   - Price: 1200.50
   - Stock: 10

2. Send a POST request to `/api/products` with the product data as JSON.

3. Verify that the response status code is 201 Created.

4. Verify that the response includes a Location header pointing to the newly created resource.

5. Deserialize the response body and verify that:
   - The product has been assigned an ID.
   - Its name is "Laptop".
   - Its price is 1200.50.
   - Its stock is 10.

6. Use the Location header to retrieve the newly created product with a GET request.

7. Verify that the GET request returns 200 OK and the expected product.

### Objectives

- Send POST requests with JSON content.
- Understand the 201 Created response.
- Verify the Location header.
- Test the interaction between resource creation and retrieval.

### Expected result

A passing integration test that creates a product and subsequently retrieves the same resource through its Location URI.

## Step 7 — Update product

Create an integration test that verifies the complete product update flow.

### Requirements

1. Retrieve the existing product with ID 1.
2. Create an updated product with the following values:
   - Id: 1
   - Name: "Updated Product"
   - Description: "Updated description"
   - Price: 150.00
   - Stock: 25

3. Send a PUT request to `/api/products/1` with the updated product as JSON.
4. Verify that the response status code is 204 No Content.
5. Send a GET request to `/api/products/1`.
6. Deserialize the response and verify that the updated values have been persisted.

### Objectives

- Send PUT requests with JSON content.
- Verify successful resource updates.
- Confirm that changes are visible through subsequent HTTP requests.

### Expected result

A passing integration test that updates an existing product and verifies the changes through a subsequent GET request.

## Step 8 — Update non-existing product

Create an integration test that verifies the API response when attempting to update a product that does not exist.

### Requirements

1. Create a product with ID 999.
2. Send a PUT request to `/api/products/999` with the product data as JSON.
3. Verify that the response status code is 404 Not Found.

### Objectives

- Test unsuccessful update operations.
- Verify that the API correctly handles missing resources.

### Expected result

A passing integration test that confirms the API returns HTTP 404 when attempting to update a non-existing product.

## Step 9 — Delete product

Create an integration test that verifies the complete product deletion flow.

### Requirements

1. Send a DELETE request to `/api/products/1`.
2. Verify that the response status code is 204 No Content.
3. Send a GET request to `/api/products/1`.
4. Verify that the response status code is 404 Not Found.

### Objectives

- Test successful resource deletion.
- Verify that a deleted resource can no longer be retrieved.
- Test the interaction between DELETE and GET operations.

### Expected result

A passing integration test that deletes an existing product and confirms that it is no longer available through the API.

## Step 10 — Delete non-existing product

Create an integration test that verifies the API response when attempting to delete a product that does not exist.

### Requirements

1. Send a DELETE request to `/api/products/999`.
2. Verify that the response status code is 404 Not Found.

### Objectives

- Test unsuccessful deletion operations.
- Verify that the API correctly handles missing resources.

### Expected result

A passing integration test that confirms the API returns HTTP 404 when attempting to delete a non-existing product.

## Step 11 — Replace a service using Dependency Injection

Create an alternative implementation of `IProductService` to use during integration tests.

### Requirements

1. Create a folder named `TestDoubles`.
2. Create a class named `FakeProductService` inside that folder.
3. Implement the `IProductService` interface.
4. Return two predefined products with different data from the production `ProductService`.
5. Implement the interface methods required by the compiler. For this step, focus on `GetAllProducts()` and `GetProduct()`.

### Objectives

- Understand how to replace a production dependency during integration testing.
- Learn the role of test doubles.
- Prepare an alternative service implementation for the test environment.

### Expected result

A `FakeProductService` implementation that can be registered instead of `ProductService` in the test application's dependency injection container.

## Step 12 — Create a dedicated FakeProductServiceFactory

Create a separate WebApplicationFactory for tests that need to use FakeProductService.

### Requirements

1. Create a class named `FakeProductServiceFactory`.
2. Inherit from `CustomWebApplicationFactory`.
3. Override `ConfigureWebHost()`.
4. Use `ConfigureTestServices()` to modify the test application's dependency injection container.
5. Remove the existing `IProductService` registration using `RemoveAll<IProductService>()`.
6. Register `FakeProductService` as the implementation of `IProductService`.
7. Do not modify the original `CustomWebApplicationFactory`.

### Objectives

- Understand how to create specialized WebApplicationFactory implementations.
- Learn how to replace dependencies selectively.
- Keep tests using the production service separate from tests using fake implementations.

### Expected result

Two independent factory configurations:

- `CustomWebApplicationFactory`: uses the production `ProductService`.
- `FakeProductServiceFactory`: uses `FakeProductService`.

## Step 13 — Test the FakeProductService implementation

Create a new test class named `FakeProductServiceTests`.

### Requirements

1. Create an instance of `FakeProductServiceFactory`.
2. Create an HttpClient using the factory.
3. Send a GET request to `/api/products`.
4. Verify that the response status code is 200 OK.
5. Deserialize the response body into a collection of Product objects.
6. Verify that the collection contains the two predefined fake products:
   - Fake Laptop (ID: 101)
   - Fake Monitor (ID: 102)
7. Verify that the production products are not returned.

### Objectives

- Verify that ConfigureTestServices() successfully replaces the production service.
- Understand how a test-specific factory changes the application dependencies.
- Verify dependency substitution through HTTP requests.

### Expected result

A passing integration test demonstrating that the API uses FakeProductService instead of ProductService.

## Task – Update integration tests after EF Core implementation

**Objective:** Verify that the existing integration tests still work after replacing the in-memory service implementation with EF Core and SQLite.

1. Run the existing integration tests.
2. Identify and fix any failing tests caused by the changes in the API.
3. Update `CustomWebApplicationFactory` to use an isolated SQLite in-memory database for testing.
4. Run the tests again and verify that all existing tests pass.