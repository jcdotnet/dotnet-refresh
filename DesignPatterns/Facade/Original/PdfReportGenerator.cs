using Facade.Original.Models;

namespace Facade.Original;

public class PdfReportGenerator
{
    public string Generate(ReportData data)
    {
        Console.WriteLine("Report generated");

        return "Test PDF report";
    }
}
