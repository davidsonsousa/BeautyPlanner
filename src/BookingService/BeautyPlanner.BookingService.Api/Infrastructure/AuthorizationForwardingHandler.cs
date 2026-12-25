using System.Net.Http.Headers;

namespace BeautyPlanner.BookingService.Api.Infrastructure;

/// <summary>
/// Forwards the incoming request's Authorization header to inter-service HTTP calls,
/// so that lookup endpoints protected by JWT authentication can be reached with the
/// original caller's token.
/// </summary>
public class AuthorizationForwardingHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthorizationForwardingHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var context = _httpContextAccessor.HttpContext;

        if (context is not null)
        {
            var authorization = context.Request.Headers.Authorization;

            if (authorization.Count > 0)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue(authorization.First()!, authorization.Skip(1).FirstOrDefault());
            }
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
