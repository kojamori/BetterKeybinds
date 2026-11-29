using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SFS.Input;
using UnityEngine;

namespace BetterKeybinds;

public static class Utils
{
    public static string GetDisplayKeybind(CustomKey key)
    {
        if (key.keys.Length == 0)
            return "None";

        var names = new List<string>();

        // ReSharper disable once LoopCanBeConvertedToQuery
        foreach (var keyCode in key.keys)
        {
            names.Add(GetKeyName(keyCode));
        }

        return string.Join(" + ", names);
    }

    private static string GetKeyName(KeyCode key)
    {
        return key switch
        {
            KeyCode.Return => "Return",
            KeyCode.Comma => "Comma",
            KeyCode.Period => "Period",

            KeyCode.LeftBracket => "[",
            KeyCode.RightBracket => "]",

            KeyCode.KeypadEnter => "Keypad Enter",

            KeyCode.UpArrow => "Up",
            KeyCode.DownArrow => "Down",
            KeyCode.RightArrow => "Right",
            KeyCode.LeftArrow => "Left",

            KeyCode.RightShift => "Right Shift",
            KeyCode.LeftShift => "Left Shift",
            KeyCode.RightControl => "Right Ctrl",
            KeyCode.LeftControl => "Left Ctrl",

            _ => key.ToString()
        };
    }
}