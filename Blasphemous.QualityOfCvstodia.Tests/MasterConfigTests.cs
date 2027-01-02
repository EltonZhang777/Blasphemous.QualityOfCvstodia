using Newtonsoft.Json;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class MasterConfigTests
{
    [Fact]
    public void NewConfigurationEnablesKeybindingLabelFix()
    {
        MasterConfig config = new MasterConfig();

        Assert.True(config.FixKeybindingLabelTruncation);
    }

    [Theory]
    [InlineData("{}", true)]
    [InlineData("{\"FixKeybindingLabelTruncation\":true}", true)]
    [InlineData("{\"FixKeybindingLabelTruncation\":false}", false)]
    public void JsonConfigurationHonorsFixKeybindingLabelTruncation(string json, bool expected)
    {
        MasterConfig config = JsonConvert.DeserializeObject<MasterConfig>(json)!;

        Assert.Equal(expected, config.FixKeybindingLabelTruncation);
    }

    [Fact]
    public void SavedConfigurationRoundTripsDisabledFix()
    {
        MasterConfig config = new MasterConfig { FixKeybindingLabelTruncation = false };

        string json = JsonConvert.SerializeObject(config, Formatting.Indented);
        MasterConfig reloaded = JsonConvert.DeserializeObject<MasterConfig>(json)!;

        Assert.Contains("\"FixKeybindingLabelTruncation\": false", json);
        Assert.False(reloaded.FixKeybindingLabelTruncation);
    }
}
