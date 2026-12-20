using System.Text;

namespace WebApi.IntegrationTests.Infrastructure
{
    public abstract class ApiTest(ShopDatabase database, ShopApiFactory factory) : DatabaseTest(database)
    {
        protected ShopApiFactory Factory { get; } = factory;

        protected HttpClient Client { get; } = factory.CreateClient(database);

        protected static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

        public override Task DisposeAsync()
        {
            Client.Dispose();
            return Task.CompletedTask;
        }
    }
}
