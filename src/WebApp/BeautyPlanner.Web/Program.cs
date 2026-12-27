using BeautyPlanner.Shared.Constants;
using BeautyPlanner.Web.Auth;
using BeautyPlanner.Web.Client;
using BeautyPlanner.Web.Components;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddAntiforgery();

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

// Authentication scheme that exposes the session-stored principal as HttpContext.User, so [Authorize]
// policies work on plain HTTP endpoints in addition to the Blazor components; challenges redirect to
// the sign-in form (302) and forbidden redirects to /not-found instead of surfacing a raw 401/403.
// AddAuthentication(<name>) makes this the default scheme for both authentication and authorization.
//
// .NET 10 note: WebApplication auto-inserts UseAuthentication/UseAuthorization into the OUTER pipeline,
// which runs BEFORE user middleware such as UseSession. A session-backed handler would then read an
// unconfigured session and throw. We therefore call them explicitly in the source pipeline right after
// UseSession (see below); doing so also sets the flags that suppress the auto-insertion.
const string SessionAuthenticationScheme = "Session";
builder.Services.AddAuthentication(SessionAuthenticationScheme)
    .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>(SessionAuthenticationScheme, _ => { });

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

// 404 = unknown route; 401/403 = an [Authorize] policy the current user does not satisfy
// (backstop: the authentication scheme normally redirects these to /login or /not-found itself).
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseSession();
// Authentication/authorization must run AFTER UseSession: the session-backed handler reads the session
// to build HttpContext.User. Calling them here — instead of relying on the auto-insertion, which in
// .NET 10 lands before user middleware — also sets the flags that suppress that auto-insertion.
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// Sign-in, registration and sign-out are plain HTTP requests, not Blazor circuits: the session
// cannot be written once a circuit's response has started, so these endpoints own those writes.
// The login/register pages stay at /login and /register for display; the forms POST to the /auth/*
// routes below, because a Razor-component @page route claims every HTTP method on its path and would
// shadow a minimal-API endpoint registered on the same route.
// [FromForm] is required: a bare complex-type parameter in a minimal API would otherwise bind from
// the JSON body, rejecting the form-encoded POST with 415 Unsupported Media Type before the handler
// runs. It also auto-validates the antiforgery token during binding — a missing or invalid token is
// rejected with a 400 before the handler body runs, so no manual check is needed here.
app.MapPost("/auth/login", async ([FromForm] LoginFormModel model, AuthService auth) =>
{
    if (!model.Validate(out var errors))
    {
        return Results.Redirect($"/login?error={Uri.EscapeDataString(errors[0])}");
    }

    var result = await auth.LoginAsync(model.Username, model.Password);
    return result.Succeeded
        ? Results.Redirect("/dashboard")
        : Results.Redirect($"/login?error={Uri.EscapeDataString(result.Error ?? "Sign in failed.")}");
});

app.MapPost("/auth/register", async ([FromForm] RegisterFormModel model, AuthService auth) =>
{
    if (!model.Validate(out var errors))
    {
        return Results.Redirect($"/register?error={Uri.EscapeDataString(errors[0])}");
    }

    var result = await auth.RegisterAsync(model.Username, model.Email, model.Password);
    return result.Succeeded
        ? Results.Redirect("/dashboard")
        : Results.Redirect($"/register?error={Uri.EscapeDataString(result.Error ?? "Registration failed.")}");
});

app.MapGet("/signout", async (AuthService auth) =>
{
    await auth.SignOutAsync();
    return Results.Redirect("/login");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();

static Uri BaseAddress(IConfiguration configuration, string key, string fallback)
{
    var value = configuration[key] ?? fallback;
    return new Uri(value.EndsWith('/') ? value : value + "/");
}
