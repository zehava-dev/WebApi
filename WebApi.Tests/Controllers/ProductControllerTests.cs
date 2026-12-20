using DTO;
using Enitity.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;
using WebApi.Tests.Mapping;

namespace WebApi.Tests.Controllers
{
    public class ProductControllerTests
    {
        private readonly Mock<IProductService> service = new();
        private readonly ProductController controller;

        public ProductControllerTests()
        {
            controller = new ProductController(service.Object, TestMapper.Create());
        }

        [Fact]
        public async Task Get_AllFilters_PassesThemOnAndReturnsProducts()
        {
            int?[] categoryIds = [1, 2];
            service.Setup(s => s.Get(2, 10, "lamp", 20, 90, categoryIds)).ReturnsAsync([new Product { Id = 4, Name = "Lamp" }]);

            ActionResult<IEnumerable<Product>> result = await controller.Get(2, 10, "lamp", 20, 90, categoryIds);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            ProductResDTO product = Assert.Single(Assert.IsAssignableFrom<IEnumerable<ProductResDTO>>(ok.Value));
            Assert.Equal("Lamp", product.ProductName);
        }

        [Fact]
        public async Task Get_NoProducts_ReturnsOkWithEmptyList()
        {
            service.Setup(s => s.Get(0, 0, null, null, null, Array.Empty<int?>())).ReturnsAsync([]);

            ActionResult<IEnumerable<Product>> result = await controller.Get(0, 0, null, null, null, []);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<ProductResDTO>>(ok.Value));
        }

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNotFound()
        {
            service.Setup(s => s.Get(0, 0, null, null, null, Array.Empty<int?>())).ReturnsAsync((IEnumerable<Product>)null!);

            ActionResult<IEnumerable<Product>> result = await controller.Get(0, 0, null, null, null, []);

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
