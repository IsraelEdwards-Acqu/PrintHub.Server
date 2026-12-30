using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace PrintHub.Api.Services;

public static class NeonSessionAuthenticationDefaults
{
    public const string Scheme = "NeonSession";
    public const string CookieHeader = "X-Neon-Session-Cookie";
}

public sealed class NeonSessionAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IHttpClientFactory _httpClientFactory;

    public NeonSessionAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IHttpClientFactory httpClientFactory)
        : base(options, logger, encoder)
    {
        _httpClientFactory = httpClientFactory;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string cookie = Request.Headers[NeonSessionAuthenticationDefaults.CookieHeader].ToString();
        if (string.IsNullOrWhiteSpace(cookie))
        {
            return AuthenticateResult.NoResult();
        }

        if (cookie.Length > 16_384)
        {
            return AuthenticateResult.Fail("The Neon session header is too large.");
        }

        try
        {
            NeonSession? session = await ValidateSessionAsync(cookie, Context.RequestAborted);
            if (session == null)
            {
                return AuthenticateResult.Fail("Neon Auth did not return an active session.");
            }

            List<Claim> claims =
            [
                new("sub", session.Subject),
                new(ClaimTypes.NameIdentifier, session.Subject)
            ];

            if (!string.IsNullOrWhiteSpace(session.Email))
            {
                claims.Add(new Claim("email", session.Email));
            }

            ClaimsIdentity identity = new(claims, Scheme.Name);
            AuthenticationTicket ticket = new(
                new ClaimsPrincipal(identity),
                Scheme.Name);
            return AuthenticateResult.Success(ticket);
        }
        catch (Exception ex) when (
            ex is HttpRequestException or JsonException or TaskCanceledException)
        {
            Logger.LogWarning(ex, "Neon session validation failed.");
            return AuthenticateResult.Fail("Neon session validation failed.");
        }
    }

    private async Task<NeonSession?> ValidateSessionAsync(
        string cookie,
        CancellationToken cancellationToken)
    {
        using HttpRequestMessage request = CreateNeonRequest("get-session", cookie);
        using HttpResponseMessage response = await _httpClientFactory
            .CreateClient("NeonAuth")
            .SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using JsonDocument document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        JsonElement root = document.RootElement;
        if (root.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        JsonElement user = Property(root, "user");
        string? subject = StringValue(user, "id")
            ?? StringValue(user, "userId")
            ?? StringValue(root, "sub")
            ?? StringValue(root, "id");
        if (string.IsNullOrWhiteSpace(subject))
        {
            return null;
        }

        string? email = StringValue(user, "email") ?? StringValue(root, "email");
        return new NeonSession(subject, email);
    }

    private static HttpRequestMessage CreateNeonRequest(string path, string cookie)
    {
        HttpRequestMessage request = new(HttpMethod.Get, path);
        request.Headers.TryAddWithoutValidation("Cookie", cookie);
        request.Headers.TryAddWithoutValidation("Accept", "application/json");
        return request;
    }

    private static JsonElement Property(JsonElement element, string name)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return default;
        }

        if (element.TryGetProperty(name, out JsonElement value))
        {
            return value;
        }

        foreach (JsonProperty property in element.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return property.Value;
            }
        }

        return default;
    }

    private static string? StringValue(JsonElement element, string name)
    {
        JsonElement value = Property(element, name);
        return value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    }

    private sealed record NeonSession(
        string Subject,
        string? Email);
}
