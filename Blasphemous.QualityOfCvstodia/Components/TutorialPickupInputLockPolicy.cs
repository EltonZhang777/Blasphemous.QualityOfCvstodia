namespace Blasphemous.QualityOfCvstodia.Components;

/// <summary>
/// Pure decision policy for bypassing the vanilla input lock added by a pending pickup tutorial.
/// </summary>
internal static class TutorialPickupInputLockPolicy
{
    internal static bool ShouldBypass(
        bool modFixEnabled,
        bool tutorialsEnabled,
        bool callerRequestedBlocking,
        bool hasPendingTutorial,
        bool tutorialUnlocked)
    {
        return modFixEnabled
            && !tutorialsEnabled
            && !callerRequestedBlocking
            && hasPendingTutorial
            && !tutorialUnlocked;
    }
}
