namespace Span.Helpers;

public static class SpanHelpers
{
    public static bool HasItems<T>(ReadOnlySpan<T> values) => !values.IsEmpty;

    extension(ReadOnlySpan<char> text)
    {
        public bool ContainsColon() => text.IndexOf(':') >= 0;
    }
}
