using CoreWCF;
using CoreWCF.Channels;
using CoreWCF.Configuration;
using CoreWCF.Description;
using CoreWcfSoapDemo.Server.Contracts;
using CoreWcfSoapDemo.Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddServiceModelServices() // CoreWCF services
    .AddServiceModelMetadata(); // CoreWCF metadata services (WSDL)

var app = builder.Build();

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder
    .AddService<CustomerService>(options =>
        {
            var urls = builder.Configuration["urls"] ?? throw new InvalidOperationException("No app urls");
            foreach (var url in urls.Split(';'))
                options.BaseAddresses.Add(new Uri($"{url}/CustomerService"));

        })
    // BasicHttpSecurityMode.Transport: Enable transport-level security (HTTPS) for the SOAP endpoint
    .AddServiceEndpoint<CustomerService, ICustomerService>(new BasicHttpBinding(BasicHttpSecurityMode.Transport), "");
});

var metadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
metadataBehavior.HttpGetEnabled = true;
metadataBehavior.HttpsGetEnabled = true;

app.Run();
