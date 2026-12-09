using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Text;
using System.Xml;

namespace CoreWcfSoapDemo.Client.Behaviors;

internal class SoapMessageInspector : IClientMessageInspector, IEndpointBehavior
{
    public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
    {
    }

    public void AfterReceiveReply(ref Message reply, object correlationState)
    {
        var buffer = reply.CreateBufferedCopy(int.MaxValue);

        var messageCopy = buffer.CreateMessage();
        reply = buffer.CreateMessage();

        Console.WriteLine("\n--- SOAP RESPONSE ---");
        //Console.WriteLine(messageCopy);

        // Writing the SOAP message to XML to inspect its complete content
        // because ToString() may abbreviate the SOAP Body and hide details
        var xml = new StringBuilder();

        using var writer = XmlWriter.Create(xml, new XmlWriterSettings { Indent = true });

        messageCopy.WriteMessage(writer);
        writer.Flush();

        Console.WriteLine(xml.ToString());
    }

    public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
    {
        clientRuntime.ClientMessageInspectors.Add(this);
    }

    public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
    {
    }

    public object? BeforeSendRequest(ref Message request, IClientChannel channel)
    {
        var buffer = request.CreateBufferedCopy(int.MaxValue);

        var messageCopy = buffer.CreateMessage();
        request = buffer.CreateMessage();

        Console.WriteLine("\n--- SOAP REQUEST ---");
        Console.WriteLine(messageCopy);

        return null;
    }

    public void Validate(ServiceEndpoint endpoint)
    {
    }
}
