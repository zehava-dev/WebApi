namespace WebApi.IntegrationTests.Infrastructure
{
    [CollectionDefinition(Name)]
    public class DatabaseCollection : ICollectionFixture<ShopDatabase>, ICollectionFixture<ShopApiFactory>
    {
        public const string Name = "Shop database";
    }

    /// <summary>Gives every test an empty database. The shared collection keeps the tests from running in parallel.</summary>
    [Collection(DatabaseCollection.Name)]
    public abstract class DatabaseTest(ShopDatabase database) : IAsyncLifetime
    {
        protected ShopDatabase Database { get; } = database;

        public Task InitializeAsync() => Database.ClearAsync();

        public virtual Task DisposeAsync() => Task.CompletedTask;
    }
}
