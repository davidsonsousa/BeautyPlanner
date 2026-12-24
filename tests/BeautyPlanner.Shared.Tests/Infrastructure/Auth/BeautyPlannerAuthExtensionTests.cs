namespace BeautyPlanner.Shared.Tests.Infrastructure.Auth;

public class BeautyPlannerAuthExtensionTests
{
    [Trait("Category", "Configuration")]
    [Fact]
    public async Task AddBeautyPlannerAuth_Should_RegisterJwtBearerScheme_WithValidationParameters()
    {
        // Arrange
        var services = TestServices.CreateWithBeautyPlannerAuth(new JwtSettingsBuilder().Build());
        using var provider = services.BuildServiceProvider();
        var schemeProvider = provider.GetRequiredService<IAuthenticationSchemeProvider>();
        var optionsMonitor = provider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>();

        // Act
        var scheme = (await schemeProvider.GetSchemeAsync(JwtBearerDefaults.AuthenticationScheme))!;
        var options = optionsMonitor.Get(JwtBearerDefaults.AuthenticationScheme);
        var parameters = options.TokenValidationParameters;

        // Assert
        Assert.Equal(JwtBearerDefaults.AuthenticationScheme, scheme.Name);
        Assert.True(parameters.ValidateIssuer);
        Assert.Equal("BeautyPlanner", parameters.ValidIssuer);
        Assert.True(parameters.ValidateAudience);
        Assert.Equal("BeautyPlanner", parameters.ValidAudience);
        Assert.True(parameters.ValidateIssuerSigningKey);
        Assert.Single(parameters.IssuerSigningKeys!);
        Assert.True(parameters.ValidateLifetime);
    }

    [Trait("Category", "Configuration")]
    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void AddBeautyPlannerAuth_Should_ThrowArgumentException_When_IssuerIsMissing(string? issuer)
    {
        // Arrange
        var settings = new JwtSettingsBuilder().WithIssuer(issuer).Build();

        // Assert
        Assert.Throws<ArgumentException>(() => TestServices.CreateWithBeautyPlannerAuth(settings));
    }

    [Trait("Category", "Configuration")]
    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void AddBeautyPlannerAuth_Should_ThrowArgumentException_When_AudienceIsMissing(string? audience)
    {
        // Arrange
        var settings = new JwtSettingsBuilder().WithAudience(audience).Build();

        // Assert
        Assert.Throws<ArgumentException>(() => TestServices.CreateWithBeautyPlannerAuth(settings));
    }

    [Trait("Category", "Configuration")]
    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void AddBeautyPlannerAuth_Should_ThrowArgumentException_When_SigningKeyIsMissing(string? signingKey)
    {
        // Arrange
        var settings = new JwtSettingsBuilder().WithSigningKey(signingKey).Build();

        // Assert
        Assert.Throws<ArgumentException>(() => TestServices.CreateWithBeautyPlannerAuth(settings));
    }

    [Trait("Category", "Configuration")]
    [Fact]
    public void AddBeautyPlannerAuth_Should_ThrowArgumentOutOfRangeException_When_TokenLifetimeIsNotPositive()
    {
        // Arrange
        var settings = new JwtSettingsBuilder().WithExpiresMinutes(0).Build();

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => TestServices.CreateWithBeautyPlannerAuth(settings));
    }

    [Trait("Category", "Policies")]
    [Theory]
    [InlineData(Roles.Admin, Policies.AdminOnly, true)]
    [InlineData(Roles.Staff, Policies.AdminOnly, false)]
    [InlineData(Roles.Client, Policies.AdminOnly, false)]
    [InlineData(Roles.Admin, Policies.AdminOrStaff, true)]
    [InlineData(Roles.Staff, Policies.AdminOrStaff, true)]
    [InlineData(Roles.Client, Policies.AdminOrStaff, false)]
    [InlineData(Roles.Admin, Policies.Authenticated, true)]
    [InlineData(Roles.Client, Policies.Authenticated, true)]
    public async Task Authorize_Should_GrantAccess_When_UserSatisfiesPolicy(string role, string policy, bool expected)
    {
        // Arrange
        var services = TestServices.CreateWithBeautyPlannerAuth(new JwtSettingsBuilder().Build());
        using var provider = services.BuildServiceProvider();
        var authorizationService = provider.GetRequiredService<IAuthorizationService>();

        var context = new DefaultHttpContext();
        context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, role)], "test"));

        // Act
        var result = await authorizationService.AuthorizeAsync(context.User, null, policy);

        // Assert
        Assert.Equal(expected, result.Succeeded);
    }

    [Trait("Category", "Policies")]
    [Fact]
    public async Task Authorize_Should_DenyAccess_When_UserIsNotAuthenticated()
    {
        // Arrange
        var services = TestServices.CreateWithBeautyPlannerAuth(new JwtSettingsBuilder().Build());
        using var provider = services.BuildServiceProvider();
        var authorizationService = provider.GetRequiredService<IAuthorizationService>();

        var context = new DefaultHttpContext();

        // Act
        var result = await authorizationService.AuthorizeAsync(context.User, null, Policies.Authenticated);

        // Assert
        Assert.False(result.Succeeded);
    }
}
