using System;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class CutsceneSkipPolicyTests
{
    [Fact]
    public void DisabledStartupValueSelectsVanillaPlayback()
    {
        CutsceneSkipDisposition disposition = CutsceneSkipPolicy.Decide(false);

        Assert.Equal(CutsceneSkipDisposition.PlayVanilla, disposition);
    }

    [Fact]
    public void EnabledStartupValueSelectsNormalCompletionSkip()
    {
        CutsceneSkipDisposition disposition = CutsceneSkipPolicy.Decide(true);

        Assert.Equal(CutsceneSkipDisposition.SkipAsNormallyCompleted, disposition);
    }

    [Fact]
    public void ApprovedDispositionsContainOnlyVanillaPlaybackAndNormalCompletion()
    {
        CutsceneSkipDisposition[] dispositions = (CutsceneSkipDisposition[])Enum.GetValues(typeof(CutsceneSkipDisposition));

        Assert.Equal(2, dispositions.Length);
        Assert.Contains(CutsceneSkipDisposition.PlayVanilla, dispositions);
        Assert.Contains(CutsceneSkipDisposition.SkipAsNormallyCompleted, dispositions);
    }
}
