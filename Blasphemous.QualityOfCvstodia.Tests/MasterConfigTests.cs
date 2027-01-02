using Newtonsoft.Json;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class MasterConfigTests
{
    [Fact]
    public void NewConfig_EnablesPickupTutorialFixByDefault()
    {
        MasterConfig config = new MasterConfig();

        Assert.True(config.PreventTutorialPickupInputLock);
    }

    [Fact]
    public void MissingJsonProperty_UsesEnabledDefault()
    {
        MasterConfig config = JsonConvert.DeserializeObject<MasterConfig>("{}")!;

        Assert.True(config.PreventTutorialPickupInputLock);
    }

    [Theory]
    [InlineData("{\"PreventTutorialPickupInputLock\":true}", true)]
    [InlineData("{\"PreventTutorialPickupInputLock\":false}", false)]
    public void StoredJsonProperty_IsPreserved(string json, bool expected)
    {
        MasterConfig config = JsonConvert.DeserializeObject<MasterConfig>(json)!;

        Assert.Equal(expected, config.PreventTutorialPickupInputLock);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SerializedConfig_RoundTripsBothValues(bool value)
    {
        MasterConfig original = new MasterConfig
        {
            PreventTutorialPickupInputLock = value,
        };

        string json = JsonConvert.SerializeObject(original, Formatting.Indented);
        MasterConfig restored = JsonConvert.DeserializeObject<MasterConfig>(json)!;

        Assert.Equal(value, restored.PreventTutorialPickupInputLock);
    }
}
