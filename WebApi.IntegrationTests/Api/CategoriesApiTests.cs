using System.Net.Http.Json;
using DTO;
using Enitity.Models;
using WebApi.IntegrationTests.Infrastructure;

namespace WebApi.IntegrationTests.Api
{
    public class CategoriesApiTests(ShopDatabase database, ShopApiFactory factory) : ApiTest(database, factory)
    {
        private const string Url = "/api/category";

        [Fact]
        public async Task Get_ExistingCategories_ReturnsThem()
        {
            Category category = new() { CategoryName = "Lighting" };
            await Database.SaveAsync(category);

            CategoryDTO[]? categories = await Client.GetFromJsonAsync<CategoryDTO[]>(Url);

            Assert.Equal(new CategoryDTO(category.Id, "Lighting"), Assert.Single(categories!));
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            Assert.Empty((await Client.GetFromJsonAsync<CategoryDTO[]>(Url))!);
        }
    }
}
