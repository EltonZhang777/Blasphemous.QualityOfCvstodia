using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace Blasphemous.QualityOfCvstodia.Patches;

[HarmonyPatch(typeof(ControlsConfigurationElement), "Init")]
internal static class ControlsConfigurationElement_ApplyLabelHeight_Patch
{
    private static void Postfix(ControlsConfigurationElement __instance)
    {
        Text actionText = __instance.actionText;
        RectTransform labelTransform = actionText.rectTransform;
        float labelHeight = KeybindingLabelHeightPolicy.Resolve(
            Main.QualityOfCvstodia.masterConfig.FixKeybindingLabelTruncation,
            KeybindingLabelHeightPolicy.NativeLabelHeight,
            actionText.font.lineHeight);

        labelTransform.sizeDelta = new Vector2(labelTransform.sizeDelta.x, labelHeight);
    }
}
