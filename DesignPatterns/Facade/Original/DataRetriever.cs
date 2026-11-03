using Facade.Original.Models;

namespace Facade.Original;

public class DataRetriever
{
    public ReportData Retrieve()
    {
        Console.WriteLine("Data retrieved");

        return new ReportData() { Title = "Test Data" };
    }
}
