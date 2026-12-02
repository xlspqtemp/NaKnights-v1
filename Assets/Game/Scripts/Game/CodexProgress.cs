using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Persists named pathogen discoveries for the Codex.</summary>
public static class CodexProgress
{
    private const string SaveKey = "NaKnights.Codex.UnlockedPathogens.v1";

    [Serializable]
    private sealed class SaveData
    {
        public List<string> unlockedPathogens = new List<string>();
    }

    private static HashSet<string> unlockedPathogens;

    /// <summary>Returns whether the named pathogen has been cleared in a previous or current run.</summary>
    public static bool IsPathogenUnlocked(string pathogenName)
    {
        EnsureLoaded();
        return !string.IsNullOrWhiteSpace(pathogenName) && unlockedPathogens.Contains(pathogenName.Trim());
    }

    /// <summary>Records a successfully cleared, non-generic named pathogen.</summary>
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

        SaveData saveData = new SaveData
        {
            unlockedPathogens = new List<string>(unlockedPathogens)
        };
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(saveData));
        PlayerPrefs.Save();
    }

    private static void EnsureLoaded()
    {
        if (unlockedPathogens != null)
            return;

        unlockedPathogens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string savedJson = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrWhiteSpace(savedJson))
            return;

        SaveData saveData = JsonUtility.FromJson<SaveData>(savedJson);
        if (saveData?.unlockedPathogens == null)
            return;

        foreach (string pathogenName in saveData.unlockedPathogens)
        {
            if (!string.IsNullOrWhiteSpace(pathogenName))
                unlockedPathogens.Add(pathogenName.Trim());
        }
    }
}
