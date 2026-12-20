using System.Net;
using System.Net.Http.Json;
using DTO;
using Enitity.Models;
using WebApi.IntegrationTests.Infrastructure;

namespace WebApi.IntegrationTests.Api
{
    public class ProductsApiTests(ShopDatabase database, ShopApiFactory factory) : ApiTest(database, factory)
    {
        private const string Url = "/api/product";

        private readonly Category lighting = new() { CategoryName = "Lighting" };
        private readonly Category garden = new() { CategoryName = "Garden" };

        private async Task SaveProductsAsync()
        {
            await Database.SaveAsync(
                new Product { Name = "Lamp", Price = 100, Description = "Desk lamp", ImageUrl = "lamp.jpg", Category = lighting },
                new Product { Name = "Hose", Price = 50, Description = "Long hose", ImageUrl = "hose.jpg", Category = garden },
                new Product { Name = "Gift card", Price = 200, Description = "For any product", ImageUrl = "card.jpg" });
        }

        private async Task<string[]> GetNamesAsync(string query)
        {
            ProductResDTO[]? products = await Client.GetFromJsonAsync<ProductResDTO[]>(Url + query);
            return products!.Select(product => product.ProductName).ToArray();
        }

        [Fact]
        public async Task Get_NoParameters_ReturnsAllProductDetails()
        {
            await SaveProductsAsync();

            ProductResDTO[] products = (await Client.GetFromJsonAsync<ProductResDTO[]>(Url))!;

            Assert.Equal(["Hose", "Lamp", "Gift card"], products.Select(product => product.ProductName));
            Assert.Equal(new ProductResDTO(products[1].id, "Lamp", "Lighting", 100, "Desk lamp", "lamp.jpg"), products[1]);
            Assert.Null(products[2].CategoryName);
        }

        [Fact]
        public async Task Get_NoProducts_ReturnsEmptyList()
        {
            Assert.Empty(await GetNamesAsync(""));
        }

        [Theory]
        [InlineData("?minPrice=100", new[] { "Lamp", "Gift card" })]
        [InlineData("?maxPrice=100", new[] { "Hose", "Lamp" })]
        [InlineData("?desc=lamp", new[] { "Lamp" })]
        [InlineData("?desc=lamp&minPrice=150", new string[0])]
        [InlineData("?position=2&skip=2", new[] { "Gift card" })]
        public async Task Get_QueryStringFilter_ReturnsMatchingProducts(string query, string[] expectedNames)
        {
            await SaveProductsAsync();

            Assert.Equal(expectedNames, await GetNamesAsync(query));
        }

        [Fact]
        public async Task Get_OneCategory_ReturnsItsProducts()
        {
            await SaveProductsAsync();

            Assert.Equal(["Lamp"], await GetNamesAsync($"?categoryId={lighting.Id}"));
        }

        [Fact]
        public async Task Get_RepeatedCategory_ReturnsProductsFromAllOfThem()
        {
            await SaveProductsAsync();

            Assert.Equal(["Hose", "Lamp"], await GetNamesAsync($"?categoryId={lighting.Id}&categoryId={garden.Id}"));
        }

        [Theory]
        [InlineData("?minPrice=abc")]
        [InlineData("?position=abc")]
        [InlineData("?categoryId=abc")]
        public async Task Get_InvalidNumber_ReturnsBadRequest(string query)
        {
            HttpResponseMessage response = await Client.GetAsync(Url + query);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
