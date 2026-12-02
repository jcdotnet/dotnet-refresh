# ASP.NET Core Identity

## Objective

Implement ASP.NET Core Identity in a Web API to manage users, passwords
and roles, and protect API endpoints.

The exercise is practical: configure Identity, persist users, register
and authenticate users, and use the authenticated identity to authorize
requests.

## Project Setup

### Step 1 -- Create the solution

* Create the solution `AspNetCoreIdentityDemo`.
* Create an ASP.NET Core Web API project named
`AspNetCoreIdentityDemo.Api`.
* Keep the solution simple; do not create separate `src` or `tests`
projects for this lab.
* Enable OpenAPI.
* Create an `IdentityDemo.http` file for the requests used in this
exercise.

### Step 2 -- Add Identity and persistence

* Install the packages required for ASP.NET Core Identity with Entity
Framework Core.
* Use SQLite for the lab database.
* Create an `ApplicationUser` class derived from `IdentityUser`.
* Create an `ApplicationDbContext` derived from
`IdentityDbContext<ApplicationUser>`.
* Configure the SQLite connection and register the database context.
* Register Identity and its EF Core stores.
* Add the required authentication and authorization middleware.
* Create and apply the initial EF Core migration.

**Expected outcome**

The application starts successfully and Identity's database tables are
created in the SQLite database.

## Exercise 1 -- User registration

### Step 1 -- Register a user

* Expose the Identity API endpoints under `/auth` using
`MapIdentityApi<ApplicationUser>()`.
* Send a registration request with an email and password.
* Verify the response for a successful registration.
* Try registering the same email again.
* Try a password that does not satisfy the configured password policy.

### Step 2 -- Verify persistence

* Inspect the SQLite database.
* Confirm that the user has been stored.
* Inspect the password-related columns and verify that the original
password is not stored as plain text.

**Expected outcome**

Register users through Identity and understand how Identity stores user
information and protects passwords.

## Exercise 2 -- Login and authenticated requests

### Step 1 -- Login

* Log in using the user created in Exercise 1.
* Use the bearer-token mode for the API request.
* Capture the returned access token.

### Step 2 -- Protect an endpoint

* Create a `/me` endpoint that requires authentication.
* Return the authenticated user's ID and email using
`HttpContext.User`.
* Call the endpoint without a token.
* Call it again with the access token.

### Step 3 -- Inspect the authenticated user

* Read the current user through `UserManager<ApplicationUser>`.
* Compare the user retrieved by `UserManager` with the claims
available through `HttpContext.User`.

**Expected outcome**

Authenticate a user, send the bearer token to a protected endpoint, and
access the current user's identity.

## Exercise 3 -- User management with UserManager

* Inject `UserManager<ApplicationUser>` into an endpoint or service.
* Retrieve a user by ID or email.
* Check whether an email is already in use.
* Update a user's profile information.
* Change a password using the appropriate Identity API.
* Handle the result returned by Identity operations and report
validation errors.

**Expected outcome**

Use `UserManager` for user-related operations instead of accessing
Identity tables directly.

## Exercise 4 -- Roles and authorization

### Step 1 -- Enable roles

* Register role services in Identity.
* Create an `Admin` role.
* Configure the initial admin credentials using User Secrets.
* Assign the role to an existing user using `UserManager<ApplicationUser>`.

``` powershell
dotnet user-secrets init # run from the API project directory
dotnet user-secrets set "InitialAdmin:Email" "admin@example.com"
dotnet user-secrets set "InitialAdmin:Password" "Admin123!"
```

### Step 2 -- Protect an endpoint by role

* Create an `/admin` endpoint that requires the `Admin` role.
* Call it with an authenticated user who does not have the role.
* Assign the role and call the endpoint again.

**Expected outcome**

Understand the difference between authentication and role-based
authorization, and use Identity roles to control access.

## Exercise 5 -- Identity configuration

* Configure the password requirements.
* Configure unique email addresses.
* Review the lockout settings.
* Try registering users with passwords that violate the configured policy.
* Review the errors returned by Identity.

**Expected outcome**

Understand where Identity's user and password rules are configured and
how they affect registration and account management.

## HTTP Requests

Keep the requests in `IdentityDemo.http`. Include requests for:

* Registering a user.
* Logging in.
* Calling `/me` without authentication.
* Calling `/me` with a bearer token.
* Calling `/admin` before and after assigning the role.
* Changing a password or updating user information.

Use environment variables in the `.http` file for the API base URL and
access token. Do not commit real credentials or tokens.

## Important Notes

* ASP.NET Core Identity manages users, passwords, roles and related
account functionality.
* Identity is not itself a token format.
* The bearer tokens provided by `MapIdentityApi` are Identity API
tokens; they are **not JWTs**.
* Do not implement JWT generation in this lab. The goal is to
understand Identity's user and account-management features and how
they integrate with API authentication and authorization.

## Final Review

* Explain what ASP.NET Core Identity manages.
* Explain the role of `IdentityUser`, `IdentityDbContext`,
`UserManager` and `SignInManager`.
* Register a user and verify that the password is not stored as plain
text.
* Authenticate and call a protected endpoint.
* Retrieve the current user and inspect their claims.
* Assign a role and protect an endpoint with role-based authorization.
* Explain the difference between ASP.NET Core Identity and JWT.
