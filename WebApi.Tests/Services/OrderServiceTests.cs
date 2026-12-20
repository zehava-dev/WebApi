using Enitity.Models;
using Moq;
using Repository;
using Service;

namespace WebApi.Tests.Services
{
    public class OrderServiceTests
    {
        private const int OrderId = 3;

        private readonly Mock<IOrderRepository> repository = new();
        private readonly OrderService service;

        public OrderServiceTests()
        {
            service = new OrderService(repository.Object);
        }

        [Fact]
        public async Task Get_ExistingOrder_ReturnsOrderFromRepository()
        {
            Order order = new() { Id = OrderId };
            repository.Setup(r => r.Get(OrderId)).ReturnsAsync(order);

            Assert.Same(order, await service.Get(OrderId));
        }

        [Fact]
        public async Task Get_MissingOrder_ReturnsNull()
        {
            repository.Setup(r => r.Get(OrderId)).ReturnsAsync((Order)null!);

            Assert.Null(await service.Get(OrderId));
        }

        [Fact]
        public async Task Post_NewOrder_ReturnsSavedOrder()
        {
            Order order = new();
            Order savedOrder = new() { Id = OrderId };
            repository.Setup(r => r.Post(order)).ReturnsAsync(savedOrder);

            Assert.Same(savedOrder, await service.Post(order));
        }

        [Fact]
        public async Task Post_RepositoryFails_ExceptionReachesCaller()
        {
            repository.Setup(r => r.Post(It.IsAny<Order>())).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.Post(new Order()));
        }
    }
}
