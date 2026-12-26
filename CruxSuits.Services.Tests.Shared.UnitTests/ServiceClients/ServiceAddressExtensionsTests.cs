using CruxSuits.Services.Shared.ServiceClients;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace CruxSuits.Services.Shared.Tests.UnitTests.ServiceClients;

public sealed class ServiceAddressExtensionsTests
{
    [Theory]
    [InlineData("https://service.test/gateway", "https://service.test/gateway/")]
    [InlineData("https://service.test/gateway/", "https://service.test/gateway/")]
    [InlineData("http://localhost:8080/api", "http://localhost:8080/api/")]
    [InlineData("http://127.0.0.1:8080", "http://127.0.0.1:8080/")]
    public void GetBaseAddress_UsesRequestedKeyAndNormalizesPath(string value, string expected)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Other:BaseUrl"] = "https://other.test/",
            ["Service:BaseUrl"] = value
        }).Build();

        Assert.Equal(expected, configuration.GetBaseAddress("Service:BaseUrl").AbsoluteUri);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("/relative")]
    [InlineData("http://service.test/path")]
    [InlineData("ftp://service.test/path")]
    [InlineData("https://user@service.test/path")]
    [InlineData("https://service.test/path?query=1")]
    [InlineData("https://service.test/path#fragment")]
    public void GetBaseAddress_InvalidAddress_ThrowsWithConfigurationKey(string? value)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Service:BaseUrl"] = value
        }).Build();

        var error = Assert.Throws<InvalidOperationException>(() => configuration.GetBaseAddress("Service:BaseUrl"));
        Assert.Equal("Service:BaseUrl must be an absolute HTTPS URL or a loopback HTTP URL.", error.Message);
        Assert.False(ServiceAddressExtensions.TryGetEndpoint(value, out _));
    }

    [Theory]
    [InlineData("https://identity.test/connect/token")]
    [InlineData("http://localhost:8080/connect/token")]
    public void TryGetEndpoint_ValidAddress_PreservesEndpointPath(string value)
    {
        Assert.True(ServiceAddressExtensions.TryGetEndpoint(value, out var endpoint));
        Assert.Equal(value, endpoint.AbsoluteUri);
    }
}
