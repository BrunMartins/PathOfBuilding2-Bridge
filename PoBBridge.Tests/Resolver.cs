using PoBBridge.Services;

namespace PoBBridge.Tests;

public class Resolver
{
    [Theory]
    [InlineData("1")]
    [InlineData("true")]
    [InlineData("TRUE")]
    public void GetBuildsPath_SamplesOnPathUnset_ReturnsSamplesNoWarningSamplesTrue(
        string useSamples
    )
    {
        var result = PoBBuildsFolderResolver.GetBuildsPath(null, useSamples);

        Assert.Equal(Path.Combine(AppContext.BaseDirectory, "samples"), result.Path);
        Assert.Null(result.Warning);
        Assert.True(result.IsSamples);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("true")]
    [InlineData("TRUE")]
    public void GetBuildsPath_SamplesOnPathSet_ReturnsSamplesWithWarningSamplesTrue(
        string useSamples
    )
    {
        var result = PoBBuildsFolderResolver.GetBuildsPath("/should/return/samples", useSamples);

        Assert.Equal(Path.Combine(AppContext.BaseDirectory, "samples"), result.Path);
        Assert.Contains("POB_BUILDS_PATH", result.Warning);
        Assert.True(result.IsSamples);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("false")]
    [InlineData("FALSE")]
    public void GetBuildsPath_SamplesOffPathSet_ReturnsPathNoWarningSamplesFalse(string? useSamples)
    {
        var result = PoBBuildsFolderResolver.GetBuildsPath("/existing/path", useSamples);

        Assert.Equal("/existing/path", result.Path);
        Assert.Null(result.Warning);
        Assert.False(result.IsSamples);
    }

    [Fact]
    public void GetBuildsPath_SamplesInvalidPathSet_ReturnsPathWithWarningSamplesFalse()
    {
        var result = PoBBuildsFolderResolver.GetBuildsPath("/existing/path", "yes");

        Assert.Equal("/existing/path", result.Path);
        Assert.Contains("'1' or 'true'", result.Warning);
        Assert.False(result.IsSamples);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData(null, "")]
    [InlineData(null, "0")]
    [InlineData(null, "false")]
    [InlineData(null, "FALSE")]
    public void GetBuildsPath_SamplesOffPathUnset_ReturnsNullNoWarningSamplesFalse(
        string? path,
        string? useSamples
    )
    {
        var result = PoBBuildsFolderResolver.GetBuildsPath(path, useSamples);

        Assert.Null(result.Path);
        Assert.Null(result.Warning);
        Assert.False(result.IsSamples);
    }
}
