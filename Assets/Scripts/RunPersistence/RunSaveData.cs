using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>Versioned serializable snapshot for one unfinished gameplay run.</summary>
[Serializable]
public sealed class RunSaveData
{
    public int schemaVersion;
    public bool unfinished;
    public int difficultyIndex;
    public int day;
    public int hour;
    public int minute;
    public float minuteTimerProgress;
    public float runStartGameMinutes;
    public int gameplaySpeedMode;
    public float wellness;
    public float digestiveBarrier;
    public float respiratoryBarrier;
    public bool hasBarrierState;
    public int selectedLayer;
    public bool hasSelectedLayerState;
    public bool criticalWasEntered;
    public bool finalDayWasEvaluated;
    public bool bacteremiaIsActive;
    public float bacteremiaActiveSeconds;
    public float bacteremiaDrainTimer;
    public bool shieldActive;
    public float shieldRemainingSeconds;
    public int runStartDay;
    public float leukocyteSupply;
    public int infectionSpawnHoursRemaining;
    public bool infectionSpawnTimerInitialized;
    public int infectionsSpawnedToday;
    public int pathogensSpawned;
    public int pathogensRespondedTo;
    public int infectionSpawnDay;
    public float headshotCooldownRemaining;
    public List<InfectionSaveData> infections = new List<InfectionSaveData>();
    public List<WbcSquadSaveData> wbcSquads = new List<WbcSquadSaveData>();
    public List<BatchSaveData> lymphaticBatches = new List<BatchSaveData>();
    public string runStatsJson;
    public List<WellnessEventProgressSaveData> wellnessEventProgress = new List<WellnessEventProgressSaveData>();
}

[Serializable]
public sealed class InfectionSaveData
{
    public string stableId;
    public string displayName;
    public string pathogenDatabaseName;
    public InfectionPathogenType pathogenType;
    public InfectionRarity rarity;
    public InfectionSeverityStage severityStage;
    public int resolveGain;
    public int neglectLoss;
    public float easySpawnWeight;
    public float normalSpawnWeight;
    public float mediumSpawnWeight;
    public float hardSpawnWeight;
    public bool isGeneric;
    public string entryCause;
    public InfectionCorrectResponder correctResponder;
    public List<InfectionBodyPartGroup> preferredBodyParts = new List<InfectionBodyPartGroup>();
    public int daysUntreated;
    public InfectionBodyPartGroup bodyPartGroup;
    public string bodyPartName;
    public Vector3 worldPosition;
    public int vesselSpawnPointIndex;
    public int unresolvedDays;
    public bool wasBarrierMutated;
    public bool isContained;
    public bool dendriticResearchCardEligible;
    public bool adaptiveImmuneSystemCardEligible;
    public bool opsonizationCardEligible;
    public int containedResolveDay;
    public int containedStartDay;
    public int containedDurationDays;
    public int containedStartHour;
    public int containedStartMinute;
    public bool isTagged;
    public bool bCellTagInProgress;
    public bool resolutionPending;
    public bool tutorialAntigenCollectionAttempted;
    public bool tutorialAntigenCollected;
    public bool isTutorialMarker;
    public bool wellnessGainAwardedOnResolve;
    public int currentWaveNumber;
    public int currentWaveSpawnedCount;
    public bool allWavesCleared;
    public bool waveIndicatorUnlocked;
    public bool threatVisualsDespawned;
    public bool targetHasBeenRespondedTo;
    public List<UnitSaveData> threatVisuals = new List<UnitSaveData>();
}

[Serializable]
public sealed class UnitSaveData
{
    public Vector3 position;
    public Vector3 eulerAngles;
    public float currentHp;
    public float maxHp;
    public bool active;
    public bool hasBeenRespondedTo;
    public bool arrived;
    public Vector3 destination;
    public bool hasDestination;
    public float attackCooldownRemaining;
    public int statsDeploymentIndex = -1;
}

[Serializable]
public sealed class WbcSquadSaveData
{
    public bool isIdleSquad;
    public int deploymentIndex;
    public float lifetimeRemaining;
    public bool attackOnArrival;
    public bool resolutionTriggered;
    public bool arrivalMessageLogged;
    public bool pathFailureLogged;
    public bool combatStarted;
    public bool holdingForContainment;
    public bool wipeWellnessPenaltyApplied;
    public bool awaitingDestination;
    public bool awaitingInfectionSelection;
    public float headshotCooldownRemaining;
    public string targetInfectionId;
    public List<UnitSaveData> units = new List<UnitSaveData>();
}

