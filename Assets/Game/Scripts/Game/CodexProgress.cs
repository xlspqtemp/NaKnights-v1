using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Persists Codex discoveries, pending concept cards, and unread notifications.</summary>
public static class CodexProgress
{
    private const string SaveKey = "NaKnights.Codex.UnlockedPathogens.v1";
    private static readonly HashSet<string> SuccessfullyDeployedInnateTargets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> ClearedInnateTargetsAwaitingUnitRemoval = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> VanishedInnateTargetsAwaitingPathogenClear = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Raised whenever the count of unread pathogen discoveries changes.</summary>
    public static event Action<int> UnreadPathogenCountChanged;

    /// <summary>Raised when the Innate Immune System card becomes available for collection.</summary>
    public static event Action<Vector3> InnateConceptCardPending;

    /// <summary>Raised when the Apoptosis card becomes available for collection.</summary>
    public static event Action<Vector3> ApoptosisConceptCardPending;

    /// <summary>Raised when the Phagocytosis card becomes available for collection.</summary>
    public static event Action<Vector3> PhagocytosisConceptCardPending;

    /// <summary>Raised when the Extracellular Pathogens card becomes available for collection.</summary>
    public static event Action<Vector3> ExtracellularPathogensConceptCardPending;

    /// <summary>Raised when the Intracellular Pathogens card becomes available for collection.</summary>
    public static event Action<Vector3> IntracellularPathogensConceptCardPending;

    /// <summary>Raised when the Dendritic Research and Antigen Presentation card becomes available for collection.</summary>
    public static event Action<Vector3> DendriticResearchConceptCardPending;

    [Serializable]
    private sealed class SaveData
    {
        public List<string> unlockedPathogens = new List<string>();
        public List<string> unreadPathogens = new List<string>();
        public bool innateConceptCardPending;
        public bool innateConceptCardUnlocked;
        public Vector3 innateConceptCardWorldPosition;
        public bool apoptosisConceptCardPending;
        public bool apoptosisConceptCardUnlocked;
        public Vector3 apoptosisConceptCardWorldPosition;
        public bool phagocytosisConceptCardPending;
        public bool phagocytosisConceptCardUnlocked;
        public Vector3 phagocytosisConceptCardWorldPosition;
        public bool extracellularPathogensConceptCardPending;
        public bool extracellularPathogensConceptCardUnlocked;
        public Vector3 extracellularPathogensConceptCardWorldPosition;
        public bool intracellularPathogensConceptCardPending;
        public bool intracellularPathogensConceptCardUnlocked;
        public Vector3 intracellularPathogensConceptCardWorldPosition;
        public bool dendriticResearchConceptCardPending;
        public bool dendriticResearchConceptCardUnlocked;
        public Vector3 dendriticResearchConceptCardWorldPosition;
    }

    private static HashSet<string> unlockedPathogens;
    private static HashSet<string> unreadPathogens;
    private static bool innateConceptCardPending;
    private static bool innateConceptCardUnlocked;
    private static Vector3 innateConceptCardWorldPosition;
    private static bool apoptosisConceptCardPending;
    private static bool apoptosisConceptCardUnlocked;
    private static Vector3 apoptosisConceptCardWorldPosition;
    private static bool phagocytosisConceptCardPending;
    private static bool phagocytosisConceptCardUnlocked;
    private static Vector3 phagocytosisConceptCardWorldPosition;
    private static bool extracellularPathogensConceptCardPending;
    private static bool extracellularPathogensConceptCardUnlocked;
    private static Vector3 extracellularPathogensConceptCardWorldPosition;
    private static bool intracellularPathogensConceptCardPending;
    private static bool intracellularPathogensConceptCardUnlocked;
    private static Vector3 intracellularPathogensConceptCardWorldPosition;
    private static bool dendriticResearchConceptCardPending;
    private static bool dendriticResearchConceptCardUnlocked;
    private static Vector3 dendriticResearchConceptCardWorldPosition;

    /// <summary>Returns whether the named pathogen has been cleared in a previous or current run.</summary>
    public static bool IsPathogenUnlocked(string pathogenName)
    {
        EnsureLoaded();
        return !string.IsNullOrWhiteSpace(pathogenName) && unlockedPathogens.Contains(pathogenName.Trim());
    }

