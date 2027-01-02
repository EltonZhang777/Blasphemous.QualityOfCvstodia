using Newtonsoft.Json;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class MasterConfigTests
{
    [Fact]
    public void FreshConfigurationEnablesTizonaFreezeFix()
    {
        MasterConfig config = new();

        Assert.True(config.FixTizonaFreeze);
    }

    [Fact]
    public void EmptyConfigurationObjectEnablesTizonaFreezeFix()
    {
        MasterConfig config = Deserialize("{}");

        Assert.True(config.FixTizonaFreeze);
    }

    [Fact]
    public void ConfigurationObjectOmittingTheFieldEnablesTizonaFreezeFix()
    {
        MasterConfig config = Deserialize("{\"UnrelatedSetting\":false}");

        Assert.True(config.FixTizonaFreeze);
    }

    [Fact]
    public void ExplicitFalseValueDisablesTizonaFreezeFix()
    {
        MasterConfig config = Deserialize("{\"FixTizonaFreeze\":false}");

        Assert.False(config.FixTizonaFreeze);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TizonaFreezeFixValueSurvivesSerializationRoundTrip(bool value)
    {
        MasterConfig config = new() { FixTizonaFreeze = value };

        MasterConfig roundTripped = Deserialize(JsonConvert.SerializeObject(config));

        Assert.Equal(value, roundTripped.FixTizonaFreeze);
    }

    private static MasterConfig Deserialize(string json)
    {
        return JsonConvert.DeserializeObject<MasterConfig>(json)!;
    }
}
