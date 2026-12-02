using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Persists named pathogen discoveries and unread Codex notifications.</summary>
public static class CodexProgress
{
    private const string SaveKey = "NaKnights.Codex.UnlockedPathogens.v1";

    /// <summary>Raised whenever the count of unread pathogen discoveries changes.</summary>
    public static event Action<int> UnreadPathogenCountChanged;

    [Serializable]
    private sealed class SaveData
    {
        public List<string> unlockedPathogens = new List<string>();
        public List<string> unreadPathogens = new List<string>();
    }

    private static HashSet<string> unlockedPathogens;
    private static HashSet<string> unreadPathogens;

    /// <summary>Returns whether the named pathogen has been cleared in a previous or current run.</summary>
    public static bool IsPathogenUnlocked(string pathogenName)
    {
        EnsureLoaded();
        return !string.IsNullOrWhiteSpace(pathogenName) && unlockedPathogens.Contains(pathogenName.Trim());
    }

    /// <summary>Returns how many distinct named pathogen discoveries have not been viewed in the Codex.</summary>
    public static int UnreadPathogenCount
    {
        get
        {
            EnsureLoaded();
            return unreadPathogens.Count;
        }
    }

    /// <summary>Returns how many distinct named pathogens have been discovered.</summary>
    public static int UnlockedPathogenCount
    {
        get
        {
            EnsureLoaded();
            return unlockedPathogens.Count;
        }
    }

    /// <summary>Records a successfully cleared, non-generic named pathogen and marks it unread.</summary>
    public static void RecordPathogenClear(InfectionData infection)
    {
        if (infection == null || infection.isGeneric)
            return;

        string pathogenName = !string.IsNullOrWhiteSpace(infection.pathogenDatabaseName)
            ? infection.pathogenDatabaseName.Trim()
            : infection.displayName?.Trim();
        if (string.IsNullOrWhiteSpace(pathogenName))
            return;

        EnsureLoaded();
        if (!unlockedPathogens.Add(pathogenName))
            return;

        unreadPathogens.Add(pathogenName);
        SaveProgress();
        UnreadPathogenCountChanged?.Invoke(unreadPathogens.Count);
    }

    /// <summary>Clears all unread pathogen notices after the player opens the Codex.</summary>
    public static void MarkPathogenDiscoveriesRead()
    {
        EnsureLoaded();
        if (unreadPathogens.Count == 0)
            return;

        unreadPathogens.Clear();
        SaveProgress();
        UnreadPathogenCountChanged?.Invoke(0);
    }

    private static void EnsureLoaded()
    {
        if (unlockedPathogens != null)
            return;

        unlockedPathogens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        unreadPathogens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string savedJson = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrWhiteSpace(savedJson))
            return;

        SaveData saveData = JsonUtility.FromJson<SaveData>(savedJson);
        if (saveData == null)
            return;

        AddNames(unlockedPathogens, saveData.unlockedPathogens);
        AddNames(unreadPathogens, saveData.unreadPathogens);
    }

    private static void AddNames(HashSet<string> target, List<string> names)
    {
        if (names == null)
            return;

        foreach (string pathogenName in names)
        {
            if (!string.IsNullOrWhiteSpace(pathogenName))
                target.Add(pathogenName.Trim());
        }
    }

    private static void SaveProgress()
    {
        SaveData saveData = new SaveData
        {
            unlockedPathogens = new List<string>(unlockedPathogens),
            unreadPathogens = new List<string>(unreadPathogens)
        };
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(saveData));
        PlayerPrefs.Save();
    }
}
