using Proxy.Refactored.Interfaces;

namespace Proxy.Refactored;

public class DocumentProxy(Document document) : IDocument
{
    public bool IsAuthorized { get; set; }

    public void Display()
    {
        if (IsAuthorized) document.Display();
        else
        {
            Console.WriteLine("Access Denied");
        }
    }
}
