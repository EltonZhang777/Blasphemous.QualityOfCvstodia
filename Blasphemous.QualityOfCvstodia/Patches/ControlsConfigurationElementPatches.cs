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
            MeasureFontLineHeight(actionText));

        labelTransform.sizeDelta = new Vector2(labelTransform.sizeDelta.x, labelHeight);
    }

    private static float MeasureFontLineHeight(Text actionText)
    {
        TextGenerationSettings settings = actionText.GetGenerationSettings(Vector2.zero);
        settings.horizontalOverflow = HorizontalWrapMode.Overflow;
        settings.verticalOverflow = VerticalWrapMode.Overflow;
        settings.updateBounds = true;

        float pixelHeight = actionText.cachedTextGeneratorForLayout.GetPreferredHeight(actionText.text, settings);
        return pixelHeight / actionText.pixelsPerUnit;
    }
}
