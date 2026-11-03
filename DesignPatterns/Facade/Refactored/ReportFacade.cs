using Facade.Original;

namespace Facade.Refactored;

public class ReportFacade
{
    private readonly DataRetriever _retriever;
    private readonly DataValidator _validator;
    private readonly PdfReportGenerator _generator;
    private readonly EmailSender _sender;

    public ReportFacade(DataRetriever retriever, 
        DataValidator validator, 
        PdfReportGenerator generator, 
        EmailSender sender)
    {
        _retriever = retriever;
        _validator = validator;
        _generator = generator;
        _sender = sender;
    }

    public void GenerateAndSendReport()
    {
        var data = _retriever.Retrieve();
        _validator.Validate(data);
        var report = _generator.Generate(data);
        _sender.Send(report);
    }
}
