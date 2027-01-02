using Blasphemous.QualityOfCvstodia.Components;
using Framework.Managers;
using Gameplay.UI.Others.MenuLogic;
using HarmonyLib;
using System;

namespace Blasphemous.QualityOfCvstodia.Patches;

[HarmonyPatch(
    typeof(PopUpWidget),
    "ShowItemGet",
    new[]
    {
        typeof(string),
        typeof(string),
        typeof(UnityEngine.Sprite),
        typeof(Framework.Managers.InventoryManager.ItemType),
        typeof(float),
        typeof(bool),
    })]
internal static class PopUpWidget_ShowItemGet_TutorialPickupBypass_Patch
{
    [HarmonyPrefix]
    private static void Prefix(PopUpWidget __instance, bool blockPlayer)
    {
        PickupTutorialBypassState state = PickupTutorialBypassContext.GetState(__instance);
        state.IsItemPickupPending = true;
        state.CallerRequestedBlocking = blockPlayer;
        state.BypassTutorialId = null;
    }
}

[HarmonyPatch(typeof(PopUpWidget), "CommonShow", new[] { typeof(string), typeof(float), typeof(bool) })]
internal static class PopUpWidget_CommonShow_TutorialPickupBypass_Patch
{
    [HarmonyPrefix]
    private static void Prefix(
        PopUpWidget __instance,
        ref bool blockPlayer,
        string ___pendingTutorial)
    {
        PickupTutorialBypassState state = PickupTutorialBypassContext.GetState(__instance);
        if (!state.IsItemPickupPending)
        {
            state.BypassTutorialId = null;
            return;
        }

        state.IsItemPickupPending = false;

        bool hasPendingTutorial = !string.IsNullOrEmpty(___pendingTutorial);
        bool tutorialsEnabled = true;
        bool tutorialUnlocked = false;
        if (Core.TutorialManager != null)
        {
            tutorialsEnabled = Core.TutorialManager.TutorialsEnabled;
            tutorialUnlocked = hasPendingTutorial && Core.TutorialManager.IsTutorialUnlocked(___pendingTutorial);
        }

        bool modFixEnabled =
            Main.QualityOfCvstodia != null && Main.QualityOfCvstodia.TutorialPickupInputLockFixEnabled;
        bool bypass = TutorialPickupInputLockPolicy.ShouldBypass(
            modFixEnabled,
            tutorialsEnabled,
            state.CallerRequestedBlocking,
            hasPendingTutorial,
            tutorialUnlocked);

        state.BypassTutorialId = bypass ? ___pendingTutorial : null;
        if (bypass)
        {
            blockPlayer = false;
        }
    }
}

[HarmonyPatch(typeof(PopUpWidget), "SafeEnd")]
internal static class PopUpWidget_SafeEnd_TutorialPickupBypass_Patch
{
    [HarmonyPrefix]
    private static void Prefix(PopUpWidget __instance, ref string ___pendingTutorial)
    {
        PickupTutorialBypassState state = PickupTutorialBypassContext.GetState(__instance);
        string bypassTutorialId = state.BypassTutorialId;
        if (bypassTutorialId != null && string.Equals(___pendingTutorial, bypassTutorialId, StringComparison.Ordinal))
        {
            ___pendingTutorial = string.Empty;
        }

        state.BypassTutorialId = null;
        PickupTutorialBypassContext.Remove(__instance);
    }
}
