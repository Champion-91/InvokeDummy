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
                       Id = 2,
                       Name = "John"
                   });

            var intermediate = new Intermediate(mockAPI.Object);

            // Act
            var result = await intermediate.GetUserById(2);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Id);
            Assert.Equal("John", result.Name);
        }
    }
}