    /// <summary>Returns whether the innate concept card is waiting for the player to collect it.</summary>
    public static bool IsInnateConceptCardPending
    {
        get
        {
            EnsureLoaded();
            return innateConceptCardPending;
        }
    }

    /// <summary>Returns whether the innate concept card has been collected into the Codex.</summary>
    public static bool IsInnateConceptCardUnlocked
    {
        get
        {
            EnsureLoaded();
            return innateConceptCardUnlocked;
        }
    }

    /// <summary>Returns the saved world position where the pending innate concept card was discovered.</summary>
    public static Vector3 InnateConceptCardWorldPosition
    {
        get
        {
            EnsureLoaded();
            return innateConceptCardWorldPosition;
        }
    }

    /// <summary>Returns whether the Apoptosis card is waiting for collection.</summary>
    public static bool IsApoptosisConceptCardPending
    {
        get
        {
            EnsureLoaded();
            return apoptosisConceptCardPending;
        }
    }

    /// <summary>Returns whether the Apoptosis card has been collected into the Codex.</summary>
    public static bool IsApoptosisConceptCardUnlocked
    {
        get
        {
            EnsureLoaded();
            return apoptosisConceptCardUnlocked;
        }
    }

    /// <summary>Returns whether the Phagocytosis card is waiting for collection.</summary>
    public static bool IsPhagocytosisConceptCardPending
    {
        get
        {
            EnsureLoaded();
            return phagocytosisConceptCardPending;
        }
    }

    /// <summary>Returns whether the Phagocytosis card has been collected into the Codex.</summary>
    public static bool IsPhagocytosisConceptCardUnlocked
    {
        get
        {
            EnsureLoaded();
            return phagocytosisConceptCardUnlocked;
        }
    }

    /// <summary>Returns the saved world position where the Phagocytosis card was discovered.</summary>
    public static Vector3 PhagocytosisConceptCardWorldPosition
    {
        get
        {
            EnsureLoaded();
            return phagocytosisConceptCardWorldPosition;
        }
    }

    /// <summary>Returns whether the Extracellular Pathogens card is waiting for collection.</summary>
    public static bool IsExtracellularPathogensConceptCardPending
    {
        get
        {
            EnsureLoaded();
            return extracellularPathogensConceptCardPending;
        }
    }

    /// <summary>Returns whether the Extracellular Pathogens card has been collected into the Codex.</summary>
    public static bool IsExtracellularPathogensConceptCardUnlocked
    {
        get
        {
            EnsureLoaded();
            return extracellularPathogensConceptCardUnlocked;
        }
    }

    /// <summary>Returns the saved world position where the Extracellular Pathogens card was discovered.</summary>
    public static Vector3 ExtracellularPathogensConceptCardWorldPosition
    {
        get
        {
            EnsureLoaded();
            return extracellularPathogensConceptCardWorldPosition;
        }
    }

    /// <summary>Returns whether the Intracellular Pathogens card is waiting for collection.</summary>
    public static bool IsIntracellularPathogensConceptCardPending
    {
        get
        {
            EnsureLoaded();
            return intracellularPathogensConceptCardPending;
        }
    }

    /// <summary>Returns whether the Intracellular Pathogens card has been collected into the Codex.</summary>
    public static bool IsIntracellularPathogensConceptCardUnlocked
    {
        get
        {
            EnsureLoaded();
            return intracellularPathogensConceptCardUnlocked;
        }
    }

    /// <summary>Returns the saved world position where the Intracellular Pathogens card was discovered.</summary>
    public static Vector3 IntracellularPathogensConceptCardWorldPosition
    {
        get
        {
            EnsureLoaded();
            return intracellularPathogensConceptCardWorldPosition;
        }
    }

    /// <summary>Returns whether Dendritic Research is waiting for collection.</summary>
    public static bool IsDendriticResearchConceptCardPending
    {
        get
        {
            EnsureLoaded();
            return dendriticResearchConceptCardPending;
        }
    }

    /// <summary>Returns whether Dendritic Research has been collected into the Codex.</summary>
    public static bool IsDendriticResearchConceptCardUnlocked
    {
        get
        {
            EnsureLoaded();
            return dendriticResearchConceptCardUnlocked;
        }
    }

    /// <summary>Returns the saved world position where Dendritic Research was discovered.</summary>
    public static Vector3 DendriticResearchConceptCardWorldPosition
    {
        get
        {
            EnsureLoaded();
            return dendriticResearchConceptCardWorldPosition;
        }
    }

