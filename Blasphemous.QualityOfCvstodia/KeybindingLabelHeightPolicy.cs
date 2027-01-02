namespace Blasphemous.QualityOfCvstodia;

/// <summary>
/// Resolves the keybinding label height from the fix switch and active label metrics.
/// </summary>
internal static class KeybindingLabelHeightPolicy
{
    internal const float NativeLabelHeight = 20f;
    internal const float ExpandedLabelHeight = 24f;

    /// <summary>
    /// Returns the expanded label height when the fix is enabled and the active label needs more than the native height.
    /// </summary>
    internal static float Resolve(bool fixEnabled, float nativeHeight, float fontLineHeight)
    {
        if (fixEnabled && fontLineHeight > nativeHeight)
        {
            return ExpandedLabelHeight;
        }

        return nativeHeight;
    }
}
