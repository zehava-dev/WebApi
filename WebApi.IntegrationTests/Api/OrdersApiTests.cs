using System.Net;
using System.Net.Http.Json;
using DTO;
using Enitity.Models;
using WebApi.IntegrationTests.Infrastructure;

namespace WebApi.IntegrationTests.Api
{
    public class OrdersApiTests(ShopDatabase database, ShopApiFactory factory) : ApiTest(database, factory)
    {
        private const string Url = "/api/order";

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedAndLocationReturnsDateAndItems()
        {
            User user = new() { FirstName = "Dana" };
            Product product = new() { Name = "Lamp" };
            await Database.SaveAsync(user, product);
            DateOnly orderDate = new(2026, 12, 20);
            OrderReqDTO request = new(orderDate, 180, user.Id, [new OrderItemDTO(product.Id, 2)]);

            HttpResponseMessage response = await Client.PostAsJsonAsync(Url, request);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            OrderResDTO? order = await Client.GetFromJsonAsync<OrderResDTO>(response.Headers.Location);
            Assert.NotNull(order);
            Assert.Equal(orderDate, order.OrderDate);
            Assert.Equal(180, order.Sum);
            Assert.Equal(user.Id, order.UserId);
            Assert.Equal(new OrderItemDTO(product.Id, 2), Assert.Single(order.OrderItems));
        }

        [Fact]
        public async Task Get_MissingOrder_ReturnsNoContent()
        {
            HttpResponseMessage response = await Client.GetAsync($"{Url}/999999");

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task Get_NonNumericId_ReturnsBadRequest()
        {
            HttpResponseMessage response = await Client.GetAsync($"{Url}/abc");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Theory]
        [InlineData("""{ "sum": 180 }""")]
        [InlineData("""{ "orderDate": "not-a-date", "orderItems": [] }""")]
        public async Task Post_InvalidBody_ReturnsBadRequest(string json)
        {
            HttpResponseMessage response = await Client.PostAsync(Url, Json(json));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
