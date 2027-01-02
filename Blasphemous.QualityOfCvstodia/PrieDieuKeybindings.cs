using Blasphemous.ModdingAPI.Input;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Blasphemous.QualityOfCvstodia;

internal static class PrieDieuKeybindings
{
    internal const string ActionName = "PrieDieuInteract";

    internal const string DefaultKeyName = "W";

    internal static Dictionary<string, KeyCode> CreateDefaults()
    {
        return new Dictionary<string, KeyCode>
        {
            { ActionName, KeyCode.W }
        };
    }

    internal static bool TryReadRegisteredKeyName(string moddingFolder, string modName, out string keyName)
    {
        keyName = DefaultKeyName;
        if (string.IsNullOrEmpty(moddingFolder) || string.IsNullOrEmpty(modName))
        {
            return false;
        }

        string path = Path.Combine(Path.Combine(moddingFolder, "keybindings"), modName + ".txt");
        if (!File.Exists(path))
        {
            return false;
        }

        string[] lines;
        try
        {
            lines = File.ReadAllLines(path);
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }

        return TryParseKeyName(lines, ActionName, out keyName);
    }

    internal static bool TryParseKeyName(string[] lines, string actionName, out string keyName)
    {
        keyName = DefaultKeyName;
        bool found = false;
        if (lines == null)
        {
            return false;
        }

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            int colon = line.IndexOf(':');
            if (colon < 0)
            {
                continue;
            }

            string action = line.Substring(0, colon).Trim();
            if (!string.Equals(action, actionName, StringComparison.Ordinal))
            {
                continue;
            }

            string value = line.Substring(colon + 1).Trim();
            if (!IsValidKeyCodeName(value))
            {
                continue;
            }

            keyName = value;
            found = true;
        }

        if (!found)
        {
            keyName = DefaultKeyName;
        }

        return found;
    }

    private static bool IsValidKeyCodeName(string keyName)
    {
        if (string.IsNullOrEmpty(keyName))
        {
            return false;
        }

        try
        {
            Enum.Parse(typeof(KeyCode), keyName);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
