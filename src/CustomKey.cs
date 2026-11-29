
using System;
using System.Collections.Generic;
using System.Linq;
using SFS.Input;
using UnityEngine;
using static UnityEngine.KeyCode;

namespace BetterKeybinds;

[Serializable]
public class CustomKey : KeybindingsPC.Key, I_Key
{
    // Order is preserved for display, but ignored for input matching.
    public KeyCode[] keys = [];

    #region Constructors

    public CustomKey(params KeyCode[] keys)
    {
        SetKeys(keys);
    }
    
    // using static UnityEngine.KeyCode
    // e.g. CustomKey key = new(LeftShift, LeftAlt, W, X, Y, Z)

    public void SetKeys(params KeyCode[] values)
    {
        var unique = new HashSet<KeyCode>();

        keys = (values ?? [])
            .Where(keyCode => keyCode != None)
            .Distinct()
            .ToArray();
        
        _initialized = false;
        _lastFrame = -1;
    }

    public static CustomKey Clone(CustomKey original)
    {
        return new CustomKey(original.keys);
    }

    public static implicit operator CustomKey(KeyCode key)
    {
        return new CustomKey(key);
    }

    #endregion
    
    #region Basic Constructors
    
    public static CustomKey LCtrl(KeyCode key)
    {
        return new CustomKey(KeyCode.LeftControl, key);
    }
    
    public static CustomKey RCtrl(KeyCode key)
    {
        return new CustomKey(KeyCode.RightControl, key);
    }
    
    public static CustomKey LShift(KeyCode key)
    {
        return new CustomKey(KeyCode.LeftShift, key);
    }
    
    public static CustomKey RShift(KeyCode key)
    {
        return new CustomKey(KeyCode.RightShift, key);
    }
    
    public static CustomKey LAlt(KeyCode key)
    {
        return new CustomKey(KeyCode.LeftAlt, key);
    }
    
    public static CustomKey RAlt(KeyCode key)
    {
        return new CustomKey(KeyCode.RightAlt, key);
    }
    
    #endregion

    #region Locking

    // Blocks combinations containing these physical keys.
    private static readonly HashSet<KeyCode> LockedCodes = [];

    // Blocks specific CustomKey instances.
    private static readonly HashSet<CustomKey> LockedKeys = [];

    // Instance-specific exemptions for individual locked key codes.
    private static readonly Dictionary<KeyCode, HashSet<CustomKey>>
        ExcludedKeys = new();

    private bool IsLocked()
    {
        if (LockedKeys.Contains(this))
            return true;

        if (keys == null)
            return false;

        foreach (var keyCode in keys)
        {
            if (!LockedCodes.Contains(keyCode))
                continue;

            if (!ExcludedKeys.TryGetValue(keyCode, out var excluded)
                || !excluded.Contains(this))
                return true;
        }

        return false;
    }

    public static void LockKey(CustomKey target)
    {
        LockedKeys.Add(target);
    }

    public static void UnlockKey(CustomKey target)
    {
        LockedKeys.Remove(target);
    }

    public static void LockKeyCode(KeyCode keyCode)
    {
        LockedCodes.Add(keyCode);
    }

    public static void LockKeyCode(
        KeyCode keyCode,
        params CustomKey[] excludedKeys)
    {
        LockedCodes.Add(keyCode);

        if (!ExcludedKeys.TryGetValue(keyCode, out var excluded))
        {
            excluded = new HashSet<CustomKey>();
            ExcludedKeys.Add(keyCode, excluded);
        }

        foreach (var key in excludedKeys)
            excluded.Add(key);
    }

    public static void UnlockKeyCode(KeyCode keyCode)
    {
        LockedCodes.Remove(keyCode);
        ExcludedKeys.Remove(keyCode);
    }

    // Revoke an instance's exemption without unlocking the key code.
    public static void UnlockKeyCode(
        KeyCode keyCode,
        CustomKey owner)
    {
        if (ExcludedKeys.TryGetValue(keyCode, out var excluded))
            excluded.Remove(owner);
    }

    #endregion

    #region Logical State

    [NonSerialized] private bool _initialized;
    [NonSerialized] private bool _previousActive;
    [NonSerialized] private bool _currentActive;
    [NonSerialized] private int _lastFrame = -1;

    private bool IsActive()
    {
        if (IsLocked() || keys == null || keys.Length == 0)
            return false;

        bool isActive = true;

        // ReSharper disable once LoopCanBeConvertedToQuery
        foreach (var keyCode in keys)
        {
            if (Input.GetKey(keyCode)) continue;
            isActive = false;
            break;
        }

        return isActive;
    }

    private void UpdateState()
    {
        int frame = Time.frameCount;
        
        // ensure we only update state once per frame
        if (_initialized && _lastFrame == frame)
            return;

        bool active = IsActive();

        if (!_initialized)
        {
            _previousActive = active;
            _currentActive = active;
            _initialized = true;
        }
        else
        {
            _previousActive = _currentActive;
            _currentActive = active;
        }

        _lastFrame = frame;
    }

    #endregion

    #region I_Key Implementation

    // Combination became active this frame.
    bool I_Key.IsKeyDown()
    {
        UpdateState();
        return !_previousActive && _currentActive;
    }

    // Every required key is held and the combination is unlocked.
    bool I_Key.IsKeyStay()
    {
        UpdateState();
        return _currentActive;
    }

    // Combination became inactive this frame.
    bool I_Key.IsKeyUp()
    {
        UpdateState();
        return _previousActive && !_currentActive;
    }

    #endregion
}
