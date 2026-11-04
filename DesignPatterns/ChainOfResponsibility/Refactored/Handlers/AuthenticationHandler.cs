using ChainOfResponsibility.Original;

namespace ChainOfResponsibility.Refactored.Handlers;

public class AuthenticationHandler : RequestHandler
{
    public override void Handle(Request request)
    {
        if (!request.IsAuthenticated)
        {
            Console.WriteLine($"{request.Username}: Authentication failed.");
            return;
        }

        HandleNext(request);
    }
}
