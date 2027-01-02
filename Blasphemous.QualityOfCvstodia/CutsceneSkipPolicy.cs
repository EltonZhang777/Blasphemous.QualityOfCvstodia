namespace Blasphemous.QualityOfCvstodia;

internal static class CutsceneSkipPolicy
{
    internal static CutsceneSkipDisposition Decide(bool skipInGameCutscenes)
    {
        return skipInGameCutscenes
            ? CutsceneSkipDisposition.SkipAsNormallyCompleted
            : CutsceneSkipDisposition.PlayVanilla;
    }
}
