using Enitity.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace WebApi.IntegrationTests.Infrastructure
{
    public class ShopApiFactory : WebApplicationFactory<Program>
    {
        private ShopDatabase? database;

        public HttpClient CreateClient(ShopDatabase testDatabase)
        {
            database = testDatabase;
            return CreateClient();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureTestServices(services =>
            {
                // Without this, NLog writes to the real log file and emails errors.
                services.RemoveAll<ILoggerProvider>();

                services.RemoveAll<_330899386Context>();
                services.AddTransient<_330899386Context>(_ => database!.CreateContext());
            });
        }
    }
}
