# Exercise 1 — JWT Bearer Authentication

## Objective

Implement JWT (JSON Web Token) authentication in an ASP.NET Core Web API.

The API must authenticate users, issue signed JWT access tokens and protect endpoints using JWT Bearer Authentication.

## Scenario

Build a simple authentication API with an in-memory demo user.

Users must provide their credentials to obtain an access token. 

They can then use that token to access protected endpoints.

Demo credentials:

- Username: `demo`
- Password: `123456`

No database or ASP.NET Core Identity is required.

## Tasks

### 1. Configure JWT Authentication

- Install the `Microsoft.AspNetCore.Authentication.JwtBearer` package.
- Configure JWT Bearer Authentication in `Program.cs`.
- Configure token validation parameters:
  - Validate the signing key.
  - Validate the issuer.
  - Validate the audience.
  - Validate token expiration.
- Register authorization services.
- Configure authentication and authorization middleware in the correct order.

### 2. Implement the Demo User Service

- Create a `DemoUser` model.
- Implement `DemoUserService` to manage the in-memory demo user.
- Use `PasswordHasher<DemoUser>` to hash and verify passwords.
- Implement `VerifyCredentials()` to validate the supplied username and password.
- Return the authenticated user when credentials are valid, or `null` otherwise.

### 3. Implement the Login Endpoint

Create `AuthController` with:

`POST /api/auth/login`

- Accept a `LoginRequest` DTO containing username and password.
- Validate the supplied credentials using `DemoUserService`.
- Return `401 Unauthorized` when credentials are invalid.
- Generate a signed JWT access token when credentials are valid.
- Include the appropriate claims:
  - `ClaimTypes.NameIdentifier`
  - `ClaimTypes.Name`
- Return the access token and its expiration.

### 4. Implement JWT Token Generation

- Create a dedicated service responsible for generating JWT access tokens.
- Use a symmetric signing key.
- Configure the issuer, audience and token expiration.
- Sign the token using an appropriate security algorithm.
- Keep the signing key outside the source code, using configuration or User Secrets during development.

```bash
$ dotnet user-secrets init # Initialization
$ dotnet user-secrets set "Jwt:SecretKey" "your_secret_key_with_at_least_256_bits"
$ dotnet user-secrets list # 
```

```powershell
# Random 256-bit key
[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
```

### 5. Implement Protected Endpoints

Create `UsersController` with:

- `GET /api/users/message`
  - Protect the endpoint using `[Authorize]`.
  - Return a message confirming successful authentication.

- `GET /api/users/me`
  - Retrieve the current user's information from JWT claims.
  - Return a `UserResponse` DTO.
  - Return `401 Unauthorized` if the required claims are unavailable.

### 6. Verify the Authentication Flow

Use the `.http` file to test the following sequence:

1. Request an access token using valid credentials. Expect `200 OK`.
2. Request an access token using invalid credentials. Expect `401 Unauthorized`.
3. Access the protected endpoint without a token. Expect `401 Unauthorized`.
4. Access the protected endpoint with a valid token. Expect `200 OK`.
5. Retrieve the current user's information using the valid token. Expect `200 OK`.
6. Access the protected endpoint with an invalid or expired token. Expect `401 Unauthorized`.

Send the token using the following HTTP header:

`Authorization: Bearer <access_token>`

## Acceptance Criteria

- Users can authenticate using their credentials.
- Passwords are stored as hashes, never as plain text.
- The API issues signed JWT access tokens.
- JWT validation checks the signing key, issuer, audience and expiration.
- Protected endpoints require a valid Bearer token.
- User information is obtained from token claims.
- Invalid credentials and invalid or expired tokens are rejected.
- The signing key is not hardcoded in the source code.

## Important Notes

- Do not use ASP.NET Core Identity.
- Do not use Cookie Authentication.
- Do not use a database or Entity Framework Core.
- Do not implement refresh tokens in this exercise.
- Do not implement OAuth 2.0 or OpenID Connect.
- Keep the implementation focused on JWT Bearer Authentication.

Automated integration tests are outside the scope of this exercise and can be added later.