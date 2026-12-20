using DTO;
using Enitity.Models;
using Repository;
using WebApi.IntegrationTests.Infrastructure;

namespace WebApi.IntegrationTests.Repositories
{
    public class UserRepositoryTests(ShopDatabase database) : DatabaseTest(database)
    {
        private const int MissingId = -1;

        private static User CreateUser() =>
            new() { Email = "dana@example.com", Password = "secret", FirstName = "Dana", LastName = "Levi" };

        [Fact]
        public async Task Post_NewUser_IsSavedWithGeneratedId()
        {
            await using TestShopContext context = Database.CreateContext();

            User saved = await new UserRepository(context).Post(CreateUser());

            await using TestShopContext verification = Database.CreateContext();
            User? stored = await verification.Users.FindAsync(saved.Id);
            Assert.True(saved.Id > 0);
            Assert.Equal("dana@example.com", stored?.Email);
        }

        [Fact]
        public async Task Get_ExistingUser_ReturnsUser()
        {
            User user = CreateUser();
            await Database.SaveAsync(user);
            await using TestShopContext context = Database.CreateContext();

            User found = await new UserRepository(context).Get(user.Id);

            Assert.Equal("Dana", found.FirstName);
        }

        [Fact]
        public async Task Get_MissingUser_ReturnsNull()
        {
            await using TestShopContext context = Database.CreateContext();

            Assert.Null(await new UserRepository(context).Get(MissingId));
        }

        [Fact]
        public async Task Post_CorrectLogin_ReturnsUser()
        {
            User user = CreateUser();
            await Database.SaveAsync(user);
            await using TestShopContext context = Database.CreateContext();

            User found = await new UserRepository(context).Post(new UserLoginDTO("dana@example.com", "secret"));

            Assert.Equal(user.Id, found.Id);
        }

        [Theory]
        [InlineData("dana@example.com", "wrong")]
        [InlineData("other@example.com", "secret")]
        [InlineData("dana@example.com", "")]
        [InlineData("dana@example.com", "' OR '1'='1")]
        public async Task Post_WrongLogin_ReturnsNull(string email, string password)
        {
            await Database.SaveAsync(CreateUser());
            await using TestShopContext context = Database.CreateContext();

            Assert.Null(await new UserRepository(context).Post(new UserLoginDTO(email, password)));
        }

        [Fact]
        public async Task Put_ExistingUser_UpdatesOnlyThatUser()
        {
            User user = CreateUser();
            User otherUser = CreateUser();
            await Database.SaveAsync(user, otherUser);
            await using TestShopContext context = Database.CreateContext();
            User changes = CreateUser();
            changes.FirstName = "Noa";

            bool isUpdated = await new UserRepository(context).Put(user.Id, changes);

            await using TestShopContext verification = Database.CreateContext();
            Assert.True(isUpdated);
            Assert.Equal("Noa", (await verification.Users.FindAsync(user.Id))?.FirstName);
            Assert.Equal("Dana", (await verification.Users.FindAsync(otherUser.Id))?.FirstName);
        }

        [Fact]
        public async Task Put_MissingUser_ReturnsFalseAndCreatesNothing()
        {
            await using TestShopContext context = Database.CreateContext();

            Assert.False(await new UserRepository(context).Put(MissingId, CreateUser()));
            Assert.Empty(context.Users);
        }
    }
}
