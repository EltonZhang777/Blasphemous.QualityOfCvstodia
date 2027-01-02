using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Blasphemous.QualityOfCvstodia;

internal sealed class EffectivePrieDieuBinding
{
    internal enum TargetKind
    {
        PrieDieu,
        Other
    }

    internal enum InputRoute
    {
        None,
        GeneralInteract,
        DedicatedKey
    }

    internal enum PromptKind
    {
        Native,
        DedicatedGlyph,
        DedicatedText
    }

    internal sealed class ActivationFacts
    {
        public TargetKind Target { get; set; }

        public bool RewiredReady { get; set; }

        public bool PlayerAvailable { get; set; }

        public bool GeneralInteractPressed { get; set; }

        public string PressedDedicatedKeyName { get; set; }

        public bool IsJumping { get; set; }

        public bool InteractableWhileJumping { get; set; }

        public bool IsGrabbingCliffLede { get; set; }

        public bool InputBlocked { get; set; }

        public bool OverlappedInteractor { get; set; }
    }

    internal readonly struct ActivationDecision
    {
        private ActivationDecision(InputRoute route)
        {
            Route = route;
        }

        internal InputRoute Route { get; }

        internal bool Activates => Route != InputRoute.None;

        internal static ActivationDecision None => new(InputRoute.None);

        internal static ActivationDecision General => new(InputRoute.GeneralInteract);

        internal static ActivationDecision Dedicated => new(InputRoute.DedicatedKey);
    }

    internal sealed class PromptFacts
    {
        public TargetKind Target { get; set; }

        public string[] NativeGlyphButtonNames { get; set; } = [];
    }

    internal readonly struct PromptDecision
    {
        internal PromptDecision(PromptKind kind, string glyphButtonName, string fallbackText)
        {
            Kind = kind;
            GlyphButtonName = glyphButtonName;
            FallbackText = fallbackText;
        }

        internal PromptKind Kind { get; }

        internal string GlyphButtonName { get; }

        internal string FallbackText { get; }

        internal bool OverridesNativePrompt => Kind != PromptKind.Native;

        internal static PromptDecision Native => new(PromptKind.Native, null, string.Empty);
    }

    private const string DefaultKeyName = "W";

    private static readonly Dictionary<string, string> NativeGlyphAliases = CreateNativeGlyphAliases();

    private static readonly Dictionary<string, string> ReadableKeyNames = CreateReadableKeyNames();

    private readonly bool _dedicatedBindingEnabled;

    private readonly string _dedicatedKeyName;

    internal EffectivePrieDieuBinding(bool dedicatedBindingEnabled, string dedicatedKeyName)
    {
        _dedicatedBindingEnabled = dedicatedBindingEnabled;
        string trimmedKeyName = dedicatedKeyName?.Trim();
        _dedicatedKeyName = string.IsNullOrEmpty(trimmedKeyName) ? DefaultKeyName : trimmedKeyName;
    }

    internal bool UsesDedicatedBinding => _dedicatedBindingEnabled;

    internal string DedicatedKeyName => _dedicatedKeyName;

    internal ActivationDecision DecideActivation(ActivationFacts facts)
    {
        if (facts == null)
        {
            throw new ArgumentNullException(nameof(facts));
        }

        if (!AreVanillaGuardsSatisfied(facts))
        {
            return ActivationDecision.None;
        }

        if (facts.Target == TargetKind.Other)
        {
            return facts.GeneralInteractPressed ? ActivationDecision.General : ActivationDecision.None;
        }

        if (!_dedicatedBindingEnabled)
        {
            return facts.GeneralInteractPressed ? ActivationDecision.General : ActivationDecision.None;
        }

        return KeyMatches(facts.PressedDedicatedKeyName, _dedicatedKeyName)
            ? ActivationDecision.Dedicated
            : ActivationDecision.None;
    }

    internal PromptDecision DecidePrompt(PromptFacts facts)
    {
        if (facts == null)
        {
            throw new ArgumentNullException(nameof(facts));
        }

        if (!_dedicatedBindingEnabled || facts.Target != TargetKind.PrieDieu)
        {
            return PromptDecision.Native;
        }

        string fallbackText = BuildReadableKeyName(_dedicatedKeyName);
        string glyphButtonName = FindMatchingNativeButton(_dedicatedKeyName, facts.NativeGlyphButtonNames);
        if (glyphButtonName == null)
        {
            return new PromptDecision(PromptKind.DedicatedText, null, fallbackText);
        }

        return new PromptDecision(PromptKind.DedicatedGlyph, glyphButtonName, fallbackText);
    }

    private static bool AreVanillaGuardsSatisfied(ActivationFacts facts)
    {
        return facts.RewiredReady
            && facts.PlayerAvailable
            && (!facts.IsJumping || facts.InteractableWhileJumping)
            && !facts.IsGrabbingCliffLede
            && !facts.InputBlocked
            && !facts.OverlappedInteractor;
    }

