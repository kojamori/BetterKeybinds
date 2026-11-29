
using System;
using HarmonyLib;
using SFS.Input;
using UnityEngine;

namespace BetterKeybinds;

[HarmonyPatch(typeof(KeyBinder), nameof(KeyBinder.Initialize))]
public static class KeyBinder_Initialize_Patch
{
    public static bool Prefix(
        KeyBinder __instance,
        GameObject holder,
        KeybindingsPC.Key key,
        KeybindingsPC.Key defaultKey,
        Action apply,
        ref GameObject ___holder,
        ref KeybindingsPC.Key ___key,
        ref KeybindingsPC.Key ___defaultKey,
        ref Action ___apply)
    {
        if (key is not CustomKey customKey)
            return true;

        // Preserve vanilla initialization.
        ___holder = holder;
        ___key = key;
        ___defaultKey = defaultKey;
        ___apply = apply;

        __instance.text.text = Utils.GetDisplayKeybind(customKey);

        __instance.button.onClick += () =>
        {
            KeybindScreen.Open(
                BetterModKeybindings.GetDisplayName(customKey),
                customKey,
                result =>
                {
                    customKey.SetKeys(result.keys);
                    apply();
                    __instance.text.text = Utils.GetDisplayKeybind(customKey);
                }
            );
        };

        __instance.button.onRightClick += () =>
        {
            customKey.SetKeys();
            apply();
            __instance.text.text = Utils.GetDisplayKeybind(customKey);
        };
        

        return false;
    }
}

[HarmonyPatch(typeof(KeyBinder), nameof(KeyBinder.ResetToDefault))]
public static class KeyBinder_ResetToDefault_Patch
{
    public static bool Prefix(
        KeybindingsPC.Key ___key,
        KeybindingsPC.Key ___defaultKey,
        Action ___apply,
        TMPro.TMP_Text ___text)
    {
        if (___key is not CustomKey key)
            return true;

        if (___defaultKey is CustomKey defaultKey)
        {
            key.SetKeys(defaultKey.keys);
        }
        else
        {
            key.SetKeys(___defaultKey.ctrl
                ? [KeyCode.LeftControl, ___defaultKey.key]
                : [___defaultKey.key]);
        }

        ___apply();
        ___text.text = Utils.GetDisplayKeybind(key);

        return false;
    }
}
