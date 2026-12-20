using Enitity.Models;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.IntegrationTests.Infrastructure;

namespace WebApi.IntegrationTests.Repositories
{
    public class OrderRepositoryTests(ShopDatabase database) : DatabaseTest(database)
    {
        private const int MissingId = -1;

        [Fact]
        public async Task Post_OrderWithItems_CanBeReadBackWithItems()
        {
            User user = new() { FirstName = "Dana" };
            Product product = new() { Name = "Lamp" };
            await Database.SaveAsync(user, product);
            Order order = new()
            {
                UserId = user.Id,
                Date = new DateOnly(2026, 12, 20),
                Sum = 180,
                OrderItems = [new OrderItem { ProductId = product.Id, Quantity = 2 }]
            };
            await using TestShopContext writeContext = Database.CreateContext();
            await new OrderRepository(writeContext).Post(order);
            await using TestShopContext readContext = Database.CreateContext();

            Order found = await new OrderRepository(readContext).Get(order.Id);

            Assert.Equal(new DateOnly(2026, 12, 20), found.Date);
            Assert.Equal(180, found.Sum);
            OrderItem item = Assert.Single(found.OrderItems);
            Assert.Equal(product.Id, item.ProductId);
            Assert.Equal(2, item.Quantity);
        }

        [Fact]
        public async Task Get_MissingOrder_ReturnsNull()
        {
            await using TestShopContext context = Database.CreateContext();

            Assert.Null(await new OrderRepository(context).Get(MissingId));
        }

        [Fact]
        public async Task Post_UnknownUser_ThrowsAndSavesNothing()
        {
            await AssertNotSavedAsync(new Order { UserId = MissingId });
        }

        [Fact]
        public async Task Post_UnknownProduct_ThrowsAndSavesNothing()
        {
            await AssertNotSavedAsync(new Order { OrderItems = [new OrderItem { ProductId = MissingId, Quantity = 1 }] });
        }

        private async Task AssertNotSavedAsync(Order order)
        {
            await using TestShopContext context = Database.CreateContext();

            await Assert.ThrowsAsync<DbUpdateException>(() => new OrderRepository(context).Post(order));

            await using TestShopContext verification = Database.CreateContext();
            Assert.Empty(verification.Orders);
        }
    }
}
