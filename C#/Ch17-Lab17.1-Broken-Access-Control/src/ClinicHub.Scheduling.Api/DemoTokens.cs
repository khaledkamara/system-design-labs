using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace ClinicHub.Scheduling.Api;

/// <summary>
/// Stands in for real token validation: "Authorization: Demo &lt;userId&gt;;&lt;tenantId&gt;;&lt;role&gt;" is a valid token.
/// The lab assumes every endpoint validates the token; what the endpoints do with it is the lab.
/// </summary>
public sealed class DemoTokenHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string Scheme = "Demo";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (!header.StartsWith(Scheme + " ", StringComparison.Ordinal)) return Task.FromResult(AuthenticateResult.NoResult());

        var parts = header[(Scheme.Length + 1)..].Split(';');
        if (parts.Length != 3) return Task.FromResult(AuthenticateResult.Fail("Bad demo token"));

        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, parts[0]),
            new Claim("tenant_id", parts[1]),
            new Claim(ClaimTypes.Role, parts[2]),
        ], Scheme);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme)));
    }
}

public static class UserExtensions
{
    public static string UserId(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    public static int TenantId(this ClaimsPrincipal user) => int.Parse(user.FindFirstValue("tenant_id") ?? "0");
}
