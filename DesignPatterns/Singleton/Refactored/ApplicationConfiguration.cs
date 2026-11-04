namespace Singleton.Refactored;

public class ApplicationConfiguration
{
    private static readonly ApplicationConfiguration _instance = new ApplicationConfiguration();

    public string? ApplicationName { get; set; }
    public static ApplicationConfiguration Instance => _instance;

    private ApplicationConfiguration()
    {
    }

    public override string ToString()
    {
        return ApplicationName ?? string.Empty;
    }
}
