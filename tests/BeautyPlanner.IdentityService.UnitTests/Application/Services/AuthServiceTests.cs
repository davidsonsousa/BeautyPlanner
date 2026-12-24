namespace BeautyPlanner.IdentityService.UnitTests.Application.Services;

public class AuthServiceTests
{
    private readonly Mock<IIdentityUserService> _userServiceMock;
    private readonly Mock<IIdentityRoleService> _roleServiceMock;
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _userServiceMock = new Mock<IIdentityUserService>();
        _roleServiceMock = new Mock<IIdentityRoleService>();

        var tokenGenerator = new JwtTokenGenerator(new JwtSettings
        {
            Issuer = "test-issuer",
            Audience = "test-audience",
            SigningKey = "0123456789012345678901234567890123456789012345678901234567890123",
            ExpiresMinutes = 60
        });

        _sut = new AuthService(_userServiceMock.Object, _roleServiceMock.Object, tokenGenerator);
    }

    private static IdentityResult Failed(string message)
        => IdentityResult.Failed([new IdentityError { Code = "TEST_ERROR", Description = message }]);

    private void SetupExistingClientRole()
    {
        _roleServiceMock.Setup(x => x.FindByNameAsync(Roles.Client))
                        .ReturnsAsync(new ApplicationRole(Roles.Client));
    }

    [Trait("Category", "Register")]
    [Fact]
    public async Task RegisterAsync_Should_CreateUserWithClientRole_When_ModelIsValid()
    {
        // Arrange
        var model = new UserBuilder().BuildRegisterModel();
        SetupExistingClientRole();

        var sequence = new MockSequence();

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), model.Password))
                        .ReturnsAsync(IdentityResult.Success);

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Client))
                        .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _sut.RegisterAsync(model);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        var value = result.Value!;
        Assert.Equal(model.Username, value.Username);
        Assert.Equal(model.Email, value.Email);
        Assert.Single(value.Roles);
        Assert.Equal(Roles.Client, value.Roles[0]);
        Assert.False(string.IsNullOrWhiteSpace(value.Token));

        _userServiceMock.Verify(x => x.CreateAsync(It.IsAny<ApplicationUser>(), model.Password), Times.Once);
        _userServiceMock.Verify(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Client), Times.Once);
    }

    [Trait("Category", "Register")]
    [Fact]
    public async Task RegisterAsync_Should_CreateRole_When_RoleDoesNotExist()
    {
        // Arrange
        var model = new UserBuilder().BuildRegisterModel();
        var role = new ApplicationRole(Roles.Client);

        var callCount = 0;
        _roleServiceMock.Setup(x => x.FindByNameAsync(Roles.Client))
                        .Returns(() => callCount++ == 0
                            ? Task.FromResult<ApplicationRole?>(null)
                            : Task.FromResult<ApplicationRole?>(role));

        _roleServiceMock.Setup(x => x.CreateAsync(It.Is<ApplicationRole>(r => r.Name == Roles.Client)))
                        .ReturnsAsync(IdentityResult.Success);

        _userServiceMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), model.Password))
                        .ReturnsAsync(IdentityResult.Success);

        _userServiceMock.Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Client))
                        .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _sut.RegisterAsync(model);

        // Assert
        Assert.True(result.IsSuccess);

        _roleServiceMock.Verify(x => x.CreateAsync(It.Is<ApplicationRole>(r => r.Name == Roles.Client)), Times.Once);
        _userServiceMock.Verify(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Client), Times.Once);
    }

    [Trait("Category", "Register")]
    [Fact]
    public async Task RegisterAsync_Should_ReturnFailure_When_CreateFails()
    {
        // Arrange
        var model = new UserBuilder().BuildRegisterModel();
        SetupExistingClientRole();

        _userServiceMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), model.Password))
                        .ReturnsAsync(Failed("Login already taken."));

        // Act
        var result = await _sut.RegisterAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Login already taken.", result.Error);

        _userServiceMock.Verify(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
    }

    [Trait("Category", "Register")]
    [Fact]
    public async Task RegisterAsync_Should_ReturnFailure_When_AddToRoleFails()
    {
        // Arrange
        var model = new UserBuilder().BuildRegisterModel();
        SetupExistingClientRole();

        _userServiceMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), model.Password))
                        .ReturnsAsync(IdentityResult.Success);

        _userServiceMock.Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Client))
                        .ReturnsAsync(Failed("Role assignment failed."));

        // Act
        var result = await _sut.RegisterAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Role assignment failed.", result.Error);
    }

    [Trait("Category", "Register")]
    [Fact]
    public async Task RegisterAsync_Should_ThrowArgumentException_When_UsernameIsEmpty()
    {
        // Arrange
        var model = new RegisterModel(string.Empty, "a@b.com", "Password123!");

        // Act

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.RegisterAsync(model));
    }

    [Trait("Category", "Login")]
    [Fact]
    public async Task LoginAsync_Should_ReturnUserWithToken_When_CredentialsValid()
    {
        // Arrange
        var model = new UserBuilder().BuildLoginModel();
        var user = new UserBuilder().Build();
        var roles = new List<string> { Roles.Client };

        var sequence = new MockSequence();

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.FindByNameAsync(model.Username))
                        .ReturnsAsync(user);

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.CheckPasswordAsync(user, model.Password))
                        .ReturnsAsync(true);

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.GetRolesAsync(user))
                        .ReturnsAsync(roles);

        // Act
        var result = await _sut.LoginAsync(model);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        var value = result.Value!;
        Assert.Equal(user.UserName, value.Username);
        Assert.Equal(user.Email, value.Email);
        Assert.Equal(user.VanityId, value.VanityId);
        Assert.Equal(roles, value.Roles);
        Assert.False(string.IsNullOrWhiteSpace(value.Token));

        _userServiceMock.Verify(x => x.CheckPasswordAsync(user, model.Password), Times.Once);
    }

    [Trait("Category", "Login")]
    [Fact]
    public async Task LoginAsync_Should_ReturnFailure_When_UserNotFound()
    {
        // Arrange
        var model = new UserBuilder().BuildLoginModel();
        _userServiceMock.Setup(x => x.FindByNameAsync(model.Username)).ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _sut.LoginAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Invalid username or password.", result.Error);
    }

    [Trait("Category", "Login")]
    [Fact]
    public async Task LoginAsync_Should_ReturnFailure_When_PasswordInvalid()
    {
        // Arrange
        var model = new UserBuilder().BuildLoginModel();
        var user = new UserBuilder().Build();

        _userServiceMock.Setup(x => x.FindByNameAsync(model.Username)).ReturnsAsync(user);
        _userServiceMock.Setup(x => x.CheckPasswordAsync(user, model.Password)).ReturnsAsync(false);

        // Act
        var result = await _sut.LoginAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Invalid username or password.", result.Error);

        _userServiceMock.Verify(x => x.GetRolesAsync(user), Times.Never);
    }

    [Trait("Category", "Login")]
    [Fact]
    public async Task LoginAsync_Should_ThrowArgumentException_When_UsernameIsEmpty()
    {
        // Arrange
        var model = new LoginModel(string.Empty, "Password123!");

        // Act

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.LoginAsync(model));
    }

    [Trait("Category", "Me")]
    [Fact]
    public async Task GetCurrentUserAsync_Should_ReturnUser_When_UserFound()
    {
        // Arrange
        var username = "jane.doe";
        var user = new UserBuilder().Build();
        var roles = new List<string> { Roles.Admin };

        _userServiceMock.Setup(x => x.FindByNameAsync(username)).ReturnsAsync(user);
        _userServiceMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(roles);

        // Act
        var result = await _sut.GetCurrentUserAsync(username);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        var value = result.Value!;
        Assert.Equal(user.VanityId, value.VanityId);
        Assert.Equal(user.UserName, value.Username);
        Assert.Equal(user.Email, value.Email);
        Assert.Equal(roles, value.Roles);
    }

    [Trait("Category", "Me")]
    [Fact]
    public async Task GetCurrentUserAsync_Should_ThrowNotFoundException_When_UserNotFound()
    {
        // Arrange
        var username = "nobody";
        _userServiceMock.Setup(x => x.FindByNameAsync(username)).ReturnsAsync((ApplicationUser?)null);

        // Act

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetCurrentUserAsync(username));
    }

    [Trait("Category", "Me")]
    [Fact]
    public async Task GetCurrentUserAsync_Should_ThrowArgumentException_When_UsernameIsEmpty()
    {
        // Act

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.GetCurrentUserAsync("  "));
    }

    [Trait("Category", "ChangePassword")]
    [Fact]
    public async Task ChangePasswordAsync_Should_ReturnSuccess_When_PasswordChanged()
    {
        // Arrange
        var username = "jane.doe";
        var user = new UserBuilder().Build();
        var model = new UserBuilder().BuildChangePasswordModel();

        _userServiceMock.Setup(x => x.FindByNameAsync(username)).ReturnsAsync(user);
        _userServiceMock.Setup(x => x.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword))
                        .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _sut.ChangePasswordAsync(username, model);

        // Assert
        Assert.True(result.IsSuccess);
        _userServiceMock.Verify(x => x.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword), Times.Once);
    }

    [Trait("Category", "ChangePassword")]
    [Fact]
    public async Task ChangePasswordAsync_Should_ReturnFailure_When_ChangeFails()
    {
        // Arrange
        var username = "jane.doe";
        var user = new UserBuilder().Build();
        var model = new UserBuilder().BuildChangePasswordModel();

        _userServiceMock.Setup(x => x.FindByNameAsync(username)).ReturnsAsync(user);
        _userServiceMock.Setup(x => x.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword))
                        .ReturnsAsync(Failed("Current password is invalid."));

        // Act
        var result = await _sut.ChangePasswordAsync(username, model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Current password is invalid.", result.Error);
    }

    [Trait("Category", "ChangePassword")]
    [Fact]
    public async Task ChangePasswordAsync_Should_ThrowNotFoundException_When_UserNotFound()
    {
        // Arrange
        var username = "nobody";
        var model = new UserBuilder().BuildChangePasswordModel();
        _userServiceMock.Setup(x => x.FindByNameAsync(username)).ReturnsAsync((ApplicationUser?)null);

        // Act

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.ChangePasswordAsync(username, model));
    }

    [Trait("Category", "ChangePassword")]
    [Fact]
    public async Task ChangePasswordAsync_Should_ThrowArgumentException_When_CurrentPasswordIsEmpty()
    {
        // Arrange
        var username = "jane.doe";
        var model = new ChangePasswordModel(string.Empty, "NewPassword123!");

        // Act

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.ChangePasswordAsync(username, model));
    }
}
