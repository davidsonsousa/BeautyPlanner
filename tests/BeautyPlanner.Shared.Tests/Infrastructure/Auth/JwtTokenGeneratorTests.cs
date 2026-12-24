namespace BeautyPlanner.Shared.Tests.Infrastructure.Auth;

public class JwtTokenGeneratorTests
{
    [Trait("Category", "Constructor")]
    [Fact]
    public void Constructor_Should_ThrowArgumentNullException_When_SettingsIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => new JwtTokenGenerator(null!));
    }

    [Trait("Category", "Constructor")]
    [Fact]
    public void Constructor_Should_ThrowArgumentException_When_SettingsAreInvalid()
    {
        Assert.Throws<ArgumentException>(() => new JwtTokenGenerator(new JwtSettingsBuilder().WithIssuer("").Build()));
    }

    [Trait("Category", "Generate")]
    [Fact]
    public void GenerateToken_Should_ThrowArgumentNullException_When_UsernameIsNull()
    {
        // Arrange
        var generator = new JwtTokenGenerator(new JwtSettingsBuilder().Build());

        // Assert
        Assert.Throws<ArgumentNullException>(() => generator.GenerateToken(null!, [Roles.Client]));
    }

    [Trait("Category", "Generate")]
    [Fact]
    public void GenerateToken_Should_ThrowArgumentException_When_UsernameIsEmpty()
    {
        // Arrange
        var generator = new JwtTokenGenerator(new JwtSettingsBuilder().Build());

        // Assert
        Assert.Throws<ArgumentException>(() => generator.GenerateToken(string.Empty, [Roles.Client]));
    }

    [Trait("Category", "Generate")]
    [Fact]
    public async Task GenerateToken_Should_ProduceToken_ThatPassesValidation_WithIdentityAndRoles()
    {
        // Arrange
        var settings = new JwtSettingsBuilder().Build();
        var generator = new JwtTokenGenerator(settings);
        var parameters = GetRegisteredValidationParameters(settings);

        // Act
        var token = generator.GenerateToken("jane.doe", [Roles.Admin, Roles.Staff]);
        var (principal, _) = await new TokenValidator(parameters).ValidateTokenAsync(token);

        // Assert
        Assert.NotNull(principal.Identity);
        Assert.True(principal.Identity.IsAuthenticated);
        Assert.Equal("jane.doe", principal.Identity.Name);
        Assert.True(principal.IsInRole(Roles.Admin));
        Assert.True(principal.IsInRole(Roles.Staff));
        Assert.False(principal.IsInRole(Roles.Client));
    }

    [Trait("Category", "Generate")]
    [Fact]
    public async Task GenerateToken_Should_ProduceToken_ThatIsRejected_When_SignedWithDifferentKey()
    {
        // Arrange
        var token = new JwtTokenGenerator(new JwtSettingsBuilder().Build())
                   .GenerateToken("jane.doe", [Roles.Client]);
        var parameters = GetRegisteredValidationParameters(
            new JwtSettingsBuilder().WithSigningKey("another-very-long-signing-key-for-testing-only-0123456").Build());

        // Assert
        var validator = new TokenValidator(parameters);
        await Assert.ThrowsAnyAsync<SecurityTokenValidationException>(async () => await validator.ValidateTokenAsync(token));
    }

    [Trait("Category", "Generate")]
    [Fact]
    public async Task GenerateToken_Should_ProduceToken_ThatIsRejected_When_IssuerDoesNotMatch()
    {
        // Arrange
        var token = new JwtTokenGenerator(new JwtSettingsBuilder().Build())
                   .GenerateToken("jane.doe", [Roles.Client]);
        var parameters = GetRegisteredValidationParameters(
            new JwtSettingsBuilder().WithIssuer("OtherApp").Build());

        // Assert
        var validator = new TokenValidator(parameters);
        await Assert.ThrowsAnyAsync<SecurityTokenValidationException>(async () => await validator.ValidateTokenAsync(token));
    }

    private static TokenValidationParameters GetRegisteredValidationParameters(JwtSettings settings)
    {
        var services = TestServices.CreateWithBeautyPlannerAuth(settings);
        using var provider = services.BuildServiceProvider();

        return provider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
                       .Get(JwtBearerDefaults.AuthenticationScheme)
                       .TokenValidationParameters;
    }
}
