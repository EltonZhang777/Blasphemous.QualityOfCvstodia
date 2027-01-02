using Blasphemous.ModdingAPI.Input;
using Framework.Managers;
using HarmonyLib;
using Rewired;
using System;
using System.Collections.Generic;
using System.Reflection;
using Tools.Level;
using Tools.Level.Interactables;
using Tools.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Blasphemous.QualityOfCvstodia;

internal static class PrieDieuBindingRuntime
{
    private const int GeneralInteractActionId = 8;
    private const string KeyboardLayoutPath = "Input/KeyboardIconLayout";

    private static InputHandler _inputHandler;
    private static EffectivePrieDieuBinding _binding;
    private static InputIconLayout _keyboardLayout;
    private static string[] _keyboardButtonNames = [];
    private static bool _keyboardLayoutLoaded;
    private static FieldInfo _interactableWhileJumpingField;
    private static FieldInfo _connectToInteractableField;

    internal static void Initialize(InputHandler inputHandler, EffectivePrieDieuBinding binding)
    {
        _inputHandler = inputHandler;
        _binding = binding;
        _keyboardLayout = null;
        _keyboardButtonNames = [];
        _keyboardLayoutLoaded = false;
    }

    internal static bool? DecidePrieDieuActivation(Interactable interactable)
    {
        if (_binding == null || _inputHandler == null || !_binding.UsesDedicatedBinding)
        {
            return null;
        }

        bool rewiredReady = ReInput.isReady;
        bool generalInteractPressed = false;
        if (rewiredReady)
        {
            Rewired.Player player = ReInput.players.GetPlayer(0);
            generalInteractPressed = player != null && player.GetButtonDown(GeneralInteractActionId);
        }

        bool dedicatedKeyPressed = _inputHandler.GetKeyDown(PrieDieuKeybindings.ActionName);
        LogicManager logic = Core.Logic;
        bool playerAvailable = logic != null && logic.Penitent != null;
        bool isJumping = playerAvailable && logic.Penitent.IsJumping;
        Framework.Managers.InputManager input = Core.Input;
        bool inputBlocked = input == null || input.InputBlocked;
        bool overlappedInteractor = interactable != null && interactable.OverlappedInteractor;

        EffectivePrieDieuBinding.ActivationFacts facts = new()
        {
            Target = EffectivePrieDieuBinding.TargetKind.PrieDieu,
            RewiredReady = rewiredReady,
            PlayerAvailable = playerAvailable,
            GeneralInteractPressed = generalInteractPressed,
            PressedDedicatedKeyName = dedicatedKeyPressed ? _binding.DedicatedKeyName : null,
            IsJumping = isJumping,
            InteractableWhileJumping = isJumping && ReadInteractableWhileJumping(interactable),
            IsGrabbingCliffLede = playerAvailable && logic.Penitent.IsGrabbingCliffLede,
            InputBlocked = inputBlocked,
            OverlappedInteractor = overlappedInteractor
        };

        return _binding.DecideActivation(facts).Activates;
    }

    internal static bool TryApplyDedicatedPrompt(InputIcon inputIcon)
    {
        if (_binding == null || inputIcon == null)
        {
            return false;
        }

        InputNotifier notifier = inputIcon.GetComponentInParent<InputNotifier>();
        if (notifier == null)
        {
            return false;
        }

        InputIconLayout layout = GetKeyboardLayout();
        EffectivePrieDieuBinding.PromptFacts facts = new()
        {
            Target = ResolvePromptTarget(notifier),
            NativeGlyphButtonNames = _keyboardButtonNames
        };
        EffectivePrieDieuBinding.PromptDecision decision = _binding.DecidePrompt(facts);
        if (!decision.OverridesNativePrompt)
        {
            return false;
        }

        if (!ReInput.isReady)
        {
            return false;
        }

        ApplyPromptIcon(inputIcon, layout, decision);
        return true;
    }

