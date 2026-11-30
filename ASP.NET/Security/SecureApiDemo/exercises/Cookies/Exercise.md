# Exercise 1 — Cookie Authentication

## Objective

Implement an authentication flow using cookies in ASP.NET Core.

The API will allow a user to log in, access protected endpoints and log out.

The goal is to understand how authentication cookies work 
and how ASP.NET Core maintains the authenticated user's identity across HTTP requests.

## Scenario

We have an API with three main operations:

- Login.
- Access a protected endpoint.
- Logout.

For this exercise, we will use a simple in-memory demo user. 

We will not implement a database or a complete user management system.

## Tasks

### 1. Configure cookie authentication

- Register cookie authentication and authorization services.
- Configure the authentication middleware in the correct order in the HTTP pipeline.
- Explicitly configure the following cookie settings:
  - Cookie name.
  - `HttpOnly`.
  - `Secure`.
  - `SameSite`.
  - Expiration time..

> **Note:** In ASP.NET Core 10, API endpoints return HTTP `401 Unauthorized` or `403 Forbidden` by default 
> instead of redirecting to a login page. 
> Traditional web applications can use cookie authentication redirects to a login page.

> [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/api-endpoint-auth)

### 2. Create the user model

Create a simple `DemoUser` class.

Define the following properties:

- `Id`.
- `Username`.
- `PasswordHash`.

### 3. Prepare the credentials

- Create an in-memory demo user.
- Define a demo username and password.
- Store the password using a password hashing mechanism.
- Use `PasswordHasher<DemoUser>` to generate and verify the password hash.
- Implement credential validation.

Do not store or persist plaintext passwords.

### 4. Create the authentication controller

Create an authentication controller with the following endpoints:

#### `POST /api/auth/login`

The endpoint must:

- Accept the user's credentials.
- Validate the supplied credentials.
- Create the authenticated user's identity.
- Include the appropriate claims.
- Generate the authentication cookie using `SignInAsync`.
- Return an appropriate HTTP response.

#### `POST /api/auth/logout`

The endpoint must:

- Sign out the authenticated user using `SignOutAsync`.
- Expire and remove the authentication cookie from the client.
- Return an appropriate HTTP response.

### 5. Implement a protected endpoint

Create an endpoint protected with `[Authorize]`.

It should return basic information about the authenticated user, such as their username and claims.

Verify that:

- An unauthenticated request cannot access the endpoint.
- An authenticated request can access it.
- The user identity is available through `HttpContext.User`.

### 6. Test the authentication flow

Use HTTP requests to test the following sequence:

1. Access the protected endpoint without authenticating.
2. Log in with valid credentials.
3. Obtain the authentication cookie from the response.
4. Reuse the authentication cookie in another request.
5. Access the protected endpoint.
6. Log out.
7. Try to access the protected endpoint again.

Observe the HTTP status codes, response headers and cookies.

Use HTTPS when testing the secure cookie configuration.

### 7. Add integration tests

Use `WebApplicationFactory` to test the authentication flow.

At minimum, cover:

- Unauthenticated access to a protected endpoint.
- Successful login.
- Login with invalid credentials.
- Authenticated access to a protected endpoint.
- Logout.
- Access after logout.

## Acceptance Criteria

The exercise is complete when:

- Cookie authentication is configured correctly.
- Cookie security attributes are explicitly configured.
- The `DemoUser` model is implemented.
- Demo credentials are stored and validated using password hashing.
- Login issues an authentication cookie.
- Protected endpoints reject unauthenticated requests.
- Authenticated requests expose the expected user identity and claims.
- Logout expires the authentication cookie.
- Subsequent requests using the logged-out client are unauthenticated.
- Integration tests verify the authentication flow.

## Important Notes

- This is an educational implementation, not a production-ready authentication system.
- Do not introduce ASP.NET Core Identity yet.
- Do not implement JWT in this exercise.
- Do not introduce a database or Entity Framework Core.
- Do not store passwords in plaintext.
- Use `PasswordHasher<DemoUser>` rather than implementing your own hashing algorithm.
- Use `POST` for both login and logout.
- Keep the implementation focused on cookie authentication.

We will introduce theoretical concepts as they become relevant during implementation and testing.

# Resources
[Use cookie authentication without ASP.NET Core Identity
](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/cookie)

[ClaimsIdentity](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsidentity)

[ClaimsPrincipal](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsprincipal)