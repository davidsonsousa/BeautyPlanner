using BeautyPlanner.Shared.Constants;
using BeautyPlanner.Web.Auth;
using BeautyPlanner.Web.Client;
using BeautyPlanner.Web.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Session-backed authentication (Blazor Web App pattern): the principal and the bearer
// token are stored in the session so static SSR and interactive server rendering agree.
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.Name = "BeautyPlanner.Session";
    options.Cookie.IsEssential = true;
});
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<SessionAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<SessionAuthStateProvider>());
builder.Services.AddScoped<ITokenProvider, SessionTokenProvider>();
builder.Services.AddScoped<AuthService>();

// Authorization policies (names match the APIs' [Authorize(Policy = ...)] attributes).
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Policies.AdminOnly, policy => policy.RequireRole(Roles.Admin));
    options.AddPolicy(Policies.AdminOrStaff, policy => policy.RequireRole(Roles.Admin, Roles.Staff));
    options.AddPolicy(Policies.Authenticated, policy => policy.RequireAuthenticatedUser());
});

// Typed API clients: one named HttpClient per service, each attaching the session bearer token.
// AddHttpMessageHandler<T> resolves the handler from DI, so it must be registered first.
builder.Services.AddTransient<BearerTokenHandler>();
builder.Services.AddHttpClient<IdentityClient>(client => client.BaseAddress = BaseAddress(builder.Configuration, "Services:IdentityUrl", "https://localhost:7290"))
    .AddHttpMessageHandler<BearerTokenHandler>();
builder.Services.AddHttpClient<TenantClient>(client => client.BaseAddress = BaseAddress(builder.Configuration, "Services:TenantUrl", "https://localhost:7281"))
    .AddHttpMessageHandler<BearerTokenHandler>();
builder.Services.AddHttpClient<ClientsClient>(client => client.BaseAddress = BaseAddress(builder.Configuration, "Services:ClientUrl", "https://localhost:7063"))
    .AddHttpMessageHandler<BearerTokenHandler>();
builder.Services.AddHttpClient<StaffClient>(client => client.BaseAddress = BaseAddress(builder.Configuration, "Services:StaffUrl", "https://localhost:7234"))
    .AddHttpMessageHandler<BearerTokenHandler>();
builder.Services.AddHttpClient<CatalogClient>(client => client.BaseAddress = BaseAddress(builder.Configuration, "Services:CatalogUrl", "https://localhost:7168"))
    .AddHttpMessageHandler<BearerTokenHandler>();
builder.Services.AddHttpClient<BookingClient>(client => client.BaseAddress = BaseAddress(builder.Configuration, "Services:BookingUrl", "https://localhost:7152"))
    .AddHttpMessageHandler<BearerTokenHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// 404 = unknown route; 401/403 = a page with an [Authorize] policy the current user does not satisfy.
app.UseStatusCodePagesWithReExecute("/not-found", "404;401;403", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseSession();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();

static Uri BaseAddress(IConfiguration configuration, string key, string fallback)
{
    var value = configuration[key] ?? fallback;
    return new Uri(value.EndsWith('/') ? value : value + "/");
}
