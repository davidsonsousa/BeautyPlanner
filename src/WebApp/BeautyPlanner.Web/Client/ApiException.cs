namespace BeautyPlanner.Web.Client;

/// <summary>Any API call that failed with a non-2xx status (other than 401).</summary>
public class ApiException : Exception
{
    public int StatusCode { get; }

    public ApiException(int statusCode, string? message)
        : base(message ?? $"The API returned status code {statusCode}.")
    {
        StatusCode = statusCode;
    }

    public static ApiException FromErrorBody(int statusCode, string? body)
    {
        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("error", out var error) &&
                    error.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    return new ApiException(statusCode, error.GetString());
                }
            }
            catch (System.Text.Json.JsonException)
            {
                // fall through to the raw body
            }
        }

        return new ApiException(statusCode, body);
    }
}

/// <summary>Raised when an API call returned 401 Unauthorized. Pages should sign the user out and redirect to /login.</summary>
public class UnauthorizedApiException : ApiException
{
    public UnauthorizedApiException(string? message = null)
        : base(401, message ?? "The session is not authorized. Please sign in again.")
    {
    }
}
