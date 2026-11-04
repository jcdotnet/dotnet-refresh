namespace Singleton.Original;

public class ApplicationConfiguration
{
    public required string ApplicationName { get; set; }

    public override string ToString()
    {
        return ApplicationName;
    }
}
