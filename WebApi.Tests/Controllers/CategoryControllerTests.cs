using DTO;
using Enitity.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;
using WebApi.Tests.Mapping;

namespace WebApi.Tests.Controllers
{
    public class CategoryControllerTests
    {
        private readonly Mock<ICategoryService> service = new();
        private readonly CategoryController controller;

        public CategoryControllerTests()
        {
            controller = new CategoryController(service.Object, TestMapper.Create());
        }

        [Fact]
        public async Task Get_ExistingCategories_ReturnsOkWithCategories()
        {
            service.Setup(s => s.Get()).ReturnsAsync([new Category { Id = 2, CategoryName = "Lighting" }]);

            ActionResult<IEnumerable<Product>> result = await controller.Get();

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            IEnumerable<CategoryDTO> categories = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value);
            Assert.Equal(new CategoryDTO(2, "Lighting"), Assert.Single(categories));
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsOkWithEmptyList()
        {
            service.Setup(s => s.Get()).ReturnsAsync([]);

            ActionResult<IEnumerable<Product>> result = await controller.Get();

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value));
        }

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNotFound()
        {
            service.Setup(s => s.Get()).ReturnsAsync((IEnumerable<Category>)null!);

            ActionResult<IEnumerable<Product>> result = await controller.Get();

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
