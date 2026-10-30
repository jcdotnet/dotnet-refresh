using DIP.Interfaces;

namespace DIP.Services;

public class NotificationService(IMessageSender sender)
{

    private readonly IMessageSender _sender = sender;
    public void Notify(string message)
    {
        _sender.Send(message);
    }
}
