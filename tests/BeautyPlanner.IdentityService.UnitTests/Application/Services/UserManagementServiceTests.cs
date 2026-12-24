namespace BeautyPlanner.IdentityService.UnitTests.Application.Services;

public class UserManagementServiceTests
{
    private readonly Mock<IIdentityUserService> _userServiceMock;
    private readonly Mock<IIdentityRoleService> _roleServiceMock;
    private readonly UserManagementService _sut;

    public UserManagementServiceTests()
    {
        _userServiceMock = new Mock<IIdentityUserService>();
        _roleServiceMock = new Mock<IIdentityRoleService>();

        _sut = new UserManagementService(_userServiceMock.Object, _roleServiceMock.Object);
    }

    private static IdentityResult Failed(string message)
        => IdentityResult.Failed([new IdentityError { Code = "TEST_ERROR", Description = message }]);

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateUserAsync_Should_CreateUserWithRole_When_ModelIsValid()
    {
        // Arrange
        var model = new UserBuilder().BuildCreateUserModel(Roles.Staff);
        _roleServiceMock.Setup(x => x.FindByNameAsync(Roles.Staff)).ReturnsAsync(new ApplicationRole(Roles.Staff));

        var sequence = new MockSequence();

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), model.Password))
                        .ReturnsAsync(IdentityResult.Success);

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Staff))
                        .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _sut.CreateUserAsync(model);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        var value = result.Value!;
        Assert.Equal(model.Username, value.Username);
        Assert.Equal(model.Email, value.Email);
        Assert.Single(value.Roles);
        Assert.Equal(Roles.Staff, value.Roles[0]);

        _userServiceMock.Verify(x => x.CreateAsync(It.IsAny<ApplicationUser>(), model.Password), Times.Once);
        _userServiceMock.Verify(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Staff), Times.Once);
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateUserAsync_Should_ReturnFailure_When_UnknownRole()
    {
        // Arrange
        var model = new UserBuilder().BuildCreateUserModel("Superuser");

        // Act
        var result = await _sut.CreateUserAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Unknown role", result.Error);

        _userServiceMock.Verify(x => x.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateUserAsync_Should_ReturnFailure_When_RoleDoesNotExist()
    {
        // Arrange
        var model = new UserBuilder().BuildCreateUserModel(Roles.Client);
        _roleServiceMock.Setup(x => x.FindByNameAsync(Roles.Client)).ReturnsAsync((ApplicationRole?)null);

        // Act
        var result = await _sut.CreateUserAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("does not exist", result.Error);
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateUserAsync_Should_ReturnFailure_When_CreateFails()
    {
        // Arrange
        var model = new UserBuilder().BuildCreateUserModel(Roles.Client);
        _roleServiceMock.Setup(x => x.FindByNameAsync(Roles.Client)).ReturnsAsync(new ApplicationRole(Roles.Client));

        _userServiceMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), model.Password))
                        .ReturnsAsync(Failed("Login already taken."));

        // Act
        var result = await _sut.CreateUserAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Login already taken.", result.Error);
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateUserAsync_Should_ReturnFailure_When_AddToRoleFails()
    {
        // Arrange
        var model = new UserBuilder().BuildCreateUserModel(Roles.Client);
        _roleServiceMock.Setup(x => x.FindByNameAsync(Roles.Client)).ReturnsAsync(new ApplicationRole(Roles.Client));

        _userServiceMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), model.Password))
                        .ReturnsAsync(IdentityResult.Success);

        _userServiceMock.Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Client))
                        .ReturnsAsync(Failed("Role assignment failed."));

        // Act
        var result = await _sut.CreateUserAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Role assignment failed.", result.Error);
    }

    [Trait("Category", "List")]
    [Fact]
    public async Task ListUsersAsync_Should_ReturnUsers_When_UsersFound()
    {
        // Arrange
        var user1 = new UserBuilder().WithUsername("user1").Build();
        var user2 = new UserBuilder().WithUsername("user2").Build();

        _userServiceMock.Setup(x => x.ListAsync())
                        .ReturnsAsync(new List<ApplicationUser> { user1, user2 });

        _userServiceMock.Setup(x => x.GetRolesAsync(user1)).ReturnsAsync(new List<string> { Roles.Client });
        _userServiceMock.Setup(x => x.GetRolesAsync(user2)).ReturnsAsync(new List<string> { Roles.Admin });

        // Act
        var result = await _sut.ListUsersAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(2, result.Value!.Count);
        Assert.Equal(user1.VanityId, result.Value[0].VanityId);
        Assert.Equal(user2.VanityId, result.Value[1].VanityId);
        Assert.Equal(Roles.Client, result.Value[0].Roles[0]);
        Assert.Equal(Roles.Admin, result.Value[1].Roles[0]);
    }

    [Trait("Category", "List")]
    [Fact]
    public async Task ListUsersAsync_Should_ReturnEmpty_When_NoUsers()
    {
        // Arrange
        _userServiceMock.Setup(x => x.ListAsync()).ReturnsAsync(new List<ApplicationUser>());

        // Act
        var result = await _sut.ListUsersAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Trait("Category", "Get")]
    [Fact]
    public async Task GetUserAsync_Should_ReturnUser_When_UserFound()
    {
        // Arrange
        var user = new UserBuilder().Build();
        var roles = new List<string> { Roles.Staff };

        _userServiceMock.Setup(x => x.FindByIdAsync(user.VanityId.ToString("D"))).ReturnsAsync(user);
        _userServiceMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(roles);

        // Act
        var result = await _sut.GetUserAsync(user.VanityId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        var value = result.Value!;
        Assert.Equal(user.VanityId, value.VanityId);
        Assert.Equal(user.UserName, value.Username);
        Assert.Equal(user.Email, value.Email);
        Assert.Equal(roles, value.Roles);
    }

    [Trait("Category", "Get")]
    [Fact]
    public async Task GetUserAsync_Should_ThrowNotFoundException_When_UserNotFound()
    {
        // Arrange
        var vanityId = Guid.NewGuid();
        _userServiceMock.Setup(x => x.FindByIdAsync(vanityId.ToString("D"))).ReturnsAsync((ApplicationUser?)null);

        // Act

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetUserAsync(vanityId));
    }

    [Trait("Category", "SetRoles")]
    [Fact]
    public async Task SetRolesAsync_Should_ReturnFailure_When_RolesIsEmpty()
    {
        // Arrange
        var vanityId = Guid.NewGuid();

        // Act
        var result = await _sut.SetRolesAsync(vanityId, new List<string>());

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("At least one role is required.", result.Error);
    }

    [Trait("Category", "SetRoles")]
    [Fact]
    public async Task SetRolesAsync_Should_ReturnFailure_When_UnknownRole()
    {
        // Arrange
        var vanityId = Guid.NewGuid();

        // Act
        var result = await _sut.SetRolesAsync(vanityId, new List<string> { Roles.Client, "Superuser" });

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Unknown role", result.Error);
    }

    [Trait("Category", "SetRoles")]
    [Fact]
    public async Task SetRolesAsync_Should_ThrowArgumentNullException_When_RolesIsNull()
    {
        // Arrange
        var vanityId = Guid.NewGuid();

        // Act

        // Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.SetRolesAsync(vanityId, null!));
    }

    [Trait("Category", "SetRoles")]
    [Fact]
    public async Task SetRolesAsync_Should_ThrowNotFoundException_When_UserNotFound()
    {
        // Arrange
        var vanityId = Guid.NewGuid();
        _userServiceMock.Setup(x => x.FindByIdAsync(vanityId.ToString("D"))).ReturnsAsync((ApplicationUser?)null);

        // Act

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.SetRolesAsync(vanityId, new List<string> { Roles.Client }));
    }

    [Trait("Category", "SetRoles")]
    [Fact]
    public async Task SetRolesAsync_Should_UpdateRoles_When_Changing()
    {
        // Arrange
        var user = new UserBuilder().Build();
        var newRoles = new List<string> { Roles.Admin, Roles.Staff };

        var sequence = new MockSequence();

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.FindByIdAsync(user.VanityId.ToString("D")))
                        .ReturnsAsync(user);

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.GetRolesAsync(user))
                        .ReturnsAsync(new List<string> { Roles.Client });

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.RemoveFromRoleAsync(user, Roles.Client))
                        .ReturnsAsync(IdentityResult.Success);

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.AddToRoleAsync(user, Roles.Admin))
                        .ReturnsAsync(IdentityResult.Success);

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.AddToRoleAsync(user, Roles.Staff))
                        .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _sut.SetRolesAsync(user.VanityId, newRoles);

        // Assert
        Assert.True(result.IsSuccess);

        _userServiceMock.Verify(x => x.RemoveFromRoleAsync(user, Roles.Client), Times.Once);
        _userServiceMock.Verify(x => x.AddToRoleAsync(user, Roles.Admin), Times.Once);
        _userServiceMock.Verify(x => x.AddToRoleAsync(user, Roles.Staff), Times.Once);
    }

    [Trait("Category", "Delete")]
    [Fact]
    public async Task DeleteUserAsync_Should_DeleteUser_When_UserFound()
    {
        // Arrange
        var user = new UserBuilder().Build();

        var sequence = new MockSequence();

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.FindByIdAsync(user.VanityId.ToString("D")))
                        .ReturnsAsync(user);

        _userServiceMock.InSequence(sequence)
                        .Setup(x => x.DeleteAsync(user))
                        .ReturnsAsync(IdentityResult.Success);

        // Act
        await _sut.DeleteUserAsync(user.VanityId);

        // Assert
        _userServiceMock.Verify(x => x.DeleteAsync(user), Times.Once);
    }

    [Trait("Category", "Delete")]
    [Fact]
    public async Task DeleteUserAsync_Should_ThrowNotFoundException_When_UserNotFound()
    {
        // Arrange
        var vanityId = Guid.NewGuid();
        _userServiceMock.Setup(x => x.FindByIdAsync(vanityId.ToString("D"))).ReturnsAsync((ApplicationUser?)null);

        // Act

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteUserAsync(vanityId));
    }

    [Trait("Category", "Delete")]
    [Fact]
    public async Task DeleteUserAsync_Should_ThrowConflictException_When_DeleteFails()
    {
        // Arrange
        var user = new UserBuilder().Build();

        _userServiceMock.Setup(x => x.FindByIdAsync(user.VanityId.ToString("D"))).ReturnsAsync(user);
        _userServiceMock.Setup(x => x.DeleteAsync(user)).ReturnsAsync(Failed("User has dependent records."));

        // Act

        // Assert
        await Assert.ThrowsAsync<ConflictException>(() => _sut.DeleteUserAsync(user.VanityId));
    }
}
