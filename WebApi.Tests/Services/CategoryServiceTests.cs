using Enitity.Models;
using Moq;
using Repository;
using Service;

namespace WebApi.Tests.Services
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> repository = new();
        private readonly CategoryService service;

        public CategoryServiceTests()
        {
            service = new CategoryService(repository.Object);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(3)]
        public async Task Get_AnyNumberOfCategories_ReturnsThemAll(int count)
        {
            Category[] categories = Enumerable.Range(1, count).Select(id => new Category { Id = id }).ToArray();
            repository.Setup(r => r.Get()).ReturnsAsync(categories);

            Assert.Same(categories, await service.Get());
        }

        [Fact]
        public async Task Get_RepositoryFails_ExceptionReachesCaller()
        {
            repository.Setup(r => r.Get()).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.Get());
        }
    }
}
