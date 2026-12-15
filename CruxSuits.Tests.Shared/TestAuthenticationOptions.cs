using Microsoft.AspNetCore.Authentication;

namespace CruxSuits.Tests.Shared;

public sealed class TestAuthenticationOptions : AuthenticationSchemeOptions
{
    public const string SharedUserId = "7E570000-7E57-7E57-7E57-000000007E57";

    public string UserId { get; set; } = SharedUserId;
    public string UserName { get; set; } = "test-user";
    public string? ServiceScope { get; set; }
    public bool IncludeFileIdentityClaims { get; set; }
}
