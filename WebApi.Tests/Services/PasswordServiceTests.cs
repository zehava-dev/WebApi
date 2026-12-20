using Service;

namespace WebApi.Tests.Services
{
    public class PasswordServiceTests
    {
        private readonly PasswordService service = new();

        [Theory]
        [InlineData("")]
        [InlineData("123456")]
        [InlineData("password")]
        public void Post_VeryWeakPassword_ReturnsZero(string password)
        {
            Assert.Equal(0, service.Post(password));
        }

        [Theory]
        [InlineData("V7#kqz!Lm29x@Rt")]
        [InlineData("correct horse battery staple")]
        public void Post_StrongPassword_ReturnsFour(string password)
        {
            Assert.Equal(4, service.Post(password));
        }

        [Fact]
        public void Post_LongerRandomPassword_ScoresHigherThanShortOne()
        {
            int shortScore = service.Post("V7#k");
            int longScore = service.Post("V7#kqz!Lm29x@Rt");

            Assert.True(longScore > shortScore);
        }
    }
}
