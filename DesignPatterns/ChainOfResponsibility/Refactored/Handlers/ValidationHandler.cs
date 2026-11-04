using ChainOfResponsibility.Original;

namespace ChainOfResponsibility.Refactored.Handlers;

public class ValidationHandler : RequestHandler
{
    public override void Handle(Request request)
    {
        if (!request.IsValid)
        {
            Console.WriteLine($"{request.Username}: Validation failed.");
            return;
        }

        HandleNext(request);
    }
}