    private static bool ReadInteractableWhileJumping(Interactable interactable)
    {
        _interactableWhileJumpingField ??= AccessTools.Field(typeof(Interactable), "interactableWhileJumping");

        if (_interactableWhileJumpingField == null)
        {
            return false;
        }

        object value = _interactableWhileJumpingField.GetValue(interactable);
        return value is bool && (bool)value;
    }

    private static EffectivePrieDieuBinding.TargetKind ResolvePromptTarget(InputNotifier notifier)
    {
        Interactable connected = ReadConnectedInteractable(notifier);
        if (connected is PrieDieu)
        {
            return EffectivePrieDieuBinding.TargetKind.PrieDieu;
        }

        if (connected == null && notifier.GetComponentInParent<PrieDieu>() != null)
        {
            return EffectivePrieDieuBinding.TargetKind.PrieDieu;
        }

        return EffectivePrieDieuBinding.TargetKind.Other;
    }

    private static Interactable ReadConnectedInteractable(InputNotifier notifier)
    {
        _connectToInteractableField ??= AccessTools.Field(typeof(InputNotifier), "connectToInteractable");

        if (_connectToInteractableField == null)
        {
            return null;
        }

        return _connectToInteractableField.GetValue(notifier) as Interactable;
    }

    private static InputIconLayout GetKeyboardLayout()
    {
        if (_keyboardLayoutLoaded)
        {
            return _keyboardLayout;
        }

        _keyboardLayoutLoaded = true;
        _keyboardLayout = Resources.Load<InputIconLayout>(KeyboardLayoutPath);
        if (_keyboardLayout == null || _keyboardLayout.buttons == null)
        {
            return _keyboardLayout;
        }

        List<string> names = new(_keyboardLayout.buttons.Length);
        for (int i = 0; i < _keyboardLayout.buttons.Length; i++)
        {
            string buttonName = _keyboardLayout.buttons[i].button;
            if (!string.IsNullOrEmpty(buttonName))
            {
                names.Add(buttonName);
            }
        }

        _keyboardButtonNames = [.. names];
        return _keyboardLayout;
    }

    private static void ApplyPromptIcon(
        InputIcon inputIcon,
        InputIconLayout layout,
        EffectivePrieDieuBinding.PromptDecision decision)
    {
        Sprite iconSprite = layout?.defaultIcon;
        string text = decision.FallbackText;
        if (decision.Kind == EffectivePrieDieuBinding.PromptKind.DedicatedGlyph && layout != null && layout.buttons != null)
        {
            ButtonDescription matched = default;
            bool found = false;
            for (int i = 0; i < layout.buttons.Length; i++)
            {
                ButtonDescription candidate = layout.buttons[i];
                if (string.Equals(candidate.button, decision.GlyphButtonName, StringComparison.OrdinalIgnoreCase))
                {
                    matched = candidate;
                    found = true;
                }
            }

            if (found)
            {
                iconSprite = matched.icon;
                text = matched.text == "-" ? string.Empty : matched.text;
            }
        }

        if (inputIcon.GetComponent<RectTransform>() == null)
        {
            TextMesh gpText = Traverse.Create(inputIcon).Field("gpText").GetValue<TextMesh>();
            SpriteRenderer gpIcon = Traverse.Create(inputIcon).Field("gpIcon").GetValue<SpriteRenderer>();
            gpText?.text = text;

            gpIcon?.sprite = iconSprite;

            return;
        }

        Image uiIcon = Traverse.Create(inputIcon).Field("uiIcon").GetValue<Image>();
        Text uiText = Traverse.Create(inputIcon).Field("uiText").GetValue<Text>();
        if (uiIcon != null)
        {
            uiIcon.sprite = iconSprite;
            uiIcon.SetNativeSize();
        }

        if (uiText != null)
        {
            uiText.text = text;
            RectTransform textTransform = uiText.transform.GetComponent<RectTransform>();
            textTransform?.anchoredPosition = new Vector3(0f, 2f, uiText.transform.localPosition.z);
        }
    }
}
