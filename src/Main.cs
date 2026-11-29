using System;
using HarmonyLib;
using ModLoader;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using ModLoader.Helpers;
using SFS.UI;
using UnityEngine;

namespace BetterKeybinds; [UsedImplicitly]
public class Main : Mod
{
    public static Main Instance { get; private set; }
    public Main()
    {
        Instance = this;
    }

    public override string ModNameID => "BetterKeybinds";
    public override string DisplayName => "Better Keybinds";
    public override string Author => "kojamori";
    public override string MinimumGameVersionNecessary => "1.6.00.16";
    public override string ModVersion => "4.0.0";
    public override string Description => "A mod that adds the left and right Alt and left and right Shift keys to keybinds.";
    public override string IconLink => "https://raw.githubusercontent.com/kojamori/BetterKeybinds/refs/heads/main/assets/logo.png";
    public override Action LoadKeybindings => Keybindings.LoadKeybindings;

    public override Dictionary<string, string> Dependencies => new();

    public override void Early_Load()
    {
        new Harmony(ModNameID).PatchAll();
    }

    public override void Load()
    {
        
    }
}
