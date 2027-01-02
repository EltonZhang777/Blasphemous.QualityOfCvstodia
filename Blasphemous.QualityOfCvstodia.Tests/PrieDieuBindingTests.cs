using Blasphemous.QualityOfCvstodia;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class PrieDieuBindingTests
{
    private static readonly string[] KeyboardLayoutButtons =
    [
        "LEFT SHIFT",
        "RETURN",
        "SPACE",
        "BACKSPACE",
        "ESC",
        "TAB",
        "CAPS LOCK",
        "RIGHT SHIFT",
        "LEFT CONTROL",
        "RIGHT CONTROL",
        "LEFT ALT",
        "RIGHT ALT",
        "UP ARROW",
        "DOWN ARROW",
        "RIGHT ARROW",
        "LEFT ARROW",
        "LEFT MOUSE BUTTON",
        "RIGHT MOUSE BUTTON",
        "MOUSE BUTTON 3",
        "KEYPAD 0",
        "KEYPAD 5",
        "KEYPAD 9",
        "[",
        "]",
        "/",
        ";",
        ",",
        ".",
        "-",
        "="
    ];

    [Fact]
    public void MasterConfigDefaultsOffAndOlderConfigWithoutToggleLoadsAsOff()
    {
        Assert.False(new global::MasterConfig().EnableDedicatedPrieDieuBinding);

        global::MasterConfig older = JsonConvert.DeserializeObject<global::MasterConfig>("{}")!;
        Assert.False(older.EnableDedicatedPrieDieuBinding);

        global::MasterConfig enabled = JsonConvert.DeserializeObject<global::MasterConfig>(
            "{\"EnableDedicatedPrieDieuBinding\":true}")!;
        Assert.True(enabled.EnableDedicatedPrieDieuBinding);

        EffectivePrieDieuBinding binding = new(
            older.EnableDedicatedPrieDieuBinding,
            PrieDieuKeybindings.DefaultKeyName);
        Assert.False(binding.UsesDedicatedBinding);
        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.GeneralInteract,
            binding.DecideActivation(PrieDieuFacts(true, null)).Route);
    }

    [Fact]
    public void DisabledBindingPreservesVanillaPrieDieuInteractAndPrompt()
    {
        EffectivePrieDieuBinding binding = new(false, "W");

        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.GeneralInteract,
            binding.DecideActivation(PrieDieuFacts(true, null)).Route);
        Assert.False(binding.DecideActivation(PrieDieuFacts(false, "W")).Activates);
        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.GeneralInteract,
            binding.DecideActivation(PrieDieuFacts(true, "W")).Route);

        EffectivePrieDieuBinding.PromptDecision prompt = binding.DecidePrompt(PromptFacts(
            EffectivePrieDieuBinding.TargetKind.PrieDieu,
            KeyboardLayoutButtons));
        Assert.Equal(EffectivePrieDieuBinding.PromptKind.Native, prompt.Kind);
        Assert.False(prompt.OverridesNativePrompt);
        Assert.Null(prompt.GlyphButtonName);
        Assert.Equal(string.Empty, prompt.FallbackText);
    }

    [Fact]
    public void EnabledBindingRoutesOnlyDedicatedKeyToPrieDieu()
    {
        EffectivePrieDieuBinding binding = new(true, "W");

        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.None,
            binding.DecideActivation(PrieDieuFacts(true, null)).Route);
        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.DedicatedKey,
            binding.DecideActivation(PrieDieuFacts(false, "W")).Route);
        Assert.True(binding.DecideActivation(PrieDieuFacts(false, "W")).Activates);
        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.None,
            binding.DecideActivation(PrieDieuFacts(false, null)).Route);
        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.DedicatedKey,
            binding.DecideActivation(PrieDieuFacts(true, "W")).Route);
    }

    [Fact]
    public void DefaultWPromptUsesReadableTextFallbackWhenNoNativeGlyphMatches()
    {
        EffectivePrieDieuBinding binding = new(true, "W");

        EffectivePrieDieuBinding.PromptDecision prompt = binding.DecidePrompt(PromptFacts(
            EffectivePrieDieuBinding.TargetKind.PrieDieu,
            KeyboardLayoutButtons));

        Assert.Equal(EffectivePrieDieuBinding.PromptKind.DedicatedText, prompt.Kind);
        Assert.True(prompt.OverridesNativePrompt);
        Assert.Null(prompt.GlyphButtonName);
        Assert.Equal("W", prompt.FallbackText);
    }

    [Fact]
    public void NonShrineTargetsRemainOnGeneralInteractAndNativePrompts()
    {
        EffectivePrieDieuBinding binding = new(true, "W");

        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.GeneralInteract,
            binding.DecideActivation(OtherFacts(true, null)).Route);
        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.None,
            binding.DecideActivation(OtherFacts(false, "W")).Route);
        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.GeneralInteract,
            binding.DecideActivation(OtherFacts(true, "W")).Route);

        EffectivePrieDieuBinding.PromptDecision withLayout = binding.DecidePrompt(PromptFacts(
            EffectivePrieDieuBinding.TargetKind.Other,
            KeyboardLayoutButtons));
        Assert.Equal(EffectivePrieDieuBinding.PromptKind.Native, withLayout.Kind);
        Assert.False(withLayout.OverridesNativePrompt);

        EffectivePrieDieuBinding.PromptDecision withoutLayout = binding.DecidePrompt(PromptFacts(
            EffectivePrieDieuBinding.TargetKind.Other));
        Assert.Equal(EffectivePrieDieuBinding.PromptKind.Native, withoutLayout.Kind);
        Assert.False(withoutLayout.OverridesNativePrompt);
    }

    [Fact]
    public void RebindingToAlternateLetterUsesNewKeyAndRejectsStaleOldKey()
    {
        EffectivePrieDieuBinding rebound = new(true, "E");

        Assert.Equal("E", rebound.DedicatedKeyName);
        Assert.True(rebound.DecideActivation(PrieDieuFacts(false, "E")).Activates);
        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.None,
            rebound.DecideActivation(PrieDieuFacts(false, "W")).Route);

        EffectivePrieDieuBinding.PromptDecision prompt = rebound.DecidePrompt(PromptFacts(
            EffectivePrieDieuBinding.TargetKind.PrieDieu,
            KeyboardLayoutButtons));
        Assert.Equal(EffectivePrieDieuBinding.PromptKind.DedicatedText, prompt.Kind);
        Assert.Equal("E", prompt.FallbackText);
    }

    [Fact]
    public void NonLetterBindingsNormalizeNativeGlyphsAndReadableFallbacks()
    {
        EffectivePrieDieuBinding shift = new(true, "LeftShift");
        Assert.True(shift.DecideActivation(PrieDieuFacts(false, "LeftShift")).Activates);
        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.None,
            shift.DecideActivation(PrieDieuFacts(false, "W")).Route);

        EffectivePrieDieuBinding.PromptDecision shiftGlyph = shift.DecidePrompt(PromptFacts(
            EffectivePrieDieuBinding.TargetKind.PrieDieu,
            KeyboardLayoutButtons));
        Assert.Equal(EffectivePrieDieuBinding.PromptKind.DedicatedGlyph, shiftGlyph.Kind);
        Assert.Equal("LEFT SHIFT", shiftGlyph.GlyphButtonName);
        Assert.Equal("Left Shift", shiftGlyph.FallbackText);

        EffectivePrieDieuBinding.PromptDecision shiftFallback = shift.DecidePrompt(PromptFacts(
            EffectivePrieDieuBinding.TargetKind.PrieDieu));
        Assert.Equal(EffectivePrieDieuBinding.PromptKind.DedicatedText, shiftFallback.Kind);
        Assert.Null(shiftFallback.GlyphButtonName);
        Assert.Equal("Left Shift", shiftFallback.FallbackText);

        EffectivePrieDieuBinding mouse = new(true, "Mouse0");
        Assert.True(mouse.DecideActivation(PrieDieuFacts(false, "Mouse0")).Activates);
        EffectivePrieDieuBinding.PromptDecision mouseGlyph = mouse.DecidePrompt(PromptFacts(
            EffectivePrieDieuBinding.TargetKind.PrieDieu,
            KeyboardLayoutButtons));
        Assert.Equal(EffectivePrieDieuBinding.PromptKind.DedicatedGlyph, mouseGlyph.Kind);
        Assert.Equal("LEFT MOUSE BUTTON", mouseGlyph.GlyphButtonName);
        Assert.Equal("Left Mouse Button", mouseGlyph.FallbackText);

        EffectivePrieDieuBinding.PromptDecision mouseFallback = mouse.DecidePrompt(PromptFacts(
            EffectivePrieDieuBinding.TargetKind.PrieDieu));
        Assert.Equal(EffectivePrieDieuBinding.PromptKind.DedicatedText, mouseFallback.Kind);
        Assert.Equal("Left Mouse Button", mouseFallback.FallbackText);
    }

    [Theory]
    [InlineData("W", "W")]
    [InlineData("Alpha1", "1")]
    [InlineData("LeftShift", "Left Shift")]
    [InlineData("Mouse0", "Left Mouse Button")]
    [InlineData("Mouse2", "Middle Mouse Button")]
    [InlineData("Keypad5", "Keypad 5")]
    public void PromptFallbackLabelsAreReadable(string keyName, string expectedText)
    {
        EffectivePrieDieuBinding binding = new(true, keyName);

        EffectivePrieDieuBinding.PromptDecision prompt = binding.DecidePrompt(PromptFacts(
            EffectivePrieDieuBinding.TargetKind.PrieDieu));

        Assert.Equal(EffectivePrieDieuBinding.PromptKind.DedicatedText, prompt.Kind);
        Assert.Equal(expectedText, prompt.FallbackText);
    }

    [Fact]
    public void SharedKeyStillProducesOneActivationDecisionAndDoesNotSuppressOtherTargets()
    {
        EffectivePrieDieuBinding binding = new(true, "W");

        EffectivePrieDieuBinding.ActivationDecision shrine = binding.DecideActivation(PrieDieuFacts(true, "W"));
        Assert.True(shrine.Activates);
        Assert.Equal(EffectivePrieDieuBinding.InputRoute.DedicatedKey, shrine.Route);

        EffectivePrieDieuBinding.ActivationDecision other = binding.DecideActivation(OtherFacts(true, "W"));
        Assert.True(other.Activates);
        Assert.Equal(EffectivePrieDieuBinding.InputRoute.GeneralInteract, other.Route);
    }

    [Theory]
    [InlineData("rewired-not-ready")]
    [InlineData("player-unavailable")]
    [InlineData("jumping")]
    [InlineData("grabbing-ledge")]
    [InlineData("input-blocked")]
    [InlineData("overlapped-interactor")]
    public void VanillaInteractionGuardsBlockDedicatedActivation(string guard)
    {
        EffectivePrieDieuBinding binding = new(true, "W");
        EffectivePrieDieuBinding.ActivationFacts facts = PrieDieuFacts(false, "W");
        switch (guard)
        {
            case "rewired-not-ready":
                facts.RewiredReady = false;
                break;
            case "player-unavailable":
                facts.PlayerAvailable = false;
                break;
            case "jumping":
                facts.IsJumping = true;
                break;
            case "grabbing-ledge":
                facts.IsGrabbingCliffLede = true;
                break;
            case "input-blocked":
                facts.InputBlocked = true;
                break;
            case "overlapped-interactor":
                facts.OverlappedInteractor = true;
                break;
        }

        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.None,
            binding.DecideActivation(facts).Route);
    }

    [Fact]
    public void JumpingCanUseDedicatedKeyWhenInteractableAllowsJumping()
    {
        EffectivePrieDieuBinding binding = new(true, "W");
        EffectivePrieDieuBinding.ActivationFacts facts = PrieDieuFacts(false, "W");
        facts.IsJumping = true;
        facts.InteractableWhileJumping = true;

        Assert.Equal(
            EffectivePrieDieuBinding.InputRoute.DedicatedKey,
            binding.DecideActivation(facts).Route);
    }

    [Fact]
    public void CustomKeybindingDefaultsToW()
    {
        Dictionary<string, KeyCode> defaults = PrieDieuKeybindings.CreateDefaults();

        Assert.Single(defaults);
        Assert.True(defaults.ContainsKey(PrieDieuKeybindings.ActionName));
        Assert.Equal(KeyCode.W, defaults[PrieDieuKeybindings.ActionName]);
        Assert.Equal("W", PrieDieuKeybindings.DefaultKeyName);
    }

    [Fact]
    public void RegisteredKeybindingReaderUsesLatestValidEntryForOurActionOnly()
    {
        string[] lines =
        [
            "OtherModAction: Q",
            "PrieDieuInteract: E",
            "PrieDieuInteract: Mouse0",
            "Unrelated: X"
        ];

        bool found = PrieDieuKeybindings.TryParseKeyName(lines, PrieDieuKeybindings.ActionName, out string keyName);

        Assert.True(found);
        Assert.Equal("Mouse0", keyName);
    }

    [Fact]
    public void RegisteredKeybindingReaderIgnoresMalformedAndUnknownEntries()
    {
        string[] lines =
        [
            "UnknownModAction: E",
            "PrieDieuInteract: NotAKey",
            "not a keybinding line"
        ];

        bool found = PrieDieuKeybindings.TryParseKeyName(lines, PrieDieuKeybindings.ActionName, out string keyName);

        Assert.False(found);
        Assert.Equal("W", keyName);
    }

    [Fact]
    public void RegisteredKeybindingFileReaderUsesThisModsKeybindingsFile()
    {
        string root = Path.Combine(Path.GetTempPath(), "qol-priedieu-tests-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(root, "keybindings"));
            File.WriteAllLines(
                Path.Combine(root, "keybindings", "Quality of Cvstodia.txt"),
                ["PrieDieuInteract: E"]);

            Assert.True(PrieDieuKeybindings.TryReadRegisteredKeyName(root, "Quality of Cvstodia", out string keyName));
            Assert.Equal("E", keyName);

            Assert.False(PrieDieuKeybindings.TryReadRegisteredKeyName(root, "Missing Mod", out string missingKey));
            Assert.Equal("W", missingKey);
        }
        finally
        {
            if (Directory.Exists(root))
            {
                Directory.Delete(root, true);
            }
        }
    }

    private static EffectivePrieDieuBinding.ActivationFacts PrieDieuFacts(
        bool generalInteractPressed,
        string? pressedDedicatedKeyName)
    {
        return new EffectivePrieDieuBinding.ActivationFacts
        {
            Target = EffectivePrieDieuBinding.TargetKind.PrieDieu,
            RewiredReady = true,
            PlayerAvailable = true,
            GeneralInteractPressed = generalInteractPressed,
            PressedDedicatedKeyName = pressedDedicatedKeyName
        };
    }

    private static EffectivePrieDieuBinding.ActivationFacts OtherFacts(
        bool generalInteractPressed,
        string? pressedDedicatedKeyName)
    {
        return new EffectivePrieDieuBinding.ActivationFacts
        {
            Target = EffectivePrieDieuBinding.TargetKind.Other,
            RewiredReady = true,
            PlayerAvailable = true,
            GeneralInteractPressed = generalInteractPressed,
            PressedDedicatedKeyName = pressedDedicatedKeyName
        };
    }

    private static EffectivePrieDieuBinding.PromptFacts PromptFacts(
        EffectivePrieDieuBinding.TargetKind target,
        params string[] nativeGlyphButtonNames)
    {
        return new EffectivePrieDieuBinding.PromptFacts
        {
            Target = target,
            NativeGlyphButtonNames = nativeGlyphButtonNames
        };
    }
}
