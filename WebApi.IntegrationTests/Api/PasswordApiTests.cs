using System.Net;
using System.Net.Http.Json;
using WebApi.IntegrationTests.Infrastructure;

namespace WebApi.IntegrationTests.Api
{
    public class PasswordApiTests(ShopDatabase database, ShopApiFactory factory) : ApiTest(database, factory)
    {
        private const string Url = "/api/password";

        [Theory]
        [InlineData("", 0)]
        [InlineData("123456", 0)]
        [InlineData("V7#kqz!Lm29x@Rt", 4)]
        public async Task Post_Password_ReturnsScore(string password, int expectedScore)
        {
            HttpResponseMessage response = await Client.PostAsJsonAsync(Url, password);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(expectedScore, await response.Content.ReadFromJsonAsync<int>());
        }

        [Fact]
        public async Task Post_EmptyBody_ReturnsBadRequest()
        {
            HttpResponseMessage response = await Client.PostAsync(Url, Json(""));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
