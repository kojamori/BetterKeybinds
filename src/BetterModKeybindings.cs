using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using ModLoader;
using SFS.Input;
using UnityEngine;

namespace BetterKeybinds;

public abstract class BetterModKeybindings : ModKeybindings
{
    private static readonly Dictionary<CustomKey, string> UIKeybindings = [];

    public new void CreateUI_Keybinding(
        CustomKey key,
        CustomKey defaultKey,
        string displayName)
    {
        base.CreateUI_Keybinding(key, defaultKey, displayName);
        UIKeybindings[key] = displayName;
    }

    public static string GetDisplayName(CustomKey key)
    {
        return UIKeybindings.TryGetValue(key, out var name)
            ? name
            : "Keybinding";
    }
}