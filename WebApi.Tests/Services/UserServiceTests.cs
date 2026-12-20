using DTO;
using Enitity.Models;
using Moq;
using Repository;
using Service;

namespace WebApi.Tests.Services
{
    public class UserServiceTests
    {
        private const int UserId = 7;

        private readonly Mock<IUserRepository> repository = new();
        private readonly UserService service;

        public UserServiceTests()
        {
            service = new UserService(repository.Object);
        }

        [Fact]
        public async Task Get_ExistingUser_ReturnsUserFromRepository()
        {
            User user = new() { Id = UserId };
            repository.Setup(r => r.Get(UserId)).ReturnsAsync(user);

            Assert.Same(user, await service.Get(UserId));
        }

        [Fact]
        public async Task Get_MissingUser_ReturnsNull()
        {
            repository.Setup(r => r.Get(UserId)).ReturnsAsync((User)null!);

            Assert.Null(await service.Get(UserId));
        }

        [Fact]
        public async Task Post_NewUser_ReturnsSavedUser()
        {
            User user = new();
            User savedUser = new() { Id = UserId };
            repository.Setup(r => r.Post(user)).ReturnsAsync(savedUser);

            Assert.Same(savedUser, await service.Post(user));
        }

        [Fact]
        public async Task Post_CorrectLogin_ReturnsUser()
        {
            UserLoginDTO login = new("dana@example.com", "secret");
            User user = new() { Id = UserId };
            repository.Setup(r => r.Post(login)).ReturnsAsync(user);

            Assert.Same(user, await service.Post(login));
        }

        [Fact]
        public async Task Post_WrongLogin_ReturnsNull()
        {
            UserLoginDTO login = new("dana@example.com", "wrong");
            repository.Setup(r => r.Post(login)).ReturnsAsync((User)null!);

            Assert.Null(await service.Post(login));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Put_AnyUser_ReturnsRepositoryResult(bool isUpdated)
        {
            User user = new();
            repository.Setup(r => r.Put(UserId, user)).ReturnsAsync(isUpdated);

            Assert.Equal(isUpdated, await service.Put(UserId, user));
            repository.Verify(r => r.Put(UserId, user), Times.Once);
        }

        [Fact]
        public async Task Post_RepositoryFails_ExceptionReachesCaller()
        {
            repository.Setup(r => r.Post(It.IsAny<User>())).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.Post(new User()));
        }
    }
}
