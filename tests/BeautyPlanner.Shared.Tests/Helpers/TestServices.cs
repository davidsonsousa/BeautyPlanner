namespace BeautyPlanner.Shared.Tests.Helpers;

public static class TestServices
{
    public static IServiceCollection CreateWithBeautyPlannerAuth(JwtSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [JwtSettings.ConfigurationSectionName + ":Issuer"] = settings.Issuer,
                [JwtSettings.ConfigurationSectionName + ":Audience"] = settings.Audience,
                [JwtSettings.ConfigurationSectionName + ":SigningKey"] = settings.SigningKey,
                [JwtSettings.ConfigurationSectionName + ":ExpiresMinutes"] = settings.ExpiresMinutes.ToString()
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddHttpContextAccessor();

        return services.AddBeautyPlannerAuth(configuration);
    }
}
