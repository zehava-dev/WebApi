using Enitity.Models;
using Moq;
using Repository;
using Service;

namespace WebApi.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> repository = new();
        private readonly ProductService service;

        public ProductServiceTests()
        {
            service = new ProductService(repository.Object);
        }

        [Fact]
        public async Task Get_AllFilters_PassesEachFilterToRepository()
        {
            int?[] categoryIds = [1, 2];
            Product[] products = [new Product()];
            repository.Setup(r => r.Get(2, 10, "lamp", 20, 90, categoryIds)).ReturnsAsync(products);

            Assert.Same(products, await service.Get(2, 10, "lamp", 20, 90, categoryIds));
        }

        [Fact]
        public async Task Get_NoFilters_PassesNullsToRepository()
        {
            Product[] products = [];
            repository.Setup(r => r.Get(0, 0, null, null, null, Array.Empty<int?>())).ReturnsAsync(products);

            Assert.Same(products, await service.Get(0, 0, null, null, null, []));
        }

        [Fact]
        public async Task Get_RepositoryFails_ExceptionReachesCaller()
        {
            repository
                .Setup(r => r.Get(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
                .ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.Get(0, 0, null, null, null, []));
        }
    }
}
