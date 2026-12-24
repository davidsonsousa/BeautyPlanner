namespace BeautyPlanner.Shared.Tests.Infrastructure.Auth;

public class HttpUserContextTests
{
    [Trait("Category", "GetCurrentUsername")]
    [Fact]
    public void GetCurrentUsername_Should_ReturnUsername_When_UserIsAuthenticated()
    {
        // Arrange
        var context = new DefaultHttpContext();
        context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "jane.doe")], "test"));

        var accessorMock = new Mock<IHttpContextAccessor>();
        accessorMock.SetupGet(x => x.HttpContext)
                    .Returns(context);

        var userContext = new HttpUserContext(accessorMock.Object);

        // Act
        var username = userContext.GetCurrentUsername();

        // Assert
        Assert.Equal("jane.doe", username);
    }

    [Trait("Category", "GetCurrentUsername")]
    [Fact]
    public void GetCurrentUsername_Should_ReturnSystem_When_ThereIsNoHttpContext()
    {
        // Arrange
        var accessorMock = new Mock<IHttpContextAccessor>();
        accessorMock.SetupGet(x => x.HttpContext)
                    .Returns((HttpContext)null!);

        var userContext = new HttpUserContext(accessorMock.Object);

        // Act
        var username = userContext.GetCurrentUsername();

        // Assert
        Assert.Equal("system", username);
    }
}
