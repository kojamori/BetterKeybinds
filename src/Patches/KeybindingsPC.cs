using System;
using HarmonyLib;
using SFS;
using SFS.Input;
using SFS.IO;
using SFS.Parsers.Json;
using SFS.Translations;
using UnityEngine;

namespace BetterKeybinds;


[HarmonyPatch(typeof(KeybindingsPC), "RegenerateMenu")]
public static class KeybindingsPC_RegenerateMenu
{
    public static void RegenerateMenu(KeybindingsPC __instance)
    {
	    
			foreach (GameObject obj in __instance.spawnedObjects)
			{
				UnityEngine.Object.Destroy(obj);
			}
			__instance.spawnedObjects.Clear();
			KeybindingsPC.Data data = new KeybindingsPC.Data();
			SFS_Translation sfs_Translation = Loc.main;
			
			Action apply = AccessTools.MethodDelegate<Action>(
				AccessTools.Method(typeof(SettingsBase<KeybindingsPC.Data>), "Save"),
				__instance
			);
			
			void Create(KeybindingsPC.Key key, KeybindingsPC.Key defaultKey, string name)
			{
				__instance.Create([key], [defaultKey], name, apply);
			}
			
			void CreateSpace(int num = 1)
			{
				for (int i = 0; i < num; i++)
					__instance.CreateSpace();
			}
			
			Create(KeybindingsPC.keys.SaveLoad[0], data.SaveLoad[0], "Save");
			Create(KeybindingsPC.keys.SaveLoad[1], data.SaveLoad[1], "Load");
			CreateSpace(3);
			Create(KeybindingsPC.keys.Select_All, data.Select_All, sfs_Translation.Key_Select_All);
			Create(KeybindingsPC.keys.CopyPaste, data.CopyPaste, sfs_Translation.Key_CopyPaste);
			Create(KeybindingsPC.keys.Duplicate, data.Duplicate, sfs_Translation.Key_Duplicate);
			Create(KeybindingsPC.keys.Delete, data.Delete, sfs_Translation.Key_Delete);
			CreateSpace();
			Create(KeybindingsPC.keys.Rotate_Part, data.Rotate_Part, sfs_Translation.Key_Rotate_Part);
			Create(KeybindingsPC.keys.Flip_Part, data.Flip_Part, sfs_Translation.Key_Flip_Part);
			CreateSpace();
			Create(KeybindingsPC.keys.Undo, data.Undo, sfs_Translation.Key_Undo);
			Create(KeybindingsPC.keys.Redo, data.Redo, sfs_Translation.Key_Redo);
			CreateSpace(3);
			Create(KeybindingsPC.keys.Toggle_Ignition, data.Toggle_Ignition, sfs_Translation.Key_Toggle_Ignition);
			Create(KeybindingsPC.keys.Throttle, data.Throttle, sfs_Translation.Key_Throttle);
			Create(KeybindingsPC.keys.MinMax_Throttle, data.MinMax_Throttle, sfs_Translation.Key_MinMax_Throttle);
			CreateSpace();
			Create(KeybindingsPC.keys.Turn_Rocket, data.Turn_Rocket, sfs_Translation.Key_Turn_Rocket);
			CreateSpace();
			Create(KeybindingsPC.keys.Toggle_RCS, data.Toggle_RCS, sfs_Translation.Key_Toggle_RCS);
			Create(KeybindingsPC.keys.Move_Rocket_Using_RCS, data.Move_Rocket_Using_RCS, sfs_Translation.Key_Move_Using_RCS);
			CreateSpace();
			Create(KeybindingsPC.keys.Activate_Stage, data.Activate_Stage, sfs_Translation.Key_Activate_Stage);
			CreateSpace();
			Create(KeybindingsPC.keys.Toggle_Map, data.Toggle_Map, sfs_Translation.Key_Toggle_Map);
			CreateSpace();
			Create(KeybindingsPC.keys.Timewarp, data.Timewarp, sfs_Translation.Key_Timewarp);
			CreateSpace();
			Create(KeybindingsPC.keys.Switch_Rocket, data.Switch_Rocket, sfs_Translation.Key_Switch_Rocket);
			CreateSpace(3);
			Create(KeybindingsPC.keys.Toggle_Console, data.Toggle_Console, sfs_Translation.Key_Toggle_Console);
		}
}