[Serializable]
public sealed class BatchSaveData
{
    public int batchId;
    public string unitType;
    public string pathogenVariant;
    public string innateCellVariant;
    public LymphaticBatchGroup.BatchStatus status;
    public string targetInfectionId;
    public string ductName;
    public string veinName;
    public bool hasEnteredCirculatorySystem;
    public bool targetWasAborted;
    public List<UnitSaveData> members = new List<UnitSaveData>();
}

[Serializable]
public sealed class WellnessEventProgressSaveData
{
    public string eventKey;
    public string qteId;
    public bool reachedTarget;
    public List<string> awardedStages = new List<string>();
}

/// <summary>Owns atomic disk persistence and coordinates save/restore with gameplay systems.</summary>
public static class RunPersistence
{
    private const int CurrentSchemaVersion = 1;
    private const float AutosaveIntervalSeconds = 15f;
    private const string SaveFilePrefix = "active-run-v1-";
    private const string DigestiveBarrierObjectName = "Digestive";
    private const string RespiratoryBarrierObjectName = "Respiratory";
    private static RunSaveData pendingRestore;
    private static bool restoreInProgress;
    private static RunAutosaver autosaver;
    private static float autosaveTimer;

    /// <summary>Returns whether a saved run is queued for restoration in the game scene.</summary>
    public static bool IsRestorePending => pendingRestore != null && restoreInProgress;

    /// <summary>Checks that the on-disk snapshot is supported, valid, and unfinished.</summary>
    public static bool HasValidUnfinishedRun()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return false;

