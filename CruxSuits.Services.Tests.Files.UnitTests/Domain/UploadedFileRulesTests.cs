using CruxSuits.Services.Files.Domain;
using Xunit;

namespace CruxSuits.Services.Tests.Files.UnitTests.Domain;

public sealed class UploadedFileRulesTests
{
    [Fact]
    public void Upload_requires_nonempty_content()
    {
        Assert.Throws<ArgumentException>(() => UploadedFileRules.RequireContent([]));
        UploadedFileRules.RequireContent([1]);
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, true)]
    public void Download_route_requires_matching_visibility(bool isPublic, bool privateRoute, bool expected) =>
        Assert.Equal(expected, UploadedFileRules.CanDownload(isPublic, privateRoute));
}
