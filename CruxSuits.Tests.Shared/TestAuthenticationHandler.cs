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
    public const string UserTokenHeader = "X-Test-User-Token";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var mode = Request.Headers[AuthenticationModeHeader].ToString();
        if (string.Equals(mode, "anonymous", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.NoResult());

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, Options.UserId),
            new(ClaimTypes.Name, Options.UserName)
        };

        if (Options.IncludeFileIdentityClaims)
        {
            claims.AddRange([
                new("user_id", Options.UserId), new("sub", Options.UserId),
                new("user_name", Options.UserName), new("name", Options.UserName),
                new("preferred_username", Options.UserName),
                new("role_id", "10"), new("role_name", "test-role")
            ]);
        }

        if (Request.Headers.ContainsKey(UserTokenHeader))
        {
            claims.Add(new Claim("token_use", "user"));
            if (Options.ServiceScope is { } scope)
                claims.Add(new Claim("scope", scope));
        }
        else if (!string.Equals(mode, "user", StringComparison.OrdinalIgnoreCase) && Options.ServiceScope is { } serviceScope)
        {
            claims.Add(new Claim("token_use", "service"));
            claims.Add(new Claim("scope", serviceScope));
        }

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
    }
}
