namespace BeautyPlanner.IdentityService.UnitTests.Infrastructure.Identity;

public class RoleManagerAdapterTests
{
    private readonly IdentityTestContext _context;
    private readonly RoleManagerAdapter _sut;

    public RoleManagerAdapterTests()
    {
        _context = new IdentityTestContext();
        _sut = new RoleManagerAdapter(_context.CreateRoleManager());
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAsync_Should_PersistRole_When_Called()
    {
        // Arrange
        var role = new ApplicationRole(Roles.Staff);

        // Act
        var result = await _sut.CreateAsync(role);

        // Assert
        Assert.True(result.Succeeded);

        var loaded = await _sut.FindByNameAsync(Roles.Staff);
        Assert.NotNull(loaded);
        Assert.Equal(Roles.Staff, loaded!.Name);
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAsync_Should_Fail_When_RoleAlreadyExists()
    {
        // Arrange
        await _sut.CreateAsync(new ApplicationRole(Roles.Admin));

        // Act
        var result = await _sut.CreateAsync(new ApplicationRole(Roles.Admin));

        // Assert
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Code == "DuplicateRoleName");
    }

    [Trait("Category", "Find")]
    [Fact]
    public async Task FindByNameAsync_Should_ReturnRole_When_RoleNameExists()
    {
        // Arrange
        await _sut.CreateAsync(new ApplicationRole(Roles.Client));

        // Act
        var loaded = await _sut.FindByNameAsync(Roles.Client);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal(Roles.Client, loaded!.Name);
    }

    [Trait("Category", "Find")]
    [Fact]
    public async Task FindByNameAsync_Should_ReturnNull_When_RoleNameDoesNotExist()
    {
        // Act
        var loaded = await _sut.FindByNameAsync("NoSuchRole");

        // Assert
        Assert.Null(loaded);
    }

    [Trait("Category", "Delete")]
    [Fact]
    public async Task DeleteAsync_Should_RemoveRole_When_RoleExists()
    {
        // Arrange
        var role = new ApplicationRole(Roles.Client);
        await _sut.CreateAsync(role);

        // Act
        var result = await _sut.DeleteAsync(role);

        // Assert
        Assert.True(result.Succeeded);
        Assert.Null(await _sut.FindByNameAsync(Roles.Client));
    }
}