    /// <summary>Returns the saved world position where the Apoptosis card was discovered.</summary>
    public static Vector3 ApoptosisConceptCardWorldPosition
    {
        get
        {
            EnsureLoaded();
            return apoptosisConceptCardWorldPosition;
        }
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

    /// <summary>Unlocks Extracellular Pathogens after the player opens eligible non-viral infection intel.</summary>
    public static void RecordExtracellularPathogenIntelOpened(InfectionSpawner.InfectionMarker marker)
    {
        if (marker == null || marker.infection == null)
            return;

        InfectionPathogenType pathogenType = marker.infection.pathogenType;
        if (pathogenType != InfectionPathogenType.Bacterial &&
            pathogenType != InfectionPathogenType.Fungal &&
            pathogenType != InfectionPathogenType.Allergen &&
            pathogenType != InfectionPathogenType.Parasite)
        {
            return;
        }

        EnsureLoaded();
        if (extracellularPathogensConceptCardPending || extracellularPathogensConceptCardUnlocked)
            return;

        extracellularPathogensConceptCardPending = true;
        extracellularPathogensConceptCardWorldPosition = marker.worldPosition;
        SaveProgress();
        ExtracellularPathogensConceptCardPending?.Invoke(extracellularPathogensConceptCardWorldPosition);
    }

    /// <summary>Unlocks Intracellular Pathogens only after the player opens viral infection intel.</summary>
    public static void RecordIntracellularPathogenIntelOpened(InfectionSpawner.InfectionMarker marker)
    {
        if (marker == null || marker.infection == null ||
            marker.infection.pathogenType != InfectionPathogenType.Viral)
        {
            return;
        }

        EnsureLoaded();
        if (intracellularPathogensConceptCardPending || intracellularPathogensConceptCardUnlocked)
            return;

        intracellularPathogensConceptCardPending = true;
        intracellularPathogensConceptCardWorldPosition = marker.worldPosition;
        SaveProgress();
        IntracellularPathogensConceptCardPending?.Invoke(intracellularPathogensConceptCardWorldPosition);
    }

    /// <summary>Marks viral containments by Neutrophils or Macrophages for antigen research progression.</summary>
    public static void RecordQualifyingViralContainment(InfectionSpawner.InfectionMarker marker,
        string unitType, string innateCellVariant)
    {
        if (marker == null || marker.infection == null ||
            marker.infection.pathogenType != InfectionPathogenType.Viral ||
            !IsEligibleDendriticResearchResponder(unitType, innateCellVariant))
        {
            return;
        }

        marker.dendriticResearchCardEligible = true;
    }

    /// <summary>Unlocks Dendritic Research when the player collects antigen from a qualifying viral containment.</summary>
    public static void RecordQualifyingViralAntigenCollected(InfectionSpawner.InfectionMarker marker)
    {
        if (marker == null || marker.infection == null ||
            marker.infection.pathogenType != InfectionPathogenType.Viral ||
            !marker.dendriticResearchCardEligible)
        {
            return;
        }

        EnsureLoaded();
        if (dendriticResearchConceptCardPending || dendriticResearchConceptCardUnlocked)
            return;

        dendriticResearchConceptCardPending = true;
        dendriticResearchConceptCardWorldPosition = marker.worldPosition;
        SaveProgress();
        DendriticResearchConceptCardPending?.Invoke(dendriticResearchConceptCardWorldPosition);
    }

    private static bool IsEligibleDendriticResearchResponder(string unitType, string innateCellVariant)
    {
        if (string.Equals(unitType, "Macrophage", StringComparison.OrdinalIgnoreCase))
            return true;

        bool isNeutrophil = string.Equals(unitType, "Neutrophil", StringComparison.OrdinalIgnoreCase) ||
            (string.Equals(unitType, "WBC", StringComparison.OrdinalIgnoreCase) &&
             string.Equals(innateCellVariant, "NEUTROPHIL", StringComparison.OrdinalIgnoreCase));
        if (!isNeutrophil)
            return false;

        return string.IsNullOrWhiteSpace(innateCellVariant) ||
            string.Equals(innateCellVariant, "NEUTROPHIL", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Records a valid innate-cell deployment against a compatible pathogen marker.</summary>
    public static void RecordSuccessfulCellDeployment(string unitType, InfectionSpawner.InfectionMarker marker)
    {
        if (marker == null || marker.infection == null || !IsInnateResponderMatch(unitType, marker.infection.correctResponder))
            return;

        if (string.IsNullOrWhiteSpace(marker.stableId))
            return;

        SuccessfullyDeployedInnateTargets.Add(marker.stableId);
    }

    /// <summary>Records a cleared marker and exposes Innate only after a qualifying successful deployment.</summary>
    public static void RecordPathogenClear(InfectionSpawner.InfectionMarker marker)
    {
        if (marker == null || marker.infection == null)
            return;

        RecordPathogenClear(marker.infection);
        EnsureLoaded();
        if (string.IsNullOrWhiteSpace(marker.stableId) ||
            !SuccessfullyDeployedInnateTargets.Contains(marker.stableId))
        {
            return;
        }

        ClearedInnateTargetsAwaitingUnitRemoval.Add(marker.stableId);
        if (!innateConceptCardPending && !innateConceptCardUnlocked)
        {
            innateConceptCardPending = true;
            innateConceptCardWorldPosition = marker.worldPosition;
            SaveProgress();
            InnateConceptCardPending?.Invoke(innateConceptCardWorldPosition);
        }

        TryUnlockApoptosisAfterClear(marker);
    }

    /// <summary>Exposes Phagocytosis after an eligible deployed innate unit clears a complete pathogen wave.</summary>
    public static void RecordPathogenWaveCleared(InfectionSpawner.InfectionMarker marker,
        string unitType, string innateCellVariant)
    {
        EnsureLoaded();
        if (marker == null || marker.infection == null || string.IsNullOrWhiteSpace(marker.stableId) ||
            !SuccessfullyDeployedInnateTargets.Contains(marker.stableId) ||
            !IsEligibleWaveClearingResponder(unitType, innateCellVariant, marker.infection.correctResponder) ||
            phagocytosisConceptCardPending || phagocytosisConceptCardUnlocked)
        {
            return;
        }

        phagocytosisConceptCardPending = true;
        phagocytosisConceptCardWorldPosition = marker.worldPosition;
        SaveProgress();
        PhagocytosisConceptCardPending?.Invoke(phagocytosisConceptCardWorldPosition);
    }

    /// <summary>Exposes Apoptosis only when an eligible deployed cell vanishes after its target pathogen was cleared.</summary>
    public static void RecordCellUnitsVanishedAfterPathogenClear(InfectionSpawner.InfectionMarker marker,
        string unitType, string innateCellVariant)
    {
        EnsureLoaded();
        if (marker == null || string.IsNullOrWhiteSpace(marker.stableId) || !marker.allWavesCleared ||
            !SuccessfullyDeployedInnateTargets.Contains(marker.stableId) ||
            !IsEligibleApoptosisUnit(unitType, innateCellVariant))
        {
            return;
        }

        VanishedInnateTargetsAwaitingPathogenClear.Add(marker.stableId);
        TryUnlockApoptosisAfterClear(marker);
    }

    private static void TryUnlockApoptosisAfterClear(InfectionSpawner.InfectionMarker marker)
    {
        if (marker == null || string.IsNullOrWhiteSpace(marker.stableId) ||
            !ClearedInnateTargetsAwaitingUnitRemoval.Contains(marker.stableId) ||
            !VanishedInnateTargetsAwaitingPathogenClear.Contains(marker.stableId))
        {
            return;
        }

        VanishedInnateTargetsAwaitingPathogenClear.Remove(marker.stableId);
        ClearedInnateTargetsAwaitingUnitRemoval.Remove(marker.stableId);
        SuccessfullyDeployedInnateTargets.Remove(marker.stableId);
        if (apoptosisConceptCardPending || apoptosisConceptCardUnlocked)
            return;

        apoptosisConceptCardPending = true;
        apoptosisConceptCardWorldPosition = marker.worldPosition;
        SaveProgress();
        ApoptosisConceptCardPending?.Invoke(apoptosisConceptCardWorldPosition);
    }

    /// <summary>Removes transient deployment tracking when an infection marker is removed.</summary>
    public static void ForgetInnateDeployment(InfectionSpawner.InfectionMarker marker)
    {
        if (marker == null || string.IsNullOrWhiteSpace(marker.stableId))
            return;

        bool isWaitingForClearOrUnitRemoval =
            ClearedInnateTargetsAwaitingUnitRemoval.Contains(marker.stableId) !=
            VanishedInnateTargetsAwaitingPathogenClear.Contains(marker.stableId);
        if (isWaitingForClearOrUnitRemoval)
            return;

        SuccessfullyDeployedInnateTargets.Remove(marker.stableId);
        ClearedInnateTargetsAwaitingUnitRemoval.Remove(marker.stableId);
        VanishedInnateTargetsAwaitingPathogenClear.Remove(marker.stableId);
    }

    /// <summary>Marks the pending innate concept card as collected and available in the Codex.</summary>
    public static void ClaimInnateConceptCard()
    {
        EnsureLoaded();
        if (!innateConceptCardPending || innateConceptCardUnlocked)
            return;

        innateConceptCardPending = false;
        innateConceptCardUnlocked = true;
        SaveProgress();
    }

    /// <summary>Marks the pending Apoptosis card as collected and available in the Codex.</summary>
    public static void ClaimApoptosisConceptCard()
    {
        EnsureLoaded();
        if (!apoptosisConceptCardPending || apoptosisConceptCardUnlocked)
            return;

        apoptosisConceptCardPending = false;
        apoptosisConceptCardUnlocked = true;
        SaveProgress();
    }

    /// <summary>Marks the pending Phagocytosis card as collected and available in the Codex.</summary>
    public static void ClaimPhagocytosisConceptCard()
    {
        EnsureLoaded();
        if (!phagocytosisConceptCardPending || phagocytosisConceptCardUnlocked)
            return;

        phagocytosisConceptCardPending = false;
        phagocytosisConceptCardUnlocked = true;
        SaveProgress();
    }

    /// <summary>Marks the pending Extracellular Pathogens card as collected and available in the Codex.</summary>
    public static void ClaimExtracellularPathogensConceptCard()
    {
        EnsureLoaded();
        if (!extracellularPathogensConceptCardPending || extracellularPathogensConceptCardUnlocked)
            return;

        extracellularPathogensConceptCardPending = false;
        extracellularPathogensConceptCardUnlocked = true;
        SaveProgress();
    }

    /// <summary>Marks the pending Intracellular Pathogens card as collected and available in the Codex.</summary>
    public static void ClaimIntracellularPathogensConceptCard()
    {
        EnsureLoaded();
        if (!intracellularPathogensConceptCardPending || intracellularPathogensConceptCardUnlocked)
            return;

        intracellularPathogensConceptCardPending = false;
        intracellularPathogensConceptCardUnlocked = true;
        SaveProgress();
    }

    /// <summary>Marks Dendritic Research as collected and available in the Codex.</summary>
    public static void ClaimDendriticResearchConceptCard()
    {
        EnsureLoaded();
        if (!dendriticResearchConceptCardPending || dendriticResearchConceptCardUnlocked)
            return;

        dendriticResearchConceptCardPending = false;
        dendriticResearchConceptCardUnlocked = true;
        SaveProgress();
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


    private static bool IsEligibleApoptosisUnit(string unitType, string innateCellVariant)
    {
        if (string.Equals(unitType, "Macrophage", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(unitType, "Eosinophil", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(unitType, "Basophil", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        bool isNeutrophilBatch = string.Equals(unitType, "Neutrophil", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(unitType, "WBC", StringComparison.OrdinalIgnoreCase);
        if (!isNeutrophilBatch)
            return false;

        return string.IsNullOrWhiteSpace(innateCellVariant) ||
            string.Equals(innateCellVariant, "NEUTROPHIL", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(innateCellVariant, "EOSINOPHIL", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(innateCellVariant, "BASOPHIL", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsEligibleWaveClearingResponder(string unitType, string innateCellVariant,
        InfectionCorrectResponder correctResponder)
    {
        if (!IsEligibleApoptosisUnit(unitType, innateCellVariant))
            return false;

        string responderUnitType = unitType;
        if (string.Equals(unitType, "Neutrophil", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(unitType, "WBC", StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(innateCellVariant, "EOSINOPHIL", StringComparison.OrdinalIgnoreCase))
                responderUnitType = "Eosinophil";
            else if (string.Equals(innateCellVariant, "BASOPHIL", StringComparison.OrdinalIgnoreCase))
                responderUnitType = "Basophil";
        }

        return IsInnateResponderMatch(responderUnitType, correctResponder);
    }

    private static bool IsInnateResponderMatch(string unitType, InfectionCorrectResponder correctResponder)
    {
        if (string.IsNullOrWhiteSpace(unitType))
            return false;

        string normalizedUnitType = unitType.Trim();
        if (string.Equals(normalizedUnitType, "Neutrophil", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalizedUnitType, "WBC", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalizedUnitType, "Macrophage", StringComparison.OrdinalIgnoreCase))
        {
            return correctResponder == InfectionCorrectResponder.WBC;
        }

        if (string.Equals(normalizedUnitType, "Eosinophil", StringComparison.OrdinalIgnoreCase))
            return correctResponder == InfectionCorrectResponder.Eosinophil;

        if (string.Equals(normalizedUnitType, "Basophil", StringComparison.OrdinalIgnoreCase))
            return correctResponder == InfectionCorrectResponder.Basophil;

        return false;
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
        innateConceptCardPending = saveData.innateConceptCardPending;
        innateConceptCardUnlocked = saveData.innateConceptCardUnlocked;
        innateConceptCardWorldPosition = saveData.innateConceptCardWorldPosition;
        apoptosisConceptCardPending = saveData.apoptosisConceptCardPending;
        apoptosisConceptCardUnlocked = saveData.apoptosisConceptCardUnlocked;
        apoptosisConceptCardWorldPosition = saveData.apoptosisConceptCardWorldPosition;
        phagocytosisConceptCardPending = saveData.phagocytosisConceptCardPending;
        phagocytosisConceptCardUnlocked = saveData.phagocytosisConceptCardUnlocked;
        phagocytosisConceptCardWorldPosition = saveData.phagocytosisConceptCardWorldPosition;
        extracellularPathogensConceptCardPending = saveData.extracellularPathogensConceptCardPending;
        extracellularPathogensConceptCardUnlocked = saveData.extracellularPathogensConceptCardUnlocked;
        extracellularPathogensConceptCardWorldPosition = saveData.extracellularPathogensConceptCardWorldPosition;
        intracellularPathogensConceptCardPending = saveData.intracellularPathogensConceptCardPending;
        intracellularPathogensConceptCardUnlocked = saveData.intracellularPathogensConceptCardUnlocked;
        intracellularPathogensConceptCardWorldPosition = saveData.intracellularPathogensConceptCardWorldPosition;
        dendriticResearchConceptCardPending = saveData.dendriticResearchConceptCardPending;
        dendriticResearchConceptCardUnlocked = saveData.dendriticResearchConceptCardUnlocked;
        dendriticResearchConceptCardWorldPosition = saveData.dendriticResearchConceptCardWorldPosition;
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
        EnsureLoaded();
        SaveData saveData = new SaveData
        {
            unlockedPathogens = new List<string>(unlockedPathogens),
            unreadPathogens = new List<string>(unreadPathogens),
            innateConceptCardPending = innateConceptCardPending,
            innateConceptCardUnlocked = innateConceptCardUnlocked,
            innateConceptCardWorldPosition = innateConceptCardWorldPosition,
            apoptosisConceptCardPending = apoptosisConceptCardPending,
            apoptosisConceptCardUnlocked = apoptosisConceptCardUnlocked,
            apoptosisConceptCardWorldPosition = apoptosisConceptCardWorldPosition,
            phagocytosisConceptCardPending = phagocytosisConceptCardPending,
            phagocytosisConceptCardUnlocked = phagocytosisConceptCardUnlocked,
            phagocytosisConceptCardWorldPosition = phagocytosisConceptCardWorldPosition,
            extracellularPathogensConceptCardPending = extracellularPathogensConceptCardPending,
            extracellularPathogensConceptCardUnlocked = extracellularPathogensConceptCardUnlocked,
            extracellularPathogensConceptCardWorldPosition = extracellularPathogensConceptCardWorldPosition,
            intracellularPathogensConceptCardPending = intracellularPathogensConceptCardPending,
            intracellularPathogensConceptCardUnlocked = intracellularPathogensConceptCardUnlocked,
            intracellularPathogensConceptCardWorldPosition = intracellularPathogensConceptCardWorldPosition,
            dendriticResearchConceptCardPending = dendriticResearchConceptCardPending,
            dendriticResearchConceptCardUnlocked = dendriticResearchConceptCardUnlocked,
            dendriticResearchConceptCardWorldPosition = dendriticResearchConceptCardWorldPosition
        };
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(saveData));
        PlayerPrefs.Save();
    }
}
