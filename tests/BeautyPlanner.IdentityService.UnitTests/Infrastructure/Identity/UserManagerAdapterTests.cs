namespace BeautyPlanner.IdentityService.UnitTests.Infrastructure.Identity;

public class UserManagerAdapterTests
{
    private readonly IdentityTestContext _context;
    private readonly UserManagerAdapter _sut;

    public UserManagerAdapterTests()
    {
        _context = new IdentityTestContext();
        _sut = new UserManagerAdapter(_context.CreateUserManager());
    }

    private Task EnsureRoleAsync(string roleName)
    {
        var roleManager = _context.CreateRoleManager();
        return roleManager.CreateAsync(new ApplicationRole(roleName));
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAsync_Should_PersistUser_When_Called()
    {
        // Arrange
        var user = new UserBuilder().Build();

        // Act
        var result = await _sut.CreateAsync(user, "Password123!");

        // Assert
        Assert.True(result.Succeeded);

        var loaded = await _sut.FindByIdAsync(user.Id);
        Assert.NotNull(loaded);
        Assert.Equal(user.Id, loaded!.Id);
    }

    [Trait("Category", "CheckPassword")]
    [Fact]
    public async Task CheckPasswordAsync_Should_ReturnTrue_When_PasswordMatches()
    {
        // Arrange
        var user = new UserBuilder().Build();
        await _sut.CreateAsync(user, "Password123!");

        // Act
        var matches = await _sut.CheckPasswordAsync(user, "Password123!");

        // Assert
        Assert.True(matches);
    }

    [Trait("Category", "CheckPassword")]
    [Fact]
    public async Task CheckPasswordAsync_Should_ReturnFalse_When_PasswordDoesNotMatch()
    {
        // Arrange
        var user = new UserBuilder().Build();
        await _sut.CreateAsync(user, "Password123!");

        // Act
        var matches = await _sut.CheckPasswordAsync(user, "WrongPassword123!");

        // Assert
        Assert.False(matches);
    }

    [Trait("Category", "ChangePassword")]
    [Fact]
    public async Task ChangePasswordAsync_Should_UpdatePassword_When_CurrentIsValid()
    {
        // Arrange
        var user = new UserBuilder().Build();
        await _sut.CreateAsync(user, "OldPassword123!");

        // Act
        var result = await _sut.ChangePasswordAsync(user, "OldPassword123!", "NewPassword123!");

        // Assert
        Assert.True(result.Succeeded);
        Assert.True(await _sut.CheckPasswordAsync(user, "NewPassword123!"));
        Assert.False(await _sut.CheckPasswordAsync(user, "OldPassword123!"));
    }

    [Trait("Category", "ChangePassword")]
    [Fact]
    public async Task ChangePasswordAsync_Should_Fail_When_CurrentPasswordIsInvalid()
    {
        // Arrange
        var user = new UserBuilder().Build();
        await _sut.CreateAsync(user, "OldPassword123!");

        // Act
        var result = await _sut.ChangePasswordAsync(user, "WrongCurrent123!", "NewPassword123!");

        // Assert
        Assert.False(result.Succeeded);
        Assert.True(await _sut.CheckPasswordAsync(user, "OldPassword123!"));
    }

    [Trait("Category", "Roles")]
    [Fact]
    public async Task AddToRoleAsync_Should_AssignRole_When_RoleExists()
    {
        // Arrange
        await EnsureRoleAsync(Roles.Client);
        var user = new UserBuilder().Build();
        await _sut.CreateAsync(user, "Password123!");

        // Act
        var result = await _sut.AddToRoleAsync(user, Roles.Client);

        // Assert
        Assert.True(result.Succeeded);

        var roles = await _sut.GetRolesAsync(user);
        Assert.Contains(Roles.Client, roles);
    }

    [Trait("Category", "Roles")]
    [Fact]
    public async Task RemoveFromRoleAsync_Should_RemoveRole_When_UserIsInRole()
    {
        // Arrange
        await EnsureRoleAsync(Roles.Client);
        var user = new UserBuilder().Build();
        await _sut.CreateAsync(user, "Password123!");
        await _sut.AddToRoleAsync(user, Roles.Client);

        // Act
        var result = await _sut.RemoveFromRoleAsync(user, Roles.Client);

        // Assert
        Assert.True(result.Succeeded);

        var roles = await _sut.GetRolesAsync(user);
        Assert.DoesNotContain(Roles.Client, roles);
    }

    [Trait("Category", "Find")]
    [Fact]
    public async Task FindByNameAsync_Should_ReturnUser_When_UsernameExists()
    {
        // Arrange
        var user = new UserBuilder().Build();
        await _sut.CreateAsync(user, "Password123!");

        // Act
        var loaded = await _sut.FindByNameAsync(user.UserName!);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal(user.Id, loaded!.Id);
    }

    [Trait("Category", "Find")]
    [Fact]
    public async Task FindByNameAsync_Should_ReturnNull_When_UsernameDoesNotExist()
    {
        // Act
        var loaded = await _sut.FindByNameAsync("does.not.exist");

        // Assert
        Assert.Null(loaded);
    }

    [Trait("Category", "Find")]
    [Fact]
    public async Task FindByIdAsync_Should_ReturnUser_When_IdExists()
    {
        // Arrange
        var user = new UserBuilder().Build();
        await _sut.CreateAsync(user, "Password123!");

        // Act
        var loaded = await _sut.FindByIdAsync(user.Id);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal(user.Id, loaded!.Id);
    }

    [Trait("Category", "Delete")]
    [Fact]
    public async Task DeleteAsync_Should_RemoveUser_When_UserExists()
    {
        // Arrange
        var user = new UserBuilder().Build();
        await _sut.CreateAsync(user, "Password123!");

        // Act
        var result = await _sut.DeleteAsync(user);

        // Assert
        Assert.True(result.Succeeded);
        Assert.Null(await _sut.FindByIdAsync(user.Id));
    }

    [Trait("Category", "List")]
    [Fact]
    public async Task ListAsync_Should_ReturnAllUsers_When_UsersExist()
    {
        // Arrange
        var user1 = new UserBuilder().WithUsername("user1").WithEmail("user1@example.com").Build();
        var user2 = new UserBuilder().WithUsername("user2").WithEmail("user2@example.com").Build();
        await _sut.CreateAsync(user1, "Password123!");
        await _sut.CreateAsync(user2, "Password123!");

        // Act
        var users = await _sut.ListAsync();

        // Assert
        Assert.Equal(2, users.Count);
        Assert.Contains(users, u => u.UserName == "user1");
        Assert.Contains(users, u => u.UserName == "user2");
    }

    [Trait("Category", "List")]
    [Fact]
    public async Task ListAsync_Should_ReturnEmpty_When_NoUsersExist()
    {
        // Act
        var users = await _sut.ListAsync();

        // Assert
        Assert.Empty(users);
    }
}
