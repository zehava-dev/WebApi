using DTO;
using Enitity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Service;
using WebApi.Controllers;
using WebApi.Tests.Mapping;

namespace WebApi.Tests.Controllers
{
    public class UsersControllerTests
    {
        private const int UserId = 7;
        private const string Password = "unique-secret-value";

        private static readonly UserReqDTO Request = new(Password, "Dana", "Levi", "dana@example.com");
        private static readonly UserLoginDTO Login = new("dana@example.com", Password);

        private readonly Mock<IUserService> userService = new();
        private readonly Mock<IPasswordService> passwordService = new();
        private readonly Mock<ILogger<UsersController>> logger = new();

        private UsersController CreateController(int? requiredScore = null)
        {
            Dictionary<string, string?> settings = [];
            if (requiredScore != null)
                settings["PasswordStrong"] = requiredScore.ToString();

            IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
            return new UsersController(userService.Object, logger.Object, TestMapper.Create(), passwordService.Object, configuration);
        }

        private void SetPasswordScore(int score) => passwordService.Setup(s => s.Post(Password)).Returns(score);

        [Fact]
        public async Task Get_ExistingUser_ReturnsOkWithUser()
        {
            userService.Setup(s => s.Get(UserId)).ReturnsAsync(new User { Id = UserId, FirstName = "Dana" });

            ActionResult<User> result = await CreateController().Get(UserId);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            UserResDTO user = Assert.IsType<UserResDTO>(ok.Value);
            Assert.Equal(UserId, user.Id);
            Assert.Equal("Dana", user.FirstName);
        }

        [Fact]
        public async Task Get_MissingUser_ReturnsNoContent()
        {
            userService.Setup(s => s.Get(UserId)).ReturnsAsync((User)null!);

            ActionResult<User> result = await CreateController().Get(UserId);

            Assert.IsType<NoContentResult>(result.Result);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(4)]
        public async Task Post_StrongPassword_ReturnsCreatedUser(int score)
        {
            SetPasswordScore(score);
            userService.Setup(s => s.Post(It.IsAny<User>()))
                .Callback<User>(user => user.Id = UserId)
                .ReturnsAsync((User user) => user);

            ActionResult<User> result = await CreateController().Post(Request);

            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), created.ActionName);
            Assert.Equal(UserId, created.RouteValues!["id"]);
            Assert.Equal(new UserResDTO(UserId, "Dana", "Levi", "dana@example.com"), created.Value);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public async Task Post_WeakPassword_ReturnsBadRequestWithoutSaving(int score)
        {
            SetPasswordScore(score);

            ActionResult<User> result = await CreateController().Post(Request);

            Assert.IsType<BadRequestResult>(result.Result);
            userService.Verify(s => s.Post(It.IsAny<User>()), Times.Never);
        }

        [Theory]
        [InlineData(1, 1, true)]
        [InlineData(4, 3, false)]
        public async Task Post_ConfiguredThreshold_IsUsedInsteadOfDefault(int requiredScore, int score, bool isAccepted)
        {
            SetPasswordScore(score);

            ActionResult<User> result = await CreateController(requiredScore).Post(Request);

            Assert.Equal(isAccepted, result.Result is CreatedAtActionResult);
        }

        [Fact]
        public async Task Post_AnyRegistration_NeverLogsPassword()
        {
            SetPasswordScore(4);

            await CreateController().Post(Request);

            string[] messages = logger.Invocations
                .Where(invocation => invocation.Method.Name == nameof(ILogger.Log))
                .Select(invocation => invocation.Arguments[2].ToString()!)
                .ToArray();
            Assert.NotEmpty(messages);
            Assert.All(messages, message => Assert.DoesNotContain(Password, message));
        }

        [Fact]
        public async Task Post_CorrectLogin_ReturnsOkWithUser()
        {
            userService.Setup(s => s.Post(Login)).ReturnsAsync(new User { Id = UserId });

            ActionResult<User> result = await CreateController().Post(Login);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(UserId, Assert.IsType<UserResDTO>(ok.Value).Id);
        }

        [Fact]
        public async Task Post_WrongLogin_ReturnsNoContent()
        {
            userService.Setup(s => s.Post(Login)).ReturnsAsync((User)null!);

            ActionResult<User> result = await CreateController().Post(Login);

            Assert.IsType<NoContentResult>(result.Result);
        }

        [Fact]
        public async Task Put_ExistingUser_ReturnsOk()
        {
            SetPasswordScore(3);
            userService.Setup(s => s.Put(UserId, It.Is<User>(user => user.FirstName == "Dana"))).ReturnsAsync(true);

            Assert.IsType<OkResult>(await CreateController().Put(UserId, Request));
        }

        [Fact]
        public async Task Put_MissingUser_ReturnsNotFound()
        {
            SetPasswordScore(3);
            userService.Setup(s => s.Put(UserId, It.IsAny<User>())).ReturnsAsync(false);

            Assert.IsType<NotFoundResult>(await CreateController().Put(UserId, Request));
        }

        [Fact]
        public async Task Put_WeakPassword_ReturnsBadRequestWithoutSaving()
        {
            SetPasswordScore(2);

            Assert.IsType<BadRequestResult>(await CreateController().Put(UserId, Request));
            userService.Verify(s => s.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }
    }
}
