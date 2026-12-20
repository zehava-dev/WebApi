using Enitity.Models;
using Repository;
using WebApi.IntegrationTests.Infrastructure;

namespace WebApi.IntegrationTests.Repositories
{
    public class ProductRepositoryTests(ShopDatabase database) : DatabaseTest(database)
    {
        private readonly Category lighting = new() { CategoryName = "Lighting" };
        private readonly Category furniture = new() { CategoryName = "Furniture" };
        private readonly Category garden = new() { CategoryName = "Garden" };

        private async Task SaveProductsAsync()
        {
            await Database.SaveAsync(
                new Product { Name = "Table", Price = 300, Description = "Wooden table", Category = furniture },
                new Product { Name = "Lamp", Price = 100, Description = "Desk lamp", Category = lighting },
                new Product { Name = "Hose", Price = 50, Description = "Long hose", Category = garden },
                new Product { Name = "Chandelier", Price = 200, Description = "Ceiling lamp", Category = lighting });
        }

        private async Task<string[]> GetNamesAsync(
            int position = 0, int skip = 0, string? desc = null, int? minPrice = null, int? maxPrice = null, params int?[] categoryId)
        {
            await using TestShopContext context = Database.CreateContext();
            IEnumerable<Product> products = await new ProductRepository(context).Get(position, skip, desc, minPrice, maxPrice, categoryId);
            return products.Select(product => product.Name).ToArray();
        }

        [Fact]
        public async Task Get_EmptyTable_ReturnsEmptyList()
        {
            Assert.Empty(await GetNamesAsync());
        }

        [Fact]
        public async Task Get_NoFilters_ReturnsAllSortedByPrice()
        {
            await SaveProductsAsync();

            Assert.Equal(["Hose", "Lamp", "Chandelier", "Table"], await GetNamesAsync());
        }

        [Fact]
        public async Task Get_SamePrice_SortsById()
        {
            await Database.SaveAsync(new Product { Name = "First", Price = 10 });
            await Database.SaveAsync(new Product { Name = "Second", Price = 10 });

            Assert.Equal(["First", "Second"], await GetNamesAsync());
        }

        [Fact]
        public async Task Get_AnyProduct_IncludesCategory()
        {
            await SaveProductsAsync();
            await using TestShopContext context = Database.CreateContext();

            IEnumerable<Product> products = await new ProductRepository(context).Get(0, 0, "Desk", null, null, []);

            Assert.Equal("Lighting", Assert.Single(products).Category.CategoryName);
        }

        [Fact]
        public async Task Get_Description_ReturnsProductsContainingIt()
        {
            await SaveProductsAsync();

            Assert.Equal(["Lamp", "Chandelier"], await GetNamesAsync(desc: "lamp"));
        }

        [Fact]
        public async Task Get_DescriptionWithoutMatch_ReturnsEmptyList()
        {
            await SaveProductsAsync();

            Assert.Empty(await GetNamesAsync(desc: "bicycle"));
        }

        [Theory]
        [InlineData(200, null, new[] { "Chandelier", "Table" })]
        [InlineData(null, 100, new[] { "Hose", "Lamp" })]
        [InlineData(100, 200, new[] { "Lamp", "Chandelier" })]
        [InlineData(101, 199, new string[0])]
        [InlineData(300, 50, new string[0])]
        public async Task Get_PriceRangeWithoutDescription_ReturnsProductsInRange(int? minPrice, int? maxPrice, string[] expectedNames)
        {
            await SaveProductsAsync();

            Assert.Equal(expectedNames, await GetNamesAsync(minPrice: minPrice, maxPrice: maxPrice));
        }

        [Fact]
        public async Task Get_OneCategoryWithoutDescription_ReturnsItsProducts()
        {
            await SaveProductsAsync();

            Assert.Equal(["Lamp", "Chandelier"], await GetNamesAsync(categoryId: [lighting.Id]));
        }

        [Fact]
        public async Task Get_SeveralCategories_ReturnsProductsFromAllOfThem()
        {
            await SaveProductsAsync();

            Assert.Equal(["Hose", "Table"], await GetNamesAsync(categoryId: [garden.Id, furniture.Id]));
        }

        [Fact]
        public async Task Get_AllFilters_ReturnsOnlyProductsMatchingEveryFilter()
        {
            await SaveProductsAsync();

            Assert.Equal(["Chandelier"], await GetNamesAsync(1, 10, "lamp", 150, 250, lighting.Id));
        }

        [Theory]
        [InlineData(1, 3, new[] { "Hose", "Lamp", "Chandelier" })]
        [InlineData(2, 3, new[] { "Table" })]
        [InlineData(3, 3, new string[0])]
        [InlineData(int.MaxValue, 1000, new string[0])]
        public async Task Get_Page_ReturnsOnlyThatPage(int position, int skip, string[] expectedNames)
        {
            await SaveProductsAsync();

            Assert.Equal(expectedNames, await GetNamesAsync(position, skip));
        }

        [Theory]
        [InlineData(0, 2)]
        [InlineData(2, 0)]
        [InlineData(-1, 2)]
        [InlineData(1, -2)]
        public async Task Get_IncompletePaging_ReturnsAllProducts(int position, int skip)
        {
            await SaveProductsAsync();

            Assert.Equal(4, (await GetNamesAsync(position, skip)).Length);
        }
    }
}
