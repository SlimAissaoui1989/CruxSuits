using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CruxSuits.Tests.Shared;

public sealed class TestAuthenticationHandler(
    IOptionsMonitor<TestAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder) : AuthenticationHandler<TestAuthenticationOptions>(options, logger, encoder)
{
    public const string SchemeName = "Test";
    public const string AuthenticationModeHeader = "X-Test-Auth";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var mode = GetAuthenticationMode();
        if (mode == TestAuthenticationMode.Anonymous)
            return Task.FromResult(AuthenticateResult.NoResult());

        var claims = CreateClaims(mode);
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    // Reads the requested mode, preserving the legacy user header and default server mode.
    private TestAuthenticationMode GetAuthenticationMode()
    {
        var mode = Request.Headers[AuthenticationModeHeader].ToString().ToLowerInvariant();

        switch (mode.ToLowerInvariant())
        {
            case "anonymous":
                return TestAuthenticationMode.Anonymous;
            case "user":
                return TestAuthenticationMode.User;
            case "service":
                return TestAuthenticationMode.Service;
            default:
                return TestAuthenticationMode.Anonymous;
        }
    }

    // Creates the configured test identity and the claims used by authorization policies.
    private List<Claim> CreateClaims(TestAuthenticationMode mode)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, Options.UserId),
            new(ClaimTypes.Name, Options.UserName)
        };
        claims.AddRange([
            new("user_id", Options.UserId), new("sub", Options.UserId),
            new("user_name", Options.UserName), new("name", Options.UserName),
            new("preferred_username", Options.UserName),
            new("role_id", "10"), new("role_name", "test-role")
        ]);

        if (mode == TestAuthenticationMode.User)
            claims.Add(new Claim("token_use", "user"));

        if (Options.ServiceScope is not null)
        {
            if (mode == TestAuthenticationMode.Service)
                claims.Add(new Claim("token_use", "service"));

            claims.Add(new Claim("scope", Options.ServiceScope));
        }

        return claims;
    }
}
