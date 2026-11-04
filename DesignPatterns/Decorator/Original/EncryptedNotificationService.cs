namespace Decorator.Original;

public class EncryptedNotificationService
{
    public string Encrypt(string message)
    {
        return new string(message.Select(c => (char)(c + 3)).ToArray());
    }
}
