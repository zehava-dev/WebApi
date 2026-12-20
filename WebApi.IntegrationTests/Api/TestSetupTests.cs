using Enitity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WebApi.IntegrationTests.Infrastructure;

namespace WebApi.IntegrationTests.Api
{
    public class TestSetupTests(ShopDatabase database, ShopApiFactory factory) : ApiTest(database, factory)
    {
        [Fact]
        public void Api_InTests_UsesTemporaryDatabase()
        {
            using IServiceScope scope = Factory.Services.CreateScope();
            _330899386Context context = scope.ServiceProvider.GetRequiredService<_330899386Context>();

            Assert.StartsWith(ShopDatabase.NamePrefix, context.Database.GetDbConnection().Database);
        }

        [Fact]
        public void Api_InTests_HasNoLoggingProviders()
        {
            Assert.Empty(Factory.Services.GetServices<ILoggerProvider>());
        }
    }
}
