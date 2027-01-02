using System.Reflection;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class KeybindingLabelHeightPolicyTests
{
    private const float NativeLabelHeight = 20f;
    private const float ExpandedLabelHeight = 24f;

    private static readonly MethodInfo ResolveMethod = typeof(QualityOfCvstodia).Assembly
        .GetType("Blasphemous.QualityOfCvstodia.KeybindingLabelHeightPolicy", true)!
        .GetMethod("Resolve", BindingFlags.Static | BindingFlags.NonPublic)!;

    [Fact]
    public void EnabledTallerFontExpandsLabelHeight()
    {
        Assert.Equal(ExpandedLabelHeight, Resolve(enabled: true, lineHeight: 21.28125f));
    }

    [Theory]
    [InlineData(16f)]
    [InlineData(16.4375f)]
    [InlineData(20f)]
    public void EnabledFittingFontKeepsNativeLabelHeight(float lineHeight)
    {
        Assert.Equal(NativeLabelHeight, Resolve(enabled: true, lineHeight));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-0.5f)]
    [InlineData(-21.28125f)]
    public void EnabledNonPositiveMetricKeepsNativeLabelHeight(float lineHeight)
    {
        Assert.Equal(NativeLabelHeight, Resolve(enabled: true, lineHeight));
    }

    [Fact]
    public void DisabledSwitchKeepsNativeLabelHeightForTallerFont()
    {
        Assert.Equal(NativeLabelHeight, Resolve(enabled: false, lineHeight: 21.28125f));
    }

    [Fact]
    public void ResolvingAgainAfterMetricReturnsToFittingRestoresNativeLabelHeight()
    {
        Assert.Equal(ExpandedLabelHeight, Resolve(enabled: true, lineHeight: 21.28125f));
        Assert.Equal(NativeLabelHeight, Resolve(enabled: true, lineHeight: 20f));
        Assert.Equal(NativeLabelHeight, Resolve(enabled: true, lineHeight: 16.4375f));
    }

    private static float Resolve(bool enabled, float lineHeight)
    {
        return (float)ResolveMethod.Invoke(null, new object[] { enabled, NativeLabelHeight, lineHeight })!;
    }
}
