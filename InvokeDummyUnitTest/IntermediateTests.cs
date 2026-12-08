using InvokeDummyService.Model;
using InvokeDummyIntermediate.Service;
using InvokeDummyService.Contract;
using Moq;
using Xunit;

namespace InvokeDummyUnitTest
{
    public class IntermediateTests
    {
        [Fact]
        public async Task GetUserById_ShouldReturnUser()
        {
            // Arrange
            var mockAPI = new Mock<IInvokeAPI>();

            mockAPI.Setup(x => x.GetUserById(2))
                   .ReturnsAsync(new User
                   {
                       id = 2,
                       userId = 4,
                       title = "John",
                       body="Hello there"
                   });

            var intermediate = new Intermediate(mockAPI.Object);

            // Act
            var result = await intermediate.GetUserById(2);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.id);
            Assert.Equal(4, result.userId);
            Assert.Equal("John", result.title);
            Assert.Equal("Hello there", result.body);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(1256)]
        public async Task GetUserById_InvalidID(int id)
        {
            var mockAPI = new Mock<IInvokeAPI>();
            mockAPI.Setup(x => x.GetUserById(id)).ReturnsAsync(new User());
            var intermediate = new Intermediate(mockAPI.Object);
            var result = await intermediate.GetUserById(id);
            Assert.Null(result);
        }
    }
}
