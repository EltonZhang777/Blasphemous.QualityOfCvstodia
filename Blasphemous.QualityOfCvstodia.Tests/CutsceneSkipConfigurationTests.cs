using Newtonsoft.Json;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class CutsceneSkipConfigurationTests
{
    [Fact]
    public void NewConfigurationDisablesCutsceneSkipping()
    {
        MasterConfig config = new();

        Assert.False(config.SkipInGameCutscenes);
    }

    [Fact]
    public void MissingCutsceneSkipSettingDeserializesAsDisabled()
    {
        MasterConfig config = JsonConvert.DeserializeObject<MasterConfig>("{}")!;

        Assert.False(config.SkipInGameCutscenes);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExplicitCutsceneSkipSettingSurvivesJsonRoundTrip(bool configuredValue)
    {
        MasterConfig config = new()
        {
            SkipInGameCutscenes = configuredValue
        };

        string json = JsonConvert.SerializeObject(config, Formatting.Indented);
        string expectedJsonValue = configuredValue ? "true" : "false";
        Assert.Contains($"\"SkipInGameCutscenes\": {expectedJsonValue}", json);

        MasterConfig loaded = JsonConvert.DeserializeObject<MasterConfig>(json)!;
        Assert.Equal(configuredValue, loaded.SkipInGameCutscenes);
    }
}
