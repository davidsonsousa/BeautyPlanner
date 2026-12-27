var builder = DistributedApplication.CreateBuilder(args);

// Ports are pinned to the exact addresses in each app's Properties/launchSettings.json, and the
// DCP proxy is disabled (isProxied: false) so each app binds directly to that port. That keeps
// hardcoded URLs working: the Identity CORS origins (http://localhost:5000, https://localhost:7443)
// and the Booking Services:* entries in appsettings.Development.json.
builder.AddDotnetProject("identity-api", "../IdentityService/BeautyPlanner.IdentityService.Api/BeautyPlanner.IdentityService.Api.csproj")
       .WithHttpsEndpoint(targetPort: 7290, port: 7290, isProxied: false);

builder.AddDotnetProject("tenant-api", "../TenantService/BeautyPlanner.TenantService.Api/BeautyPlanner.TenantService.Api.csproj")
       .WithHttpsEndpoint(targetPort: 7281, port: 7281, isProxied: false);

builder.AddDotnetProject("client-api", "../ClientService/BeautyPlanner.ClientService.Api/BeautyPlanner.ClientService.Api.csproj")
       .WithHttpsEndpoint(targetPort: 7063, port: 7063, isProxied: false);

builder.AddDotnetProject("staff-api", "../StaffService/BeautyPlanner.StaffService.Api/BeautyPlanner.StaffService.Api.csproj")
       .WithHttpsEndpoint(targetPort: 7234, port: 7234, isProxied: false);

builder.AddDotnetProject("catalog-api", "../CatalogService/BeautyPlanner.CatalogService.Api/BeautyPlanner.CatalogService.Api.csproj")
       .WithHttpsEndpoint(targetPort: 7168, port: 7168, isProxied: false);

builder.AddDotnetProject("booking-api", "../BookingService/BeautyPlanner.BookingService.Api/BeautyPlanner.BookingService.Api.csproj")
       .WithHttpsEndpoint(targetPort: 7152, port: 7152, isProxied: false);

builder.AddDotnetProject("webapp", "../WebApp/BeautyPlanner.Web/BeautyPlanner.Web.csproj")
       .WithHttpEndpoint(targetPort: 5000, port: 5000, isProxied: false)
       .WithHttpsEndpoint(targetPort: 7443, port: 7443, isProxied: false);

builder.Build().Run();