    private static bool KeyMatches(string pressedKeyName, string activeKeyName)
    {
        return !string.IsNullOrEmpty(pressedKeyName)
            && string.Equals(pressedKeyName, activeKeyName, StringComparison.OrdinalIgnoreCase);
    }

    private static string FindMatchingNativeButton(string keyName, string[] nativeButtonNames)
    {
        if (nativeButtonNames == null || nativeButtonNames.Length == 0)
        {
            return null;
        }

        string[] candidates = GetNativeGlyphCandidates(keyName);
        string match = null;
        for (int i = 0; i < nativeButtonNames.Length; i++)
        {
            string buttonName = nativeButtonNames[i];
            if (!string.IsNullOrEmpty(buttonName) && MatchesAnyCandidate(buttonName, candidates))
            {
                match = buttonName;
            }
        }

        return match;
    }

    private static string[] GetNativeGlyphCandidates(string keyName)
    {
        if (NativeGlyphAliases.TryGetValue(keyName, out string alias))
        {
            return [keyName, alias];
        }

        return [keyName];
    }

    private static bool MatchesAnyCandidate(string buttonName, string[] candidates)
    {
        for (int i = 0; i < candidates.Length; i++)
        {
            string candidate = candidates[i];
            if (string.IsNullOrEmpty(candidate))
            {
                continue;
            }

            if (string.Equals(candidate.Trim(), buttonName.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            string compactButtonName = CompactKeyName(buttonName);
            string compactCandidate = CompactKeyName(candidate);
            if (compactButtonName.Length > 0
                && string.Equals(compactButtonName, compactCandidate, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static string CompactKeyName(string keyName)
    {
        if (string.IsNullOrEmpty(keyName))
        {
            return string.Empty;
        }

        char[] buffer = new char[keyName.Length];
        int length = 0;
        for (int i = 0; i < keyName.Length; i++)
        {
            char c = keyName[i];
            if (char.IsLetterOrDigit(c))
            {
                buffer[length++] = char.ToLowerInvariant(c);
            }
        }

        return new string(buffer, 0, length);
    }

    private static string BuildReadableKeyName(string keyName)
    {
        if (ReadableKeyNames.TryGetValue(keyName, out string readable))
        {
            return readable;
        }

        if (keyName.Length == 1)
        {
            return keyName;
        }

        if (keyName.StartsWith("Alpha", StringComparison.OrdinalIgnoreCase)
            && keyName.Length == 6
            && char.IsDigit(keyName[5]))
        {
            return keyName.Substring(5, 1);
        }

        if (keyName.StartsWith("Keypad", StringComparison.OrdinalIgnoreCase)
            && keyName.Length == 7
            && char.IsDigit(keyName[6]))
        {
            return "Keypad " + keyName.Substring(6, 1);
        }

        return SplitPascalCase(keyName);
    }

    private static string SplitPascalCase(string keyName)
    {
        StringBuilder builder = new(keyName.Length + 4);
        for (int i = 0; i < keyName.Length; i++)
        {
            char current = keyName[i];
            if (i > 0 && char.IsUpper(current) && !char.IsUpper(keyName[i - 1]))
            {
                builder.Append(' ');
            }

            builder.Append(current);
        }

        return builder.ToString();
    }

    private static Dictionary<string, string> CreateNativeGlyphAliases()
    {
        Dictionary<string, string> aliases = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Escape", "ESC" },
            { "Mouse0", "LEFT MOUSE BUTTON" },
            { "Mouse1", "RIGHT MOUSE BUTTON" },
            { "Mouse2", "MOUSE BUTTON 3" },
            { "Mouse3", "MOUSE BUTTON 4" },
            { "Mouse4", "MOUSE BUTTON 5" },
            { "Mouse5", "MOUSE BUTTON 6" },
            { "Mouse6", "MOUSE BUTTON 7" },
            { "KeypadDivide", "KEYPAD /" },
            { "KeypadMultiply", "KEYPAD *" },
            { "KeypadMinus", "KEYPAD -" },
            { "KeypadPlus", "KEYPAD +" },
            { "KeypadPeriod", "KEYPAD ." },
            { "LeftBracket", "[" },
            { "RightBracket", "]" },
            { "Backslash", "\\" },
            { "Semicolon", ";" },
            { "Comma", "," },
            { "Period", "." },
            { "Slash", "/" },
            { "Minus", "-" },
            { "Equals", "=" },
            { "Quote", "\u00B4" }
        };

        for (int digit = 0; digit <= 9; digit++)
        {
            aliases.Add("Alpha" + digit.ToString(CultureInfo.InvariantCulture), digit.ToString(CultureInfo.InvariantCulture));
        }

        return aliases;
    }

    private static Dictionary<string, string> CreateReadableKeyNames()
    {
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Mouse0", "Left Mouse Button" },
            { "Mouse1", "Right Mouse Button" },
            { "Mouse2", "Middle Mouse Button" },
            { "Mouse3", "Mouse Button 4" },
            { "Mouse4", "Mouse Button 5" },
            { "Mouse5", "Mouse Button 6" },
            { "Mouse6", "Mouse Button 7" }
        };
    }
}
