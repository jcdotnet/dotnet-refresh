namespace SecureApiDemo.Jwt.Api.Dtos;

public record TokenResult(string AccessToken, DateTime ExpiresAt);
