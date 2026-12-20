using System.Net;
using System.Net.Http.Json;
using DTO;
using WebApi.IntegrationTests.Infrastructure;

namespace WebApi.IntegrationTests.Api
{
    public class UsersApiTests(ShopDatabase database, ShopApiFactory factory) : ApiTest(database, factory)
    {
        private const string Url = "/api/users";
        private const string LoginUrl = "/api/users/login";
        private const string StrongPassword = "V7#kqz!Lm29x@Rt";
        private const string OtherStrongPassword = "pQ4$wn8^Zt61&Hd";
        private const int MissingId = 999999;

        private static readonly UserReqDTO Request = new(StrongPassword, "Dana", "Levi", "dana@example.com");

        private async Task<UserResDTO> RegisterAsync()
        {
            HttpResponseMessage response = await Client.PostAsJsonAsync(Url, Request);
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<UserResDTO>())!;
        }

        [Fact]
        public async Task Post_ValidUser_ReturnsCreatedAndLocationWorks()
        {
            HttpResponseMessage response = await Client.PostAsJsonAsync(Url, Request);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            UserResDTO? created = await response.Content.ReadFromJsonAsync<UserResDTO>();
            UserResDTO? found = await Client.GetFromJsonAsync<UserResDTO>(response.Headers.Location);
            Assert.Equal("Dana", found?.FirstName);
            Assert.Equal(created, found);
        }

        [Fact]
        public async Task Post_WeakPassword_ReturnsBadRequest()
        {
            HttpResponseMessage response = await Client.PostAsJsonAsync(Url, Request with { Password = "123456" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Theory]
        [InlineData("""{ "firstName": "Dana", "lastName": "Levi", "email": "dana@example.com" }""")]
        [InlineData("""{ "password": "V7#kqz!Lm29x@Rt", "lastName": "Levi", "email": "dana@example.com" }""")]
        [InlineData("""{ "password": "V7#kqz!Lm29x@Rt", "firstName": "Dana", "email": "dana@example.com" }""")]
        [InlineData("""{ "password": "V7#kqz!Lm29x@Rt", "firstName": "Dana", "lastName": "Levi" }""")]
        [InlineData("""{ "password": "V7#kqz!Lm29x@Rt", "firstName": "Dana", "lastName": "Levi", "email": "not-an-email" }""")]
        [InlineData("""{ "password": "", "firstName": "Dana", "lastName": "Levi", "email": "dana@example.com" }""")]
        [InlineData("{ not json")]
        [InlineData("")]
        public async Task Post_InvalidBody_ReturnsBadRequest(string json)
        {
            HttpResponseMessage response = await Client.PostAsync(Url, Json(json));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Get_MissingUser_ReturnsNoContent()
        {
            HttpResponseMessage response = await Client.GetAsync($"{Url}/{MissingId}");

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task Get_NonNumericId_ReturnsBadRequest()
        {
            HttpResponseMessage response = await Client.GetAsync($"{Url}/abc");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Login_CorrectDetails_ReturnsUser()
        {
            UserResDTO user = await RegisterAsync();

            HttpResponseMessage response = await Client.PostAsJsonAsync(LoginUrl, new UserLoginDTO("dana@example.com", StrongPassword));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(user, await response.Content.ReadFromJsonAsync<UserResDTO>());
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNoContent()
        {
            await RegisterAsync();

            HttpResponseMessage response = await Client.PostAsJsonAsync(LoginUrl, new UserLoginDTO("dana@example.com", "wrong"));

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Theory]
        [InlineData("""{ "email": "dana@example.com" }""")]
        [InlineData("""{ "email": "not-an-email", "password": "secret" }""")]
        public async Task Login_InvalidBody_ReturnsBadRequest(string json)
        {
            HttpResponseMessage response = await Client.PostAsync(LoginUrl, Json(json));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Put_ExistingUser_ChangesDetailsAndPassword()
        {
            UserResDTO user = await RegisterAsync();
            UserReqDTO changes = new(OtherStrongPassword, "Noa", "Cohen", "noa@example.com");

            HttpResponseMessage response = await Client.PutAsJsonAsync($"{Url}/{user.Id}", changes);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            HttpResponseMessage login = await Client.PostAsJsonAsync(LoginUrl, new UserLoginDTO("noa@example.com", OtherStrongPassword));
            Assert.Equal(new UserResDTO(user.Id, "Noa", "Cohen", "noa@example.com"), await login.Content.ReadFromJsonAsync<UserResDTO>());
        }

        [Fact]
        public async Task Put_MissingUser_ReturnsNotFound()
        {
            HttpResponseMessage response = await Client.PutAsJsonAsync($"{Url}/{MissingId}", Request);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Put_WeakPassword_ReturnsBadRequestAndKeepsDetails()
        {
            UserResDTO user = await RegisterAsync();

            HttpResponseMessage response = await Client.PutAsJsonAsync($"{Url}/{user.Id}", Request with { Password = "123456", FirstName = "Noa" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(user, await Client.GetFromJsonAsync<UserResDTO>($"{Url}/{user.Id}"));
        }

        [Fact]
        public async Task AnyUserResponse_Always_OmitsPassword()
        {
            HttpResponseMessage registration = await Client.PostAsJsonAsync(Url, Request);
            HttpResponseMessage user = await Client.GetAsync(registration.Headers.Location);
            HttpResponseMessage login = await Client.PostAsJsonAsync(LoginUrl, new UserLoginDTO("dana@example.com", StrongPassword));

            foreach (HttpResponseMessage response in new[] { registration, user, login })
            {
                string body = await response.Content.ReadAsStringAsync();
                Assert.Contains("Dana", body);
                Assert.DoesNotContain("password", body, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain(StrongPassword, body);
            }
        }
    }
}
