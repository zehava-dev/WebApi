using Enitity.Models;
using Repository;
using WebApi.IntegrationTests.Infrastructure;

namespace WebApi.IntegrationTests.Repositories
{
    public class CategoryRepositoryTests(ShopDatabase database) : DatabaseTest(database)
    {
        [Fact]
        public async Task Get_EmptyTable_ReturnsEmptyList()
        {
            await using TestShopContext context = Database.CreateContext();

            Assert.Empty(await new CategoryRepository(context).Get());
        }

        [Fact]
        public async Task Get_ExistingCategories_ReturnsAll()
        {
            await Database.SaveAsync(new Category { CategoryName = "Lighting" }, new Category { CategoryName = "Garden" });
            await using TestShopContext context = Database.CreateContext();

            IEnumerable<Category> categories = await new CategoryRepository(context).Get();

            Assert.Equal(["Garden", "Lighting"], categories.Select(category => category.CategoryName).Order());
        }
    }
}
