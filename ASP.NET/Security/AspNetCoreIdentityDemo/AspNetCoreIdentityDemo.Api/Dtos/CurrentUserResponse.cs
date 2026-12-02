namespace AspNetCoreIdentityDemo.Api.Dtos;

public record class CurrentUserResponse(string Id, string Email, IList<string> Roles);