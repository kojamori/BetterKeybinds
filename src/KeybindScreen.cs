using System;
using System.Collections.Generic;
using HarmonyLib;
using JetBrains.Annotations;
using SFS.Input;
using SFS.UI;
using SFS.UI.ModGUI;
using UnityEngine;
using UnityEngine.UI;
using Type = SFS.UI.ModGUI.Type;

namespace BetterKeybinds;

public class KeybindScreen : MonoBehaviour
{
    #region Singleton

    private static KeybindScreen Instance
    {
        get
        {
            if (field != null)
                return field;

            var holder = Builder.CreateHolder(
                Builder.SceneToAttach.BaseScene,
                "[BetterKeybinds] KeybindScreen"
            );

            field = holder.AddComponent<KeybindScreen>();
            field.CreateUI();

            return field;
        }
    }

    [UsedImplicitly]
    public static void Open(
        string actionName,
        CustomKey currentKey,
        Action<CustomKey> onApply)
    {
        Instance.OpenInternal(actionName, currentKey, onApply);
    }

    public static bool IsOpen { get; private set;  }

    #endregion

    #region Fields

    private readonly List<KeyCode> _selectedKeys = new();

    private readonly KeyCode[] _allKeyCodes =
        (KeyCode[])Enum.GetValues(typeof(KeyCode));

    private GameObject _panel;
    private RectTransform _panelRect;
    private Label _titleLabel;
    private Label _previewLabel;

    private Action<CustomKey> _onApply;
    private int _openedFrame;

    #endregion

    #region UI

    private void Update()
    {
        if (IsOpen)
            ProcessInput();
    }

    private void OpenInternal(
        string actionName,
        CustomKey currentKey,
        Action<CustomKey> onApply)
    {
        _selectedKeys.Clear();

        if (currentKey?.keys != null)
        {
            foreach (var key in currentKey.keys)
            {
                if (key != KeyCode.None && !_selectedKeys.Contains(key))
                    _selectedKeys.Add(key);
            }
        }

        _onApply = onApply;
        _titleLabel.Text = $"Rebind: {actionName}";

        UpdatePreview();

        Show();
    }

    private void CreateUI()
    {
        var panel = Builder.CreateBox(transform, 600, 300);

        _panel = panel.gameObject;
        _panelRect = _panel.GetComponent<RectTransform>();
        panel.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        

        var vertical = panel.CreateLayoutGroup(
            Type.Vertical,
            TextAnchor.UpperCenter,
            spacing: 10,
            padding: new RectOffset(20, 20, 20, 20)
        );

        _titleLabel = Builder.CreateLabel(
            vertical.transform, 560, 45, text: "Rebind"
        );

        Builder.CreateSpace(vertical.transform, 560, 10);

        _previewLabel = Builder.CreateLabel(
            vertical.transform, 560, 200, text: "[None]"
        );
        _previewLabel.AutoFontResize = false;
        _previewLabel.FontSize = 30;

        Builder.CreateSpace(vertical.transform, 560, 10);

        var row = Builder.CreateBox(vertical.transform, 560, 60);

        var horizontal = row.CreateLayoutGroup(
            Type.Horizontal,
            TextAnchor.MiddleCenter,
            spacing: 10,
            padding: new RectOffset(0, 0, 0, 0)
        );

        Builder.CreateButton(
            horizontal.transform, 170, 50,
            text: "Apply", onClick: OnApplyClick
        );

        Builder.CreateButton(
            horizontal.transform, 170, 50,
            text: "Clear", onClick: OnClearClick
        );

        Builder.CreateButton(
            horizontal.transform, 170, 50,
            text: "Cancel", onClick: OnCancelClick
        );

        _panel.SetActive(false);
    }

    private void UpdatePreview()
    {
        _previewLabel.Text = _selectedKeys.Count == 0
            ? "[None]"
            : string.Join(" + ", _selectedKeys);
    }

    private void OnApplyClick()
    {
        var callback = _onApply;
        var result = new CustomKey(_selectedKeys.ToArray());
        
        callback?.Invoke(result);
        Hide();
    }
    private void OnClearClick()
    {
        _selectedKeys.Clear();
        UpdatePreview();
    }

    private void OnCancelClick()
    {
        Hide();
    }

    #endregion

    #region Screen_Base Implementation

    public void Show()
    {
        _openedFrame = Time.frameCount;
        _panel.SetActive(true);
        IsOpen = true;
    }

    public void Hide()
    {
        _panel.SetActive(false);
        _onApply = null;
        IsOpen = false;
    }

    public void ProcessInput()
    {
        if (Time.frameCount == _openedFrame)
            return;

        var canvas = _panelRect.GetComponentInParent<Canvas>();

        var camera = canvas != null &&
                     canvas.renderMode != RenderMode.ScreenSpaceOverlay
            ? canvas.worldCamera
            : null;

        
        
        bool pointerOverDialog =
            RectTransformUtility.RectangleContainsScreenPoint(
                _panelRect, Input.mousePosition, camera
            );

        bool changed = false;

        foreach (var key in _allKeyCodes)
        {
            if (key == KeyCode.None || !Input.GetKeyDown(key))
                continue;

            if (pointerOverDialog &&
                key >= KeyCode.Mouse0 &&
                key <= KeyCode.Mouse6)
                continue;

            if (_selectedKeys.Contains(key))
                continue;

            _selectedKeys.Add(key);
            changed = true;
        }

        if (changed)
            UpdatePreview();
    }

    #endregion
}


[HarmonyPatch(typeof(ScreenManager), "Update")]
public static class ScreenManager_Update_Patch
{
    public static bool Prefix()
    {
        return !KeybindScreen.IsOpen;
    }
}