[HarmonyPatch(typeof(KeybindingsPC), "OnLoad")]
public static class KeybindingsPC_OnLoad_Patch
{
    public static void Postfix()
    {
        LoadCustomKeys();
    }

    private static void LoadCustomKeys()
    {
        var path = FileLocations.GetSettingsPath("Keybindings");

        CustomKeyData data = null;

        if (!path.Exists())
        {
            data = new CustomKeyData();
        }
        
        try
        {
            data = JsonWrapper.FromJson<CustomKeyData>(path.ReadText());
        }
        catch (System.Exception ex)
        {
            Debug.LogException(ex);
        }

        // use default values if error
        data ??= new CustomKeyData();

        KeybindingsPC.keys.Close_Menu = data.Close_Menu;
        KeybindingsPC.keys.SaveLoad = data.SaveLoad;
        KeybindingsPC.keys.Select_All = data.Select_All;
        KeybindingsPC.keys.CopyPaste = data.CopyPaste;
        KeybindingsPC.keys.Duplicate = data.Duplicate;
        KeybindingsPC.keys.Delete = data.Delete;

        KeybindingsPC.keys.Rotate_Part = data.Rotate_Part;
        KeybindingsPC.keys.Flip_Part = data.Flip_Part;

        KeybindingsPC.keys.Undo = data.Undo;
        KeybindingsPC.keys.Redo = data.Redo;

        KeybindingsPC.keys.Toggle_Ignition = data.Toggle_Ignition;
        KeybindingsPC.keys.Throttle = data.Throttle;
        KeybindingsPC.keys.MinMax_Throttle = data.MinMax_Throttle;

        KeybindingsPC.keys.Toggle_RCS = data.Toggle_RCS;
        KeybindingsPC.keys.Turn_Rocket = data.Turn_Rocket;
        KeybindingsPC.keys.Move_Rocket_Using_RCS = data.Move_Rocket_Using_RCS;

        KeybindingsPC.keys.Activate_Stage = data.Activate_Stage;
        KeybindingsPC.keys.Toggle_Map = data.Toggle_Map;
        KeybindingsPC.keys.Timewarp = data.Timewarp;
        KeybindingsPC.keys.Switch_Rocket = data.Switch_Rocket;
        KeybindingsPC.keys.Toggle_Console = data.Toggle_Console;
    }

    private sealed class CustomKeyData
    {
        public CustomKey Close_Menu = KeyCode.Escape;

        public CustomKey[] SaveLoad =
        {
            KeyCode.F5,
            KeyCode.F9
        };

        public CustomKey Select_All = CustomKey.LCtrl(KeyCode.A);

        public CustomKey[] CopyPaste =
        {
            CustomKey.LCtrl(KeyCode.C),
            CustomKey.LCtrl(KeyCode.V)
        };

        public CustomKey Duplicate = CustomKey.LCtrl(KeyCode.D);
        public CustomKey Delete = KeyCode.Delete;

        public CustomKey[] Rotate_Part =
        {
            KeyCode.Q,
            KeyCode.E
        };

        public CustomKey[] Flip_Part =
        {
            KeyCode.W,
            KeyCode.A,
            KeyCode.S,
            KeyCode.D
        };

        public CustomKey Undo = CustomKey.LCtrl(KeyCode.Z);
        public CustomKey Redo = CustomKey.LCtrl(KeyCode.Y);

        public CustomKey Toggle_Ignition = KeyCode.Space;

        public CustomKey[] Throttle =
        {
            KeyCode.LeftControl,
            KeyCode.LeftShift
        };

        public CustomKey[] MinMax_Throttle =
        {
            KeyCode.X,
            KeyCode.Z
        };

        public CustomKey Toggle_RCS = KeyCode.R;

        public CustomKey[] Turn_Rocket =
        {
            KeyCode.Q,
            KeyCode.E
        };

        public CustomKey[] Move_Rocket_Using_RCS =
        {
            KeyCode.W,
            KeyCode.A,
            KeyCode.S,
            KeyCode.D
        };

        public CustomKey Activate_Stage = KeyCode.Return;
        public CustomKey Toggle_Map = KeyCode.M;

        public CustomKey[] Timewarp =
        {
            KeyCode.Comma,
            KeyCode.Period
        };

        public CustomKey[] Switch_Rocket =
        {
            KeyCode.LeftBracket,
            KeyCode.RightBracket
        };

        public CustomKey Toggle_Console = KeyCode.F1;
    }
}