using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

/// <summary>Persists Codex discoveries, pending concept cards, and unread notifications.</summary>
public static class CodexProgress
{
    private const string SaveKeyPrefix = "NaKnights.Codex.Progress.v2.";
    private const string KillerTCellUnitName = "T Cell";
    private const string BCellUnitName = "B Cell";
    private const string NeutrophilUnitName = "Neutrophil";
    private const string WbcUnitName = "WBC";
    private const string MacrophageUnitName = "Macrophage";
    private const string StandardNeutrophilVariantName = "NEUTROPHIL";
    private const int DigestiveBarrierLayerNumber = 3;
    private const int RespiratoryBarrierLayerNumber = 4;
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

    /// <summary>Raised when the Dendritic Research and Antigen Presentation card becomes available.</summary>
    public static event Action<Vector3> DendriticResearchConceptCardPending;

    /// <summary>Raised when the Specific (Adaptive) Immune System card becomes available.</summary>
    public static event Action<Vector3> AdaptiveImmuneSystemConceptCardPending;

    /// <summary>Raised when the Opsonization card becomes available.</summary>
    public static event Action<Vector3> OpsonizationConceptCardPending;

    /// <summary>Raised when the Hemostasis card becomes available.</summary>
    public static event Action<Vector3> HemostasisConceptCardPending;

    /// <summary>Raised when the Physical and Chemical Barriers card becomes available.</summary>
    public static event Action<Vector3> PhysicalBarriersConceptCardPending;

    [Serializable]
    private sealed class PathogenAcquisitionDate
    {
        public string pathogenName;
        public string acquisitionDate;
    }

    [Serializable]
    private sealed class SaveData
    {
        public List<string> unlockedPathogens = new List<string>();
        public List<string> unreadPathogens = new List<string>();
        public List<PathogenAcquisitionDate> pathogenAcquisitionDates = new List<PathogenAcquisitionDate>();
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
        public bool adaptiveImmuneSystemConceptCardPending;
        public bool adaptiveImmuneSystemConceptCardUnlocked;
        public Vector3 adaptiveImmuneSystemConceptCardWorldPosition;
        public bool opsonizationConceptCardPending;
        public bool opsonizationConceptCardUnlocked;
        public Vector3 opsonizationConceptCardWorldPosition;
        public bool hemostasisConceptCardPending;
        public bool hemostasisConceptCardUnlocked;
        public Vector3 hemostasisConceptCardWorldPosition;
        public bool physicalBarriersConceptCardPending;
        public bool physicalBarriersConceptCardUnlocked;
        public Vector3 physicalBarriersConceptCardWorldPosition;
        public int physicalBarriersConceptCardLayerNumber;
    }

    private static HashSet<string> unlockedPathogens;
    private static HashSet<string> unreadPathogens;
    private static Dictionary<string, string> pathogenAcquisitionDates;
    private static string loadedSaveKey;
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
    private static bool adaptiveImmuneSystemConceptCardPending;
    private static bool adaptiveImmuneSystemConceptCardUnlocked;
    private static Vector3 adaptiveImmuneSystemConceptCardWorldPosition;
    private static bool opsonizationConceptCardPending;
    private static bool opsonizationConceptCardUnlocked;
    private static Vector3 opsonizationConceptCardWorldPosition;
    private static bool hemostasisConceptCardPending;
    private static bool hemostasisConceptCardUnlocked;
    private static Vector3 hemostasisConceptCardWorldPosition;
    private static bool physicalBarriersConceptCardPending;
    private static bool physicalBarriersConceptCardUnlocked;
    private static Vector3 physicalBarriersConceptCardWorldPosition;
    private static int physicalBarriersConceptCardLayerNumber;

    /// <summary>Returns whether the named pathogen has been cleared in a previous or current run.</summary>
    public static bool IsPathogenUnlocked(string pathogenName)
    {
        EnsureLoaded();
        return !string.IsNullOrWhiteSpace(pathogenName) && unlockedPathogens.Contains(pathogenName.Trim());
    }

    /// <summary>Returns the saved acquisition date, or "Previously discovered" for legacy unlocks without a date.</summary>
    public static string GetPathogenAcquisitionDate(string pathogenName)
    {
        EnsureLoaded();
        if (string.IsNullOrWhiteSpace(pathogenName))
            return string.Empty;

        string normalizedPathogenName = pathogenName.Trim();
        if (!unlockedPathogens.Contains(normalizedPathogenName))
            return string.Empty;

        if (pathogenAcquisitionDates.TryGetValue(normalizedPathogenName, out string acquisitionDate) &&
            !string.IsNullOrWhiteSpace(acquisitionDate))
        {
            return acquisitionDate;
        }

        return "Previously discovered";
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

    /// <summary>Returns whether the Specific Adaptive Immune System card is waiting for collection.</summary>
    public static bool IsAdaptiveImmuneSystemConceptCardPending
    {
        get
        {
            EnsureLoaded();
            return adaptiveImmuneSystemConceptCardPending;
        }
    }

    /// <summary>Returns whether the Specific Adaptive Immune System card is in the Codex.</summary>
    public static bool IsAdaptiveImmuneSystemConceptCardUnlocked
    {
        get
        {
            EnsureLoaded();
            return adaptiveImmuneSystemConceptCardUnlocked;
        }
    }

    /// <summary>Returns the saved world position where the Adaptive Immune System card was discovered.</summary>
    public static Vector3 AdaptiveImmuneSystemConceptCardWorldPosition
    {
        get
        {
            EnsureLoaded();
            return adaptiveImmuneSystemConceptCardWorldPosition;
        }
    }

    /// <summary>Returns whether Opsonization is waiting for collection.</summary>
    public static bool IsOpsonizationConceptCardPending
    {
        get
        {
            EnsureLoaded();
            return opsonizationConceptCardPending;
        }
    }

    /// <summary>Returns whether Opsonization is in the Codex.</summary>
    public static bool IsOpsonizationConceptCardUnlocked
    {
        get
        {
            EnsureLoaded();
            return opsonizationConceptCardUnlocked;
        }
    }

    /// <summary>Returns the saved world position where Opsonization was discovered.</summary>
    public static Vector3 OpsonizationConceptCardWorldPosition
    {
        get
        {
            EnsureLoaded();
            return opsonizationConceptCardWorldPosition;
        }
    }

    /// <summary>Returns whether Hemostasis is waiting for collection.</summary>
    public static bool IsHemostasisConceptCardPending
    {
        get
        {
            EnsureLoaded();
            return hemostasisConceptCardPending;
        }
    }

    /// <summary>Returns whether Hemostasis is in the Codex.</summary>
    public static bool IsHemostasisConceptCardUnlocked
    {
        get
        {
            EnsureLoaded();
            return hemostasisConceptCardUnlocked;
        }
    }

    /// <summary>Returns the saved world position where Hemostasis was discovered.</summary>
    public static Vector3 HemostasisConceptCardWorldPosition
    {
        get
        {
            EnsureLoaded();
            return hemostasisConceptCardWorldPosition;
        }
    }

    /// <summary>Returns whether Physical and Chemical Barriers is waiting for collection.</summary>
    public static bool IsPhysicalBarriersConceptCardPending
    {
        get
        {
            EnsureLoaded();
            return physicalBarriersConceptCardPending;
        }
    }

    /// <summary>Returns whether Physical and Chemical Barriers is in the Codex.</summary>
    public static bool IsPhysicalBarriersConceptCardUnlocked
    {
        get
        {
            EnsureLoaded();
            return physicalBarriersConceptCardUnlocked;
        }
    }

    /// <summary>Returns the saved world position where Physical and Chemical Barriers was discovered.</summary>
    public static Vector3 PhysicalBarriersConceptCardWorldPosition
    {
        get
        {
            EnsureLoaded();
            return physicalBarriersConceptCardWorldPosition;
        }
    }

    /// <summary>Returns the layer number where the Physical and Chemical Barriers card was discovered.</summary>
    public static int PhysicalBarriersConceptCardLayerNumber
    {
        get
        {
            EnsureLoaded();
            return physicalBarriersConceptCardLayerNumber;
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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        pathogenAcquisitionDates[pathogenName] = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        SaveProgress();
        UnreadPathogenCountChanged?.Invoke(unreadPathogens.Count);
    }

    /// <summary>Unlocks Extracellular Pathogens after the player opens eligible non-viral infection intel.</summary>
    public static void RecordExtracellularPathogenIntelOpened(InfectionSpawner.InfectionMarker marker)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (string.Equals(unitType, MacrophageUnitName, StringComparison.OrdinalIgnoreCase))
            return true;

        bool isNeutrophil = string.Equals(unitType, NeutrophilUnitName, StringComparison.OrdinalIgnoreCase) ||
            (string.Equals(unitType, WbcUnitName, StringComparison.OrdinalIgnoreCase) &&
             string.Equals(innateCellVariant, StandardNeutrophilVariantName, StringComparison.OrdinalIgnoreCase));
        if (!isNeutrophil)
            return false;

        return string.IsNullOrWhiteSpace(innateCellVariant) ||
            string.Equals(innateCellVariant, StandardNeutrophilVariantName, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Records a successfully dispatched cell batch against its selected infection.</summary>
    public static void RecordSuccessfulCellDeployment(string unitType, InfectionSpawner.InfectionMarker marker)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        if (marker == null || marker.infection == null)
            return;

        if (IsInnateResponderMatch(unitType, marker.infection.correctResponder) &&
            !string.IsNullOrWhiteSpace(marker.stableId))
        {
            SuccessfullyDeployedInnateTargets.Add(marker.stableId);
        }

        if (marker.infection.pathogenType == InfectionPathogenType.Viral &&
            string.Equals(unitType, KillerTCellUnitName, StringComparison.OrdinalIgnoreCase))
        {
            marker.adaptiveImmuneSystemCardEligible = true;
        }

        if (marker.infection.pathogenType == InfectionPathogenType.Bacterial &&
            string.Equals(unitType, BCellUnitName, StringComparison.OrdinalIgnoreCase))
        {
            marker.opsonizationCardEligible = true;
        }
    }

    /// <summary>Unlocks Opsonization after a successfully deployed B cell tags its bacterial target.</summary>
    public static void RecordSuccessfulBCellBacterialTag(InfectionSpawner.InfectionMarker marker)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        if (marker == null || marker.infection == null ||
            marker.infection.pathogenType != InfectionPathogenType.Bacterial ||
            !marker.opsonizationCardEligible)
        {
            return;
        }

        EnsureLoaded();
        if (opsonizationConceptCardPending || opsonizationConceptCardUnlocked)
            return;

        opsonizationConceptCardPending = true;
        opsonizationConceptCardWorldPosition = marker.worldPosition;
        SaveProgress();
        OpsonizationConceptCardPending?.Invoke(opsonizationConceptCardWorldPosition);
    }

    /// <summary>Unlocks Hemostasis when a wound-repair QTE is completed successfully.</summary>
    public static void RecordWoundRepairQteCompleted(Vector3 worldPosition)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        EnsureLoaded();
        if (hemostasisConceptCardPending || hemostasisConceptCardUnlocked)
            return;

        hemostasisConceptCardPending = true;
        hemostasisConceptCardWorldPosition = worldPosition;
        SaveProgress();
        HemostasisConceptCardPending?.Invoke(hemostasisConceptCardWorldPosition);
    }

    /// <summary>Unlocks Physical and Chemical Barriers after a valid cough or vomit action.</summary>
    public static void RecordPhysicalBarriersAction(int layerNumber, Vector3 worldPosition)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        if (layerNumber != RespiratoryBarrierLayerNumber && layerNumber != DigestiveBarrierLayerNumber)
            return;

        EnsureLoaded();
        if (physicalBarriersConceptCardUnlocked)
            return;

        bool discoveryChanged = !physicalBarriersConceptCardPending ||
            physicalBarriersConceptCardLayerNumber != layerNumber ||
            (physicalBarriersConceptCardWorldPosition - worldPosition).sqrMagnitude > 0.01f;
        if (!discoveryChanged)
            return;

        physicalBarriersConceptCardPending = true;
        physicalBarriersConceptCardWorldPosition = worldPosition;
        physicalBarriersConceptCardLayerNumber = layerNumber;
        SaveProgress();
        PhysicalBarriersConceptCardPending?.Invoke(physicalBarriersConceptCardWorldPosition);
    }

    /// <summary>Records a cleared marker and exposes Innate only after a qualifying successful deployment.</summary>
    public static void RecordPathogenClear(InfectionSpawner.InfectionMarker marker)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        if (marker == null || marker.infection == null)
            return;

        RecordPathogenClear(marker.infection);
        EnsureLoaded();
        if (marker.infection.pathogenType == InfectionPathogenType.Viral &&
            marker.adaptiveImmuneSystemCardEligible &&
            !adaptiveImmuneSystemConceptCardPending && !adaptiveImmuneSystemConceptCardUnlocked)
        {
            adaptiveImmuneSystemConceptCardPending = true;
            adaptiveImmuneSystemConceptCardWorldPosition = marker.worldPosition;
            SaveProgress();
            AdaptiveImmuneSystemConceptCardPending?.Invoke(adaptiveImmuneSystemConceptCardWorldPosition);
        }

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        if (TutorialConfig.IsTutorialModeActive)
            return;

        EnsureLoaded();
        if (!dendriticResearchConceptCardPending || dendriticResearchConceptCardUnlocked)
            return;

        dendriticResearchConceptCardPending = false;
        dendriticResearchConceptCardUnlocked = true;
        SaveProgress();
    }

    /// <summary>Marks the adaptive immune system card as collected and available in the Codex.</summary>
    public static void ClaimAdaptiveImmuneSystemConceptCard()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        EnsureLoaded();
        if (!adaptiveImmuneSystemConceptCardPending || adaptiveImmuneSystemConceptCardUnlocked)
            return;

        adaptiveImmuneSystemConceptCardPending = false;
        adaptiveImmuneSystemConceptCardUnlocked = true;
        SaveProgress();
    }

    /// <summary>Marks Opsonization as collected and available in the Codex.</summary>
    public static void ClaimOpsonizationConceptCard()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        EnsureLoaded();
        if (!opsonizationConceptCardPending || opsonizationConceptCardUnlocked)
            return;

        opsonizationConceptCardPending = false;
        opsonizationConceptCardUnlocked = true;
        SaveProgress();
    }

    /// <summary>Marks Hemostasis as collected and available in the Codex.</summary>
    public static void ClaimHemostasisConceptCard()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        EnsureLoaded();
        if (!hemostasisConceptCardPending || hemostasisConceptCardUnlocked)
            return;

        hemostasisConceptCardPending = false;
        hemostasisConceptCardUnlocked = true;
        SaveProgress();
    }

    /// <summary>Marks Physical and Chemical Barriers as collected and available in the Codex.</summary>
    public static void ClaimPhysicalBarriersConceptCard()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        EnsureLoaded();
        if (!physicalBarriersConceptCardPending || physicalBarriersConceptCardUnlocked)
            return;

        physicalBarriersConceptCardPending = false;
        physicalBarriersConceptCardUnlocked = true;
        SaveProgress();
    }

    /// <summary>Clears all unread pathogen notices after the player opens the Codex.</summary>
    public static void MarkPathogenDiscoveriesRead()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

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
        string activeSaveKey = SaveKeyPrefix + LeaderboardManager.GetActiveCodexProgressIdentity();
        if (unlockedPathogens != null &&
            string.Equals(activeSaveKey, loadedSaveKey, StringComparison.Ordinal))
        {
            return;
        }

        ResetProgressState();
        loadedSaveKey = activeSaveKey;
        string savedJson = PlayerPrefs.GetString(activeSaveKey, string.Empty);
        if (string.IsNullOrWhiteSpace(savedJson))
        {
            UnreadPathogenCountChanged?.Invoke(0);
            return;
        }

        SaveData saveData = JsonUtility.FromJson<SaveData>(savedJson);
        if (saveData == null)
        {
            Debug.LogWarning("Codex progress could not be loaded for the active player; starting with a clean profile.");
            UnreadPathogenCountChanged?.Invoke(0);
            return;
        }

        AddNames(unlockedPathogens, saveData.unlockedPathogens);
        AddNames(unreadPathogens, saveData.unreadPathogens);
        if (saveData.pathogenAcquisitionDates != null)
        {
            foreach (PathogenAcquisitionDate pathogenAcquisitionDate in saveData.pathogenAcquisitionDates)
            {
                if (pathogenAcquisitionDate != null &&
                    !string.IsNullOrWhiteSpace(pathogenAcquisitionDate.pathogenName) &&
                    !string.IsNullOrWhiteSpace(pathogenAcquisitionDate.acquisitionDate))
                {
                    pathogenAcquisitionDates[pathogenAcquisitionDate.pathogenName.Trim()] =
                        pathogenAcquisitionDate.acquisitionDate.Trim();
                }
            }
        }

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
        adaptiveImmuneSystemConceptCardPending = saveData.adaptiveImmuneSystemConceptCardPending;
        adaptiveImmuneSystemConceptCardUnlocked = saveData.adaptiveImmuneSystemConceptCardUnlocked;
        adaptiveImmuneSystemConceptCardWorldPosition = saveData.adaptiveImmuneSystemConceptCardWorldPosition;
        opsonizationConceptCardPending = saveData.opsonizationConceptCardPending;
        opsonizationConceptCardUnlocked = saveData.opsonizationConceptCardUnlocked;
        opsonizationConceptCardWorldPosition = saveData.opsonizationConceptCardWorldPosition;
        hemostasisConceptCardPending = saveData.hemostasisConceptCardPending;
        hemostasisConceptCardUnlocked = saveData.hemostasisConceptCardUnlocked;
        hemostasisConceptCardWorldPosition = saveData.hemostasisConceptCardWorldPosition;
        physicalBarriersConceptCardPending = saveData.physicalBarriersConceptCardPending;
        physicalBarriersConceptCardUnlocked = saveData.physicalBarriersConceptCardUnlocked;
        physicalBarriersConceptCardWorldPosition = saveData.physicalBarriersConceptCardWorldPosition;
        physicalBarriersConceptCardLayerNumber = saveData.physicalBarriersConceptCardLayerNumber;
        UnreadPathogenCountChanged?.Invoke(unreadPathogens.Count);
    }

    private static void ResetProgressState()
    {
        unlockedPathogens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        unreadPathogens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        pathogenAcquisitionDates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        SuccessfullyDeployedInnateTargets.Clear();
        ClearedInnateTargetsAwaitingUnitRemoval.Clear();
        VanishedInnateTargetsAwaitingPathogenClear.Clear();
        innateConceptCardPending = false;
        innateConceptCardUnlocked = false;
        innateConceptCardWorldPosition = Vector3.zero;
        apoptosisConceptCardPending = false;
        apoptosisConceptCardUnlocked = false;
        apoptosisConceptCardWorldPosition = Vector3.zero;
        phagocytosisConceptCardPending = false;
        phagocytosisConceptCardUnlocked = false;
        phagocytosisConceptCardWorldPosition = Vector3.zero;
        extracellularPathogensConceptCardPending = false;
        extracellularPathogensConceptCardUnlocked = false;
        extracellularPathogensConceptCardWorldPosition = Vector3.zero;
        intracellularPathogensConceptCardPending = false;
        intracellularPathogensConceptCardUnlocked = false;
        intracellularPathogensConceptCardWorldPosition = Vector3.zero;
        dendriticResearchConceptCardPending = false;
        dendriticResearchConceptCardUnlocked = false;
        dendriticResearchConceptCardWorldPosition = Vector3.zero;
        adaptiveImmuneSystemConceptCardPending = false;
        adaptiveImmuneSystemConceptCardUnlocked = false;
        adaptiveImmuneSystemConceptCardWorldPosition = Vector3.zero;
        opsonizationConceptCardPending = false;
        opsonizationConceptCardUnlocked = false;
        opsonizationConceptCardWorldPosition = Vector3.zero;
        hemostasisConceptCardPending = false;
        hemostasisConceptCardUnlocked = false;
        hemostasisConceptCardWorldPosition = Vector3.zero;
        physicalBarriersConceptCardPending = false;
        physicalBarriersConceptCardUnlocked = false;
        physicalBarriersConceptCardWorldPosition = Vector3.zero;
        physicalBarriersConceptCardLayerNumber = 0;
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
            pathogenAcquisitionDates = new List<PathogenAcquisitionDate>(),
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
            dendriticResearchConceptCardWorldPosition = dendriticResearchConceptCardWorldPosition,
            adaptiveImmuneSystemConceptCardPending = adaptiveImmuneSystemConceptCardPending,
            adaptiveImmuneSystemConceptCardUnlocked = adaptiveImmuneSystemConceptCardUnlocked,
            adaptiveImmuneSystemConceptCardWorldPosition = adaptiveImmuneSystemConceptCardWorldPosition,
            opsonizationConceptCardPending = opsonizationConceptCardPending,
            opsonizationConceptCardUnlocked = opsonizationConceptCardUnlocked,
            opsonizationConceptCardWorldPosition = opsonizationConceptCardWorldPosition,
            hemostasisConceptCardPending = hemostasisConceptCardPending,
            hemostasisConceptCardUnlocked = hemostasisConceptCardUnlocked,
            hemostasisConceptCardWorldPosition = hemostasisConceptCardWorldPosition,
            physicalBarriersConceptCardPending = physicalBarriersConceptCardPending,
            physicalBarriersConceptCardUnlocked = physicalBarriersConceptCardUnlocked,
            physicalBarriersConceptCardWorldPosition = physicalBarriersConceptCardWorldPosition,
            physicalBarriersConceptCardLayerNumber = physicalBarriersConceptCardLayerNumber
        };
        foreach (KeyValuePair<string, string> pathogenAcquisitionDate in pathogenAcquisitionDates)
        {
            saveData.pathogenAcquisitionDates.Add(new PathogenAcquisitionDate
            {
                pathogenName = pathogenAcquisitionDate.Key,
                acquisitionDate = pathogenAcquisitionDate.Value
            });
        }
        PlayerPrefs.SetString(loadedSaveKey, JsonUtility.ToJson(saveData));
        PlayerPrefs.Save();
    }
}
