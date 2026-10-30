namespace SRP.Services;

/// <summary> 
/// Writes an order summary to a text file.
/// (We could also define an IOrderPersistence interface to allow different persistence implementations)
/// </summary>
public static class OrderFileWriter
{
    /// <summary>
    /// Saves the provided order summary to a text file.
    /// </summary>
    /// <param name="summary">The order summary to save.</param>
    /// <param name="filename">The filename where the order is saved.</param>
    public static void Save(string summary, string filename)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filename);

        using StreamWriter sw = new(filename);
        sw.WriteLine($"Order: {summary}");
    }
}