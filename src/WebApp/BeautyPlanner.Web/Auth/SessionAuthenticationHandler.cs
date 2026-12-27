using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BeautyPlanner.Web.Auth;

/// <summary>
/// Authentication scheme that exposes the session-stored principal as <see cref="HttpContext.User"/>, so
/// [Authorize] policies work on plain HTTP endpoints in addition to the Blazor components. A challenge
/// redirects the browser to the sign-in form (302) and a forbid redirects to the not-found page, instead
/// of surfacing a raw 401/403.
/// </summary>
public class SessionAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public SessionAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (Context.Session.GetString(SessionKeys.Principal) is { Length: > 0 } serialized
            && PrincipalCodec.Deserialize(serialized) is { } principal)
        {
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
        }

        return Task.FromResult(AuthenticateResult.NoResult());
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Redirect("/login");
        return Task.CompletedTask;
    }

    protected override Task HandleForbiddenAsync(AuthenticationProperties properties)
    {
        Response.Redirect("/not-found");
        return Task.CompletedTask;
    }
}
