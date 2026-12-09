using CoreWcfSoapDemo.Client.Behaviors;
using ServiceReference;
using System.ServiceModel;

{
    // Use of the using statement is not recommended. This is because the end of the using statement
    // can cause exceptions that can mask other exceptions you may need to know about. Microsoft learn:
    // https://learn.microsoft.com/en-us/dotnet/framework/wcf/feature-details/accessing-services-using-a-client
    // https://learn.microsoft.com/en-us/dotnet/framework/wcf/samples/use-close-abort-release-wcf-client-resources
    var client = new CustomerServiceClient(
        new BasicHttpBinding(BasicHttpSecurityMode.Transport),
        new EndpointAddress("https://localhost:7130/CustomerService")
    );
    try
    {
        // Call for existing customer
        var customer = await client.GetCustomerAsync(1);

        Console.WriteLine("Customer:");
        Console.WriteLine($"Id: {customer.Id}");
        Console.WriteLine($"Name: {customer.Name}");
        Console.WriteLine($"Email: {customer.Email}");

        client.Close();
    }
    
    catch (CommunicationException exception)
    {
        Console.WriteLine($"Communication error: {exception.Message}");
        client.Abort();
    }
}

{
    var client = new CustomerServiceClient(
        new BasicHttpBinding(BasicHttpSecurityMode.Transport),
        new EndpointAddress("https://localhost:7130/CustomerService")
    );
    // Registering the behavior to inspect SOAP request and response messages
    client.Endpoint.EndpointBehaviors.Add(new SoapMessageInspector());
    try
    {
        // Call for NON-existing customer: throwing exception instead of returning null for this demo
        var customer = await client.GetCustomerAsync(999);

        Console.WriteLine("Customer:");
        Console.WriteLine($"Id: {customer.Id}");
        Console.WriteLine($"Name: {customer.Name}");
        Console.WriteLine($"Email: {customer.Email}");

        client.Close();
    }
    catch (FaultException exception)
    {
        Console.WriteLine($"SOAP Fault: {exception.Message}");
        client.Abort();
    }
    catch (TimeoutException exception)
    {
        Console.WriteLine($"Timeout error: {exception.Message}");
        client.Abort();
    }
    catch (CommunicationException exception)
    {
        Console.WriteLine($"Communication error: {exception.Message}");
        client.Abort();
    }
    catch (Exception exception)
    {
        Console.WriteLine($"Unexpected error: {exception.Message}");
        client.Abort();
    }
}