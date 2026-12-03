using System;
using UnityEngine;

/// <summary>Stores the player's gameplay-hint visibility preference and notifies active HUDs when it changes.</summary>
public static class GameplayHints
{
    private const string HintsEnabledPreferenceKey = "GameplayHints.Enabled";
    private const int HintsEnabledByDefault = 1;

    /// <summary>Raised whenever the player changes gameplay-hint visibility.</summary>
    public static event Action<bool> VisibilityChanged;

    /// <summary>Returns whether instructional gameplay hints are enabled, defaulting to enabled.</summary>
    public static bool AreEnabled => PlayerPrefs.GetInt(HintsEnabledPreferenceKey, HintsEnabledByDefault) != 0;

    /// <summary>Toggles instructional hints, saves the preference, and notifies active HUD systems.</summary>
    public static bool Toggle()
    {
        bool areEnabled = !AreEnabled;
        PlayerPrefs.SetInt(HintsEnabledPreferenceKey, areEnabled ? 1 : 0);
        PlayerPrefs.Save();
        VisibilityChanged?.Invoke(areEnabled);
        return areEnabled;
    }
}
