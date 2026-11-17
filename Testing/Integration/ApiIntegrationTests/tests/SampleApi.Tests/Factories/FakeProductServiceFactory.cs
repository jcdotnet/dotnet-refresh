using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SampleApi.Services;
using SampleApi.Tests.TestDoubles;

namespace SampleApi.Tests.Factories;

public class FakeProductServiceFactory : CustomWebApplicationFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IProductService>();
            services.AddSingleton<IProductService, FakeProductService>();
        });
    }

}
