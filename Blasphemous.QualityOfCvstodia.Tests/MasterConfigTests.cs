using Newtonsoft.Json;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class MasterConfigTests
{
    [Fact]
    public void NewConfigurationEnablesRighteousRiposteEdgeExecutionFixByDefault()
    {
        MasterConfig config = new MasterConfig();

        Assert.True(config.FixRighteousRiposteEdgeExecution);
        Assert.Contains("\"FixRighteousRiposteEdgeExecution\": true", JsonConvert.SerializeObject(config, Formatting.Indented));
    }

    [Fact]
    public void ExistingConfigurationWithoutKeyEnablesRighteousRiposteEdgeExecutionFix()
    {
        MasterConfig config = JsonConvert.DeserializeObject<MasterConfig>("{}")!;

        Assert.True(config.FixRighteousRiposteEdgeExecution);
    }

    [Fact]
    public void ExistingConfigurationWithExplicitFalseKeepsFixDisabled()
    {
        MasterConfig config = JsonConvert.DeserializeObject<MasterConfig>(
            "{\"FixRighteousRiposteEdgeExecution\":false}")!;

        Assert.False(config.FixRighteousRiposteEdgeExecution);
    }

    [Fact]
    public void ExistingConfigurationWithExplicitTrueEnablesFix()
    {
        MasterConfig config = JsonConvert.DeserializeObject<MasterConfig>(
            "{\"FixRighteousRiposteEdgeExecution\":true}")!;

        Assert.True(config.FixRighteousRiposteEdgeExecution);
    }

    [Fact]
    public void ExplicitFalseSurvivesConfigurationRoundTrip()
    {
        MasterConfig config = new MasterConfig
        {
            FixRighteousRiposteEdgeExecution = false
        };

        string json = JsonConvert.SerializeObject(config, Formatting.Indented);
        MasterConfig loaded = JsonConvert.DeserializeObject<MasterConfig>(json)!;

        Assert.False(loaded.FixRighteousRiposteEdgeExecution);
    }
}
