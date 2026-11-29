using BetterKeybinds;
using ModLoader;
using SFS.Input;
using UnityEngine;
using static UnityEngine.KeyCode;

namespace BetterKeybinds;

public class Keybindings : BetterModKeybindings
{
    private static Keybindings instance;

    public CustomKey showMenu = Plus;

    public override void CreateUI()
    {
        CreateUI_Text("BetterKeybinds");
        CreateUI_Keybinding(
            showMenu,
            new CustomKey(Plus),
            "Show the WIP keybind menu"
        );
    }

    public static void LoadKeybindings()
    {
        Debug.Log("Hello, we did it!");
        instance = SetupKeybindings<Keybindings>(Main.Instance);
        
        Debug.Log("Hello, we did it! agAIN!");
        AddOnKeyDown(instance.showMenu, () =>
        {
            Debug.Log("Clicked!");
            KeybindScreen.Open("Test", new CustomKey(LeftAlt), key =>
            {
                Debug.Log("Done! We got it back!");
            });
            Debug.Log("All done!");
        });
        Debug.Log("Hello, we did it! agAIN@@@@@@@@@@!");
    }
}