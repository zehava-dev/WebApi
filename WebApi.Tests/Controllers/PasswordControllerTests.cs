using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;

namespace WebApi.Tests.Controllers
{
    public class PasswordControllerTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(4)]
        public void Post_AnyPassword_ReturnsOkWithScore(int score)
        {
            Mock<IPasswordService> service = new();
            service.Setup(s => s.Post("some password")).Returns(score);

            IActionResult result = new PasswordController(service.Object).Post("some password");

            Assert.Equal(score, Assert.IsType<OkObjectResult>(result).Value);
        }
    }
}
