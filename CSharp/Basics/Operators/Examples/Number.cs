namespace Operators.Examples;

public class Number(int value)
{
    public int Value { get; } = value;

    public static Number operator +(Number a, Number b)
    {
        return new Number(a.Value + b.Value);
    }

    public static bool operator ==(Number a, Number b)
    {
        //return a == b; // StackOverflowException
        return a.Value == b.Value;
    }

    public static bool operator !=(Number a, Number b)
    {
        return !(a == b);
    }
    public static bool operator <(Number a, Number b)
    {
        return a.Value < b.Value;
    }

    public static bool operator >(Number a, Number b)
    {
        return a.Value > b.Value;
    }

    public static bool operator <=(Number a, Number b)
    {
        return a.Value <= b.Value;
    }
    public static bool operator >=(Number a, Number b)
    {
        return a.Value >= b.Value;
    }

    public static implicit operator Number(int value)
    {
        return new Number(value);
    }

    public static explicit operator int(Number number)
    {
        return number.Value;
    }

    public override bool Equals(object? obj)
    {
        return obj is Number other && Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}
