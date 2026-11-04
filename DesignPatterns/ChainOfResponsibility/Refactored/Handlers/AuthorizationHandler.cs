using ChainOfResponsibility.Original;

namespace ChainOfResponsibility.Refactored.Handlers;

public class AuthorizationHandler : RequestHandler
{
    public override void Handle(Request request)
    {
        if (!request.IsAuthorized)
        {
            Console.WriteLine($"{request.Username}: Authorizaion failed.");
            return;
        }

        HandleNext(request);
    }
}
