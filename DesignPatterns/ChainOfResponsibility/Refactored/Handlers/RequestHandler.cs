using ChainOfResponsibility.Original;

namespace ChainOfResponsibility.Refactored.Handlers;

public abstract class RequestHandler
{
    private RequestHandler? _nextHandler;

    public RequestHandler SetNext(RequestHandler handler)
    {
        _nextHandler = handler;
        return handler;
    }

    public abstract void Handle(Request request);

    protected void HandleNext(Request request)
    {
        _nextHandler?.Handle(request);
    }
}
