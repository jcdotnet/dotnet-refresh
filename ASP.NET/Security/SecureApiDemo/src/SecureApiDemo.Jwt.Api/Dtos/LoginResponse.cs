namespace SecureApiDemo.Jwt.Api.Dtos;

public record LoginResponse(string Token, DateTime ExpiresAt);
