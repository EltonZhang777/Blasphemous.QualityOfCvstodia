using HarmonyLib;
using Tools.Level;
using Tools.Level.Interactables;
using Tools.UI;

namespace Blasphemous.QualityOfCvstodia.Patches;

[HarmonyPatch(typeof(Interactable), "InteractionTriggered", MethodType.Getter)]
internal static class Interactable_GetInteractionTriggered_Patch
{
    [HarmonyPrefix]
    private static bool Prefix(Interactable __instance, ref bool __result)
    {
        if (__instance is not PrieDieu)
        {
            return true;
        }

        bool? decision = PrieDieuBindingRuntime.DecidePrieDieuActivation(__instance);
        if (!decision.HasValue)
        {
            return true;
        }

        __result = decision.Value;
        return false;
    }
}

[HarmonyPatch(typeof(InputIcon), "RefreshIcon")]
internal static class InputIcon_RefreshIcon_Patch
{
    [HarmonyPrefix]
    private static bool Prefix(InputIcon __instance)
    {
        return !PrieDieuBindingRuntime.TryApplyDedicatedPrompt(__instance);
    }
}
