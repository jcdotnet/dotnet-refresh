namespace Operators.Examples;

public readonly struct LaunchStatus
{
    public static readonly LaunchStatus Green = new(0);
    public static readonly LaunchStatus Yellow = new(1);
    public static readonly LaunchStatus Red = new(2);

    private readonly int _status;

    private LaunchStatus(int status)
    {
        _status = status;
    }

    public static bool operator true(LaunchStatus status) => status == Green || status == Yellow;

    public static bool operator false(LaunchStatus status) => status == Red;

    public static LaunchStatus operator &(LaunchStatus x, LaunchStatus y)
    {
        if (x == Red || y == Red || (x == Yellow && y == Yellow))
            return Red;

        if (x == Yellow || y == Yellow)
            return Yellow;

        return Green;
    }

    public static LaunchStatus operator |(LaunchStatus x, LaunchStatus y)
    {
        if (x == Green || y == Green)
            return Green;

        if (x == Yellow || y == Yellow)
            return Yellow;

        return Red;
    }

    public static bool operator ==(LaunchStatus x, LaunchStatus y) => x._status == y._status;

    public static bool operator !=(LaunchStatus x, LaunchStatus y)
        => !(x == y);

    public override bool Equals(object? obj)
        => obj is LaunchStatus other && this == other;

    public override int GetHashCode()
        => _status;
}