        RunSaveData save = ReadValidSave();
        return save != null && save.unfinished;
    }

    /// <summary>Deletes any previous run and associates subsequent gameplay with the selected difficulty.</summary>
    public static void BeginNewRun(int difficultyIndex)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        DeleteSave();
        pendingRestore = null;
        restoreInProgress = false;
        DifficultySettings.SetActiveRunDifficulty(difficultyIndex);
        GameplaySpeed.ResetForNewRun();
    }

    /// <summary>Queues a valid saved run for safe restoration into the game scene.</summary>
    public static bool RequestContinue()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return false;

        RunSaveData save = ReadValidSave();
        if (save == null || !save.unfinished)
            return false;

        pendingRestore = save;
        restoreInProgress = true;
        DifficultySettings.SetActiveRunDifficulty(save.difficultyIndex);
        return true;
    }

    /// <summary>Captures and queues the active run so it can resume after TutorialScene exits.</summary>
    public static bool QueueCurrentRunForTutorialResume()
    {
        if (TutorialConfig.IsTutorialModeActive || restoreInProgress || pendingRestore != null)
            return false;

        if (!SaveActiveRun())
            return false;
        RunSaveData save = ReadValidSave();
        if (save == null || !save.unfinished)
            return false;

        pendingRestore = save;
        restoreInProgress = true;
        DifficultySettings.SetActiveRunDifficulty(save.difficultyIndex);
        return true;
    }

    /// <summary>Creates or reuses the scene's autosaver without requiring a serialized scene object.</summary>
    public static void EnsureAutosaver(DayCounterUI dayCounter)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        if (autosaver == null && dayCounter != null)
            autosaver = dayCounter.GetComponent<RunAutosaver>() ?? dayCounter.gameObject.AddComponent<RunAutosaver>();
    }

    internal static IEnumerator RestoreAfterSceneStart()
    {
        if (TutorialConfig.IsTutorialModeActive)
            yield break;

        yield return null;
        if (TutorialConfig.IsTutorialModeActive || !IsRestorePending)
            yield break;

        RunSaveData save = pendingRestore;
        DayCounterUI dayCounter = UnityEngine.Object.FindFirstObjectByType<DayCounterUI>();
        WellnessManager wellness = UnityEngine.Object.FindFirstObjectByType<WellnessManager>();
        InfectionSpawner infectionSpawner = UnityEngine.Object.FindFirstObjectByType<InfectionSpawner>();
        LymphaticBatchSpawner batchSpawner = UnityEngine.Object.FindFirstObjectByType<LymphaticBatchSpawner>();
        RunStats runStats = RunStats.Instance;

        if (dayCounter == null || wellness == null || infectionSpawner == null)
        {
            Debug.LogError("[RunPersistence] Restore aborted: required gameplay managers were not found.");
            DeleteSave();
            pendingRestore = null;
            restoreInProgress = false;
            yield break;
        }

        DifficultySettings.SetActiveRunDifficulty(save.difficultyIndex);
        GameplaySpeed.SetMode(save.gameplaySpeedMode);
        dayCounter.RestoreClock(save.day, save.hour, save.minute, save.minuteTimerProgress, false);
        wellness.RestoreRunState(save);
        infectionSpawner.RestoreRunState(save);
        if (batchSpawner != null)
            batchSpawner.RestoreRunState(save, infectionSpawner);
        if (runStats != null)
        {
            runStats.RestoreRunState(save.runStatsJson, save, infectionSpawner);
            if (batchSpawner != null)
                batchSpawner.RebindRestoredRunStatsUnits(runStats);
        }
        RestoreResumeNavigationState(save);

        dayCounter.SetActive(true);
        restoreInProgress = false;
        pendingRestore = null;
        Debug.Log("[RunPersistence] Restored unfinished run for difficulty index " + save.difficultyIndex + ".");
        SaveActiveRun();
    }

    /// <summary>Captures and atomically writes the current unfinished run.</summary>
    public static bool SaveActiveRun()
    {
        if (TutorialConfig.IsTutorialModeActive || restoreInProgress || pendingRestore != null)
            return false;

        WellnessManager wellness = UnityEngine.Object.FindFirstObjectByType<WellnessManager>();
        DayCounterUI dayCounter = UnityEngine.Object.FindFirstObjectByType<DayCounterUI>();
        InfectionSpawner infectionSpawner = UnityEngine.Object.FindFirstObjectByType<InfectionSpawner>();
        if (wellness == null || dayCounter == null || infectionSpawner == null || wellness.HasRunEnded)
            return false;

        RunSaveData save = new RunSaveData
        {
            schemaVersion = CurrentSchemaVersion,
            unfinished = true,
            difficultyIndex = DifficultySettings.ActiveRunDifficultyIndex,
            day = dayCounter.CurrentDay,
            hour = dayCounter.CurrentHour,
            minute = dayCounter.CurrentMinute,
            minuteTimerProgress = dayCounter.MinuteTimerProgress,
            gameplaySpeedMode = GameplaySpeed.SelectedModeIndex,
            wellness = wellness.CurrentWellness
        };
        CaptureResumeNavigationState(save);
        wellness.CaptureRunState(save);
        infectionSpawner.CaptureRunState(save);
        LymphaticBatchSpawner batchSpawner = UnityEngine.Object.FindFirstObjectByType<LymphaticBatchSpawner>();
        if (batchSpawner != null)
            batchSpawner.CaptureRunState(save, infectionSpawner);
        RunStats runStats = RunStats.Instance;
        if (runStats != null)
            save.runStatsJson = runStats.CaptureRunState(save);

        string path = GetSavePath();
        string temporaryPath = path + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(temporaryPath, JsonUtility.ToJson(save));
            if (File.Exists(path))
            {
                string backupPath = path + ".bak";
                try
                {
                    File.Replace(temporaryPath, path, backupPath);
                    if (File.Exists(backupPath))
                        File.Delete(backupPath);
                }
                catch (PlatformNotSupportedException)
                {
                    File.Delete(path);
                    File.Move(temporaryPath, path);
                }
            }
            else
            {
                File.Move(temporaryPath, path);
            }

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError("[RunPersistence] Could not write active run save: " + exception.Message);
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
            return false;
        }
    }
    private static void CaptureResumeNavigationState(RunSaveData save)
    {
        if (save == null)
            return;

        BarrierHealth digestiveBarrier = FindBarrierHealth(DigestiveBarrierObjectName);
        if (digestiveBarrier != null)
        {
            save.digestiveBarrier = digestiveBarrier.CurrentBarrier;
            save.hasBarrierState = true;
        }

        BarrierHealth respiratoryBarrier = FindBarrierHealth(RespiratoryBarrierObjectName);
        if (respiratoryBarrier != null)
        {
            save.respiratoryBarrier = respiratoryBarrier.CurrentBarrier;
            save.hasBarrierState = true;
        }

        CameraScript cameraController = UnityEngine.Object.FindFirstObjectByType<CameraScript>();
        if (cameraController != null)
        {
            save.selectedLayer = cameraController.SelectedLayer;
            save.hasSelectedLayerState = true;
        }
    }

    private static void RestoreResumeNavigationState(RunSaveData save)
    {
        if (save == null)
            return;

        if (save.hasBarrierState)
        {
            BarrierHealth digestiveBarrier = FindBarrierHealth(DigestiveBarrierObjectName);
            if (digestiveBarrier != null)
                digestiveBarrier.CurrentBarrier = Mathf.Clamp(save.digestiveBarrier, 0f, 100f);

            BarrierHealth respiratoryBarrier = FindBarrierHealth(RespiratoryBarrierObjectName);
            if (respiratoryBarrier != null)
                respiratoryBarrier.CurrentBarrier = Mathf.Clamp(save.respiratoryBarrier, 0f, 100f);
        }

        if (save.hasSelectedLayerState)
        {
            CameraScript cameraController = UnityEngine.Object.FindFirstObjectByType<CameraScript>();
            if (cameraController != null)
                cameraController.SelectLayerWithoutCameraMove(save.selectedLayer);
        }
    }

    private static BarrierHealth FindBarrierHealth(string objectName)
    {
        BarrierHealth[] barriers = UnityEngine.Object.FindObjectsByType<BarrierHealth>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (BarrierHealth barrier in barriers)
        {
            if (barrier != null && string.Equals(barrier.gameObject.name, objectName,
                    StringComparison.OrdinalIgnoreCase))
            {
                return barrier;
            }
        }

        return null;
    }



    /// <summary>Clears the active-save eligibility when a run ends.</summary>
    public static void ClearActiveSave()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        pendingRestore = null;
        restoreInProgress = false;
        DeleteSave();
        DifficultySettings.ClearActiveRunDifficulty();
    }

    internal static void TickAutosave(float deltaTime)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        autosaveTimer += deltaTime;
        if (autosaveTimer < AutosaveIntervalSeconds)
            return;

        autosaveTimer = 0f;
        SaveActiveRun();
    }

    private static RunSaveData ReadValidSave()
    {
        string path = GetSavePath();
        if (!File.Exists(path))
            return null;

        try
        {
            RunSaveData save = JsonUtility.FromJson<RunSaveData>(File.ReadAllText(path));
            if (save == null || save.schemaVersion != CurrentSchemaVersion || !save.unfinished ||
                save.difficultyIndex < 0 || save.difficultyIndex >= DifficultySettings.CreateDefaultStats().Length ||
                save.day < 1 || save.hour < 0 || save.hour > 23 || save.minute < 0 || save.minute > 59)
            {
                DeleteSave();
                return null;
            }

            return save;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("[RunPersistence] Invalid active run save was discarded: " + exception.Message);
            DeleteSave();
            return null;
        }
    }

    private static void DeleteSave()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        string path = GetSavePath();
        foreach (string candidate in new[] { path, path + ".tmp", path + ".bak" })
        {
            if (File.Exists(candidate))
                File.Delete(candidate);
        }
    }

    private static string GetSavePath()
    {
        string identity = LeaderboardManager.GetActiveRunSaveIdentity();
        if (string.IsNullOrWhiteSpace(identity))
            identity = "guest";

        StringBuilder safeIdentity = new StringBuilder(identity.Length);
        foreach (char character in identity)
            safeIdentity.Append(char.IsLetterOrDigit(character) || character == '-' || character == '_' ? character : '_');

        string fileName = SaveFilePrefix + safeIdentity + ".json";
        return Path.Combine(Application.persistentDataPath, fileName);
    }
}

/// <summary>Runs lightweight autosaves and lifecycle saves for the current game scene.</summary>
public sealed class RunAutosaver : MonoBehaviour
{
    private void Start()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        StartCoroutine(RunPersistence.RestoreAfterSceneStart());
    }

    private void Update()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        RunPersistence.TickAutosave(Time.unscaledDeltaTime);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused && !TutorialConfig.IsTutorialModeActive)
            RunPersistence.SaveActiveRun();
    }

    private void OnApplicationQuit()
    {
        if (!TutorialConfig.IsTutorialModeActive)
            RunPersistence.SaveActiveRun();
    }
}
