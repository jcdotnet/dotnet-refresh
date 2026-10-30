namespace DIP.Original;

public class NotificationService(EmailSender emailSender)
{
    private readonly EmailSender _emailSender = emailSender;

    public void Notify(string message)
    {
        _emailSender.Send(message);
    }
}
