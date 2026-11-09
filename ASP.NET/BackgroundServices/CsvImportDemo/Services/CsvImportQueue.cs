using System.Threading.Channels;

namespace CsvImportDemo.Services;

/// <summary>
/// Background job queue for communication between the Controller and the BackgroundService.
/// </summary>
public class CsvImportQueue
{
    private readonly Channel<string> _queue;

    public CsvImportQueue()
    {
        _queue = Channel.CreateUnbounded<string>();
    }

    /// <summary>
    /// Allows the controller to insert a file path in the queue
    /// </summary>
    /// <param name="filePath"></param>
    /// <returns></returns>
    public async ValueTask EnqueueAsync(string filePath)
    {
        await _queue.Writer.WriteAsync(filePath);
    }

    /// <summary>
    /// Allows the BackgroundService to read the next file path from the queue
    /// </summary>
    /// <returns></returns>
    public async ValueTask<string> DequeueAsync()
    {
        return await _queue.Reader.ReadAsync();
    }
}
