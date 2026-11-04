namespace ChainOfResponsibility.Original;

public class Request
{
    public required string Username { get; set; }
    public bool IsAuthenticated { get; set; }
    public bool IsValid { get; set; }
    public bool IsAuthorized { get; set; }
}
