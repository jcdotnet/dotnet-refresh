namespace CsvImportDemo.Services;

public class CsvImportWorker(CsvImportQueue queue, ILogger<CsvImportWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var filePath = await queue.DequeueAsync();

            try
            {
                logger.LogInformation("Processing CSV file: {FilePath}", filePath);

                await ProcessCsvAsync(filePath, stoppingToken);

                logger.LogInformation("CSV file processed successfully: {FilePath}", filePath);
            }
            catch (OperationCanceledException)
            {
                break; // exit sthe while loop when the service is cancelled
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing CSV file: {FilePath}", filePath);
            }
        }
    }

    private async Task ProcessCsvAsync(string filePath, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(filePath);

        await reader.ReadLineAsync(cancellationToken); // skips header

        string? line;

        while ((line = await reader.ReadLineAsync(cancellationToken)) is not null)
        {
            var fields = line.Split(',');

            logger.LogInformation("Processing CSV record: {Record}", string.Join(" | ", fields));
        }
    }
}
