using Enitity.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace WebApi.IntegrationTests.Infrastructure
{
    /// <summary>A temporary LocalDB database that exists only while the tests run.</summary>
    public sealed class ShopDatabase : IAsyncLifetime
    {
        public const string NamePrefix = "MyShopTests_";
        private const string Server = @"(localdb)\MSSQLLocalDB";

        private readonly string connectionString = new SqlConnectionStringBuilder
        {
            DataSource = Server,
            InitialCatalog = NamePrefix + Guid.NewGuid().ToString("N"),
            IntegratedSecurity = true,
            ConnectTimeout = 60
        }.ConnectionString;

        public TestShopContext CreateContext()
        {
            DbContextOptions<_330899386Context> options = new DbContextOptionsBuilder<_330899386Context>()
                .UseSqlServer(connectionString)
                .Options;
            return new TestShopContext(options);
        }

        public async Task InitializeAsync()
        {
            await using TestShopContext context = CreateContext();
            EnsureTestDatabase(context);
            await context.Database.EnsureCreatedAsync();
        }

        public async Task DisposeAsync()
        {
            await using TestShopContext context = CreateContext();
            EnsureTestDatabase(context);
            await context.Database.EnsureDeletedAsync();
        }

        public async Task ClearAsync()
        {
            await using TestShopContext context = CreateContext();
            EnsureTestDatabase(context);
            await context.OrderItems.ExecuteDeleteAsync();
            await context.Orders.ExecuteDeleteAsync();
            await context.Products.ExecuteDeleteAsync();
            await context.Categories.ExecuteDeleteAsync();
            await context.Users.ExecuteDeleteAsync();
        }

        public async Task SaveAsync(params object[] entities)
        {
            await using TestShopContext context = CreateContext();
            context.AddRange(entities);
            await context.SaveChangesAsync();
        }

        private static void EnsureTestDatabase(TestShopContext context)
        {
            SqlConnectionStringBuilder actual = new(context.Database.GetConnectionString());
            bool isTestDatabase = actual.DataSource == Server
                && actual.InitialCatalog.StartsWith(NamePrefix, StringComparison.Ordinal);
            if (!isTestDatabase)
                throw new InvalidOperationException($"Refusing to change '{actual.InitialCatalog}' on '{actual.DataSource}'.");
        }
    }
}
