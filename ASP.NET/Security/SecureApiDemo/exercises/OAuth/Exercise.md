# SecureApiDemo.OAuth.Api — Exercise

## Objective

Understand and implement authorization and authentication mechanisms based on OAuth 2.0 and OpenID Connect (OIDC), 
integrating them with an ASP.NET Core API.

The goal is to work with an external identity provider, obtain tokens, and protect an API by validating tokens issued by that provider.

## Environment

- ASP.NET Core Web API.
- C#.
- .NET.
- Keycloak as a local identity provider.
- Docker to run Keycloak.
- Visual Studio / VS Code.
- Postman or an equivalent tool to obtain tokens.
- `.http` files to test the API.

No Azure subscription or paid cloud services are required.

---

## 1. Fundamental Concepts

Study and understand:

- The difference between authentication and authorization.
- What OAuth 2.0 is and what problem it solves.
- What OpenID Connect is and what it adds to OAuth 2.0.
- The differences between Access Tokens and ID Tokens.
- The role of the Resource Owner.
- The role of the Client.
- The role of the Authorization Server.
- The role of the Resource Server.
- What a scope is.
- What a claim is.
- What the Authorization Endpoint is.
- What the Token Endpoint is.
- What the UserInfo Endpoint is.
- What the OpenID Connect Discovery Document is.

Understand that OAuth 2.0 is an authorization framework, while OpenID Connect adds an authentication layer.

## 2. Set Up the Identity Provider

Run Keycloak locally using Docker.

Configure:

- A realm for the lab.
- A test user.
- An OAuth client.
- The allowed access types.
- Redirect URIs.
- The required scopes.

Understand the difference between public and confidential clients.

Do not implement your own OAuth server. Use Keycloak as the identity provider.

## 3. Authorization Code Flow with PKCE

Study and implement the Authorization Code Flow with PKCE.

Understand the following steps:

1. The client requests authorization from the identity provider.
2. The user authenticates.
3. The provider requests user consent when applicable.
4. The provider returns an authorization code.
5. The client exchanges the code for tokens.
6. The provider returns the corresponding tokens.

Understand:

- `code_challenge`.
- `code_verifier`.
- `state`.
- `redirect_uri`.
- `client_id`.
- `response_type`.
- `scope`.

Use Postman to execute the flow and obtain the tokens.

## 4. Understand the Tokens

Analyze the tokens returned by Keycloak.

Identify:

- Access Token.
- ID Token.
- Refresh Token, when applicable.

Inspect their claims and understand:

- `iss`
- `sub`
- `aud`
- `exp`
- `iat`
- `scope`
- `azp`

Understand which token must be used to access an API and which token represents the user's authentication information.

Understand why an ID Token must not be used as a substitute for an Access Token when accessing an API.

## 5. Protect the ASP.NET Core API

Configure JWT Bearer authentication in `SecureApiDemo.OAuth.Api`.

The API must:

- Recognize tokens issued by Keycloak.
- Validate the token signature.
- Validate the issuer.
- Validate the audience.
- Validate token expiration.
- Retrieve the authenticated user's claims.

Use OpenID Connect discovery to obtain the provider metadata and public signing keys.

Do not use a shared secret to validate tokens if the provider uses asymmetric signing.

## 6. Protect Endpoints

Create the following endpoints:

### GET /api/users/public

- Anonymous access.
- Returns a public message.

### GET /api/users/message

- Requires authentication.
- Returns a message indicating that the user is authenticated.

### GET /api/users/me

- Requires authentication.
- Returns basic user information obtained from the token claims.

Use `[Authorize]` and ASP.NET Core authorization mechanisms.

## 7. Scopes and Authorization

Understand the difference between authentication and authorization.

Configure a scope for the client and verify how it appears in the Access Token.

Protect an endpoint so that only a user whose token contains the required permission can access it.

Understand the difference between:

- Being authenticated.
- Being authorized to access a resource.

## 8. Testing

Perform tests using Postman and `.http` files.

Verify:

- Access to the public endpoint without a token.
- Access to the protected endpoint without a token.
- Access using a valid Access Token.
- Access using an expired token.
- Access using a token with an invalid signature.
- Access using a token with an incorrect issuer.
- Access using a token with an incorrect audience.
- Access using a token without the required scope.

Check the HTTP status codes and the results of each request.

---

## Lab Constraints

- Do not use ASP.NET Core Identity.
- Do not implement your own OAuth server.
- Do not use a database to manage users.
- Do not implement your own JWT generation system.
- Do not use a paid cloud subscription.
- Use Keycloak as the external identity provider.

## Expected Outcome

At the end of this exercise, have an ASP.NET Core API that trusts an external identity provider, validates the Access Tokens issued by that provider, and applies authentication and authorization using OAuth 2.0 and OpenID Connect.

The lab should provide an understanding of the complete authentication and authorization flow without confusing the responsibilities of the identity provider with those of the protected API.

# Resources

[Keycloack](https://www.keycloak.org/getting-started/getting-started-docker)
[Importing and exporting realms](https://www.keycloak.org/server/importExport)