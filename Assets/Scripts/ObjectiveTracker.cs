using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Metrics used to group completed objective bonuses.</summary>
public enum ObjectiveMetric
{
    Neglect,
    Responsiveness,
    Efficiency,
    Wellness,
    Defense
}

/// <summary>Tracks objective completion and difficulty-based bonus points for the active run.</summary>
[DisallowMultipleComponent]
public sealed class ObjectiveTracker : MonoBehaviour
{
    public const string ClearThreeBacteriaId = "clear-3-bacteria";
    public const string RespondWithinTwentySecondsId = "respond-within-20-seconds";
    public const string DayWithoutWellnessDrainId = "day-with-no-wellness-drain";
    public const string PreventBarrierBreachesId = "prevent-barrier-breaches";
    public const string DigestiveBarrierAbove70FullDayId = "digestive-barrier-above-70-for-a-full-day";
    public const string RestoreDamagedBarrierId = "restore-a-damaged-barrier";

    private const string EasyDifficultyName = "Easy";
    private const string NormalDifficultyName = "Normal";
    private const string HardDifficultyName = "Hard";
    private const float ResponseTimeLimitSeconds = 20f;
    private const int MinutesPerGameDay = 24 * 60;
    private const float WellnessDecreaseEpsilon = 0.0001f;
    private const float DigestiveBarrierDailyMinimum = 70f;
    private const float FullBarrierValue = 100f;
    private const float BarrierValueEpsilon = 0.0001f;

    /// <summary>One objective definition and its runtime completion state.</summary>
    public sealed class Objective
    {
        public string Id { get; }
        public string DisplayName { get; }
        public ObjectiveMetric Metric { get; }
        public bool Completed { get; private set; }
        public bool InProgress { get; private set; }
        public int EasyPoints { get; }
        public int NormalPoints { get; }
        public int HardPoints { get; }

        internal Objective(string id, string displayName, ObjectiveMetric metric,
            int easyPoints, int normalPoints, int hardPoints)
        {
            Id = id;
            DisplayName = displayName;
            Metric = metric;
            EasyPoints = easyPoints;
            NormalPoints = normalPoints;
            HardPoints = hardPoints;
        }

        internal void MarkComplete()
        {
            Completed = true;
            InProgress = false;
        }

        internal void SetInProgress(bool inProgress)
        {
            if (!Completed)
                InProgress = inProgress;
        }

        internal void ResetCompletion()
        {
            Completed = false;
            InProgress = false;
        }
    }

    private Objective[] objectives;
    private ReadOnlyCollection<Objective> readOnlyObjectives;
    private readonly Dictionary<InfectionSpawner.InfectionMarker, double> infectionSpawnTimes =
        new Dictionary<InfectionSpawner.InfectionMarker, double>();
    private readonly HashSet<InfectionSpawner.InfectionMarker> countedBacterialClears =
        new HashSet<InfectionSpawner.InfectionMarker>();
    private InfectionSpawner infectionSpawner;
    private WellnessManager wellnessManager;
    private DayCounterUI dayCounter;
    private BarrierHealth digestiveBarrier;
    private BarrierHealth respiratoryBarrier;
    private float lastObservedWellness;
    private int trackedGameMinute;
    private int trackedDigestiveBarrierDay;
    private int clearedBacterialInfectionCount;
    private bool wellnessBaselineInitialized;
    private bool timeTrackingInitialized;
    private bool digestiveBarrierDayTrackingInitialized;
    private bool digestiveBarrierStayedAboveThreshold;
    private bool barrierBreachOccurred;
    private bool barrierObjectivesFinalized;
    private bool wellnessDrainDuringTrackedDay;
    private bool waitingForRunRestore;
    private bool subscribedToInfectionEvents;
    private bool subscribedToWellnessEvents;
    private bool subscribedToTimeEvents;
    private bool subscribedToDayEvents;
    private bool subscribedToBarrierEvents;

    /// <summary>Raised when any objective completion or progress state changes.</summary>
    public event Action ObjectivesChanged;

    /// <summary>Gets the active run's objective tracker.</summary>
    public static ObjectiveTracker Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneLoadHook()
    {
        SceneManager.sceneLoaded -= EnsureTrackerForScene;
        SceneManager.sceneLoaded += EnsureTrackerForScene;
    }

    private static void EnsureTrackerForScene(Scene scene, LoadSceneMode loadSceneMode)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        DayCounterUI gameplayDayCounter = FindFirstObjectByType<DayCounterUI>();
        if (gameplayDayCounter != null && gameplayDayCounter.GetComponent<ObjectiveTracker>() == null)
            gameplayDayCounter.gameObject.AddComponent<ObjectiveTracker>();
    }

    /// <summary>Gets all nine objective definitions and their current completion flags.</summary>
    public IReadOnlyList<Objective> Objectives
    {
        get
        {
            EnsureInitialized();
            return readOnlyObjectives;
        }
    }

    /// <summary>Gets the number of objectives completed during this run.</summary>
    public int CompletedObjectiveCount
    {
        get
        {
            EnsureInitialized();
            int completedCount = 0;
            foreach (Objective objective in objectives)
            {
                if (objective.Completed)
                    completedCount++;
            }

            return completedCount;
        }
    }

    private void Awake()
    {
        EnsureInitialized();
        if (Instance != null && Instance != this)
        {
            enabled = false;
            return;
        }

        Instance = this;
        Reset();
    }

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
            return;

        Instance = this;
        SubscribeToSources();
    }

    private void Start()
    {
        SubscribeToSources();
        waitingForRunRestore = RunPersistence.IsRestorePending;
        if (!waitingForRunRestore)
            InitializeRunObservation();
    }

    private void Update()
    {
        SubscribeToSources();
        if (TutorialConfig.IsTutorialModeActive)
            return;

        if (RunPersistence.IsRestorePending)
        {
            waitingForRunRestore = true;
            return;
        }

        if (waitingForRunRestore)
        {
            waitingForRunRestore = false;
            InitializeRunObservation();
        }
    }

    private void OnDisable()
    {
        UnsubscribeFromSources();
        if (Instance == this)
            Instance = null;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>Marks the objective with the specified ID complete. Returns false when the ID is unknown.</summary>
    public bool Complete(string id)
    {
        Objective objective = FindObjective(id);
        if (objective == null)
            return false;
        if (objective.Completed)
            return true;

        objective.MarkComplete();
        ObjectivesChanged?.Invoke();
        return true;
    }

    /// <summary>Updates whether an objective is currently being tracked.</summary>
    public bool SetInProgress(string id, bool inProgress)
    {
        Objective objective = FindObjective(id);
        if (objective == null || objective.Completed || objective.InProgress == inProgress)
            return objective != null;

        objective.SetInProgress(inProgress);
        ObjectivesChanged?.Invoke();
        return true;
    }

    /// <summary>Finalizes the no-barrier-breach objective once the run ends.</summary>
    public void FinalizeBarrierObjectivesAtRunEnd(bool isWin)
    {
        if (barrierObjectivesFinalized)
            return;

        barrierObjectivesFinalized = true;
        SetInProgress(DigestiveBarrierAbove70FullDayId, false);
        if (isWin && !barrierBreachOccurred)
            Complete(PreventBarrierBreachesId);
        else
            SetInProgress(PreventBarrierBreachesId, false);
    }

    /// <summary>Returns whether the objective with the specified ID is complete.</summary>
    public bool IsComplete(string id)
    {
        Objective objective = FindObjective(id);
        return objective != null && objective.Completed;
    }

    /// <summary>Gets the objective's points for the current Easy, Normal, or Hard difficulty.</summary>
    /// <remarks>Returns zero for unknown IDs, Medium, or unrecognized difficulty names.</remarks>
    public int GetPoints(string id)
    {
        Objective objective = FindObjective(id);
        if (objective == null)
            return 0;

        DifficultyStats difficulty = DifficultySettings.CurrentStats;
        if (difficulty == null)
            return 0;

        if (string.Equals(difficulty.difficultyName, EasyDifficultyName, StringComparison.OrdinalIgnoreCase))
            return objective.EasyPoints;
        if (string.Equals(difficulty.difficultyName, NormalDifficultyName, StringComparison.OrdinalIgnoreCase))
            return objective.NormalPoints;
        if (string.Equals(difficulty.difficultyName, HardDifficultyName, StringComparison.OrdinalIgnoreCase))
            return objective.HardPoints;

        return 0;
    }

    /// <summary>Totals completed objective points for the specified metric at the current difficulty.</summary>
    public int GetBonusForMetric(ObjectiveMetric metric)
    {
        EnsureInitialized();
        int bonus = 0;
        foreach (Objective objective in objectives)
        {
            if (objective.Completed && objective.Metric == metric)
                bonus += GetPoints(objective.Id);
        }

        return bonus;
    }

    /// <summary>Totals points for all completed objectives at the current difficulty.</summary>
    public int GetTotalBonus()
    {
        EnsureInitialized();
        int bonus = 0;
        foreach (Objective objective in objectives)
        {
            if (objective.Completed)
                bonus += GetPoints(objective.Id);
        }

        return bonus;
    }

    /// <summary>Clears all completion and run-progress state for a new run.</summary>
    public void Reset()
    {
        EnsureInitialized();
        foreach (Objective objective in objectives)
            objective.ResetCompletion();

        infectionSpawnTimes.Clear();
        countedBacterialClears.Clear();
        clearedBacterialInfectionCount = 0;
        trackedDigestiveBarrierDay = 0;
        digestiveBarrierDayTrackingInitialized = false;
        digestiveBarrierStayedAboveThreshold = false;
        barrierBreachOccurred = false;
        barrierObjectivesFinalized = false;
        wellnessDrainDuringTrackedDay = false;
        wellnessBaselineInitialized = false;
        timeTrackingInitialized = false;
        FindObjective(PreventBarrierBreachesId)?.SetInProgress(true);
        ObjectivesChanged?.Invoke();
    }

    private void SubscribeToSources()
    {
        if (infectionSpawner == null)
            infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        if (infectionSpawner != null && !subscribedToInfectionEvents)
        {
            infectionSpawner.OnInfectionSpawned += HandleInfectionSpawned;
            infectionSpawner.OnInfectionResponded += HandleInfectionResponded;
            infectionSpawner.OnInfectionCleared += HandleInfectionCleared;
            subscribedToInfectionEvents = true;
        }

        if (wellnessManager == null)
            wellnessManager = WellnessManager.Instance ?? FindFirstObjectByType<WellnessManager>();
        if (wellnessManager != null && !subscribedToWellnessEvents)
        {
            lastObservedWellness = wellnessManager.CurrentWellness;
            wellnessBaselineInitialized = true;
            wellnessManager.OnWellnessChanged += HandleWellnessChanged;
            subscribedToWellnessEvents = true;
        }

        if (dayCounter == null)
            dayCounter = FindFirstObjectByType<DayCounterUI>();
        if (dayCounter != null && !subscribedToTimeEvents)
        {
            dayCounter.OnTimeChanged += HandleTimeChanged;
            subscribedToTimeEvents = true;
        }
        if (dayCounter != null && !subscribedToDayEvents)
        {
            dayCounter.OnDayAdvanced += HandleDayAdvanced;
            subscribedToDayEvents = true;
        }
        if (dayCounter != null && !timeTrackingInitialized)
        {
            trackedGameMinute = GetCurrentGameMinute();
            timeTrackingInitialized = true;
        }

        RefreshBarrierSubscriptions();
    }

    private void UnsubscribeFromSources()
    {
        if (infectionSpawner != null && subscribedToInfectionEvents)
        {
            infectionSpawner.OnInfectionSpawned -= HandleInfectionSpawned;
            infectionSpawner.OnInfectionResponded -= HandleInfectionResponded;
            infectionSpawner.OnInfectionCleared -= HandleInfectionCleared;
        }
        subscribedToInfectionEvents = false;

        if (wellnessManager != null && subscribedToWellnessEvents)
            wellnessManager.OnWellnessChanged -= HandleWellnessChanged;
        subscribedToWellnessEvents = false;

        if (dayCounter != null && subscribedToTimeEvents)
            dayCounter.OnTimeChanged -= HandleTimeChanged;
        subscribedToTimeEvents = false;

        if (dayCounter != null && subscribedToDayEvents)
            dayCounter.OnDayAdvanced -= HandleDayAdvanced;
        subscribedToDayEvents = false;

        UnsubscribeFromBarrierEvents();
    }

    private void InitializeRunObservation()
    {
        SubscribeToSources();
        wellnessDrainDuringTrackedDay = false;
        if (dayCounter != null)
        {
            trackedGameMinute = GetCurrentGameMinute();
            timeTrackingInitialized = true;
        }
        if (wellnessManager != null)
        {
            lastObservedWellness = wellnessManager.CurrentWellness;
            wellnessBaselineInitialized = true;
        }
        InitializeDigestiveBarrierDayTracking();
        SetInProgress(PreventBarrierBreachesId, true);
    }


    private void HandleDayAdvanced(int newDay)
    {
        if (TutorialConfig.IsTutorialModeActive || RunPersistence.IsRestorePending || waitingForRunRestore ||
            dayCounter == null || barrierObjectivesFinalized)
        {
            return;
        }

        if (!digestiveBarrierDayTrackingInitialized)
        {
            InitializeDigestiveBarrierDayTracking();
            return;
        }

        if (newDay <= trackedDigestiveBarrierDay)
            return;

        if (newDay == trackedDigestiveBarrierDay + 1 && digestiveBarrierStayedAboveThreshold)
            Complete(DigestiveBarrierAbove70FullDayId);

        trackedDigestiveBarrierDay = newDay;
        digestiveBarrierStayedAboveThreshold = digestiveBarrier != null &&
            digestiveBarrier.CurrentBarrier >= DigestiveBarrierDailyMinimum;
    }

    private void InitializeDigestiveBarrierDayTracking()
    {
        if (dayCounter == null || digestiveBarrier == null || RunPersistence.IsRestorePending || waitingForRunRestore)
            return;

        trackedDigestiveBarrierDay = dayCounter.CurrentDay;
        digestiveBarrierStayedAboveThreshold = dayCounter.CurrentHour == 0 && dayCounter.CurrentMinute == 0 &&
            digestiveBarrier.CurrentBarrier >= DigestiveBarrierDailyMinimum;
        digestiveBarrierDayTrackingInitialized = true;
        SetInProgress(DigestiveBarrierAbove70FullDayId, true);
    }

    private void RefreshBarrierSubscriptions()
    {
        BarrierHealth foundDigestiveBarrier = null;
        BarrierHealth foundRespiratoryBarrier = null;
        BarrierHealth[] barriers = FindObjectsByType<BarrierHealth>(FindObjectsSortMode.None);
        foreach (BarrierHealth barrier in barriers)
        {
            if (barrier == null)
                continue;

            if (foundDigestiveBarrier == null &&
                string.Equals(barrier.gameObject.name, "Digestive", StringComparison.OrdinalIgnoreCase))
            {
                foundDigestiveBarrier = barrier;
            }
            else if (foundRespiratoryBarrier == null &&
                string.Equals(barrier.gameObject.name, "Respiratory", StringComparison.OrdinalIgnoreCase))
            {
                foundRespiratoryBarrier = barrier;
            }
        }

        if (digestiveBarrier != foundDigestiveBarrier || respiratoryBarrier != foundRespiratoryBarrier)
        {
            UnsubscribeFromBarrierEvents();
            digestiveBarrier = foundDigestiveBarrier;
            respiratoryBarrier = foundRespiratoryBarrier;
        }

        if (!subscribedToBarrierEvents)
        {
            if (digestiveBarrier != null)
            {
                digestiveBarrier.OnBarrierBreached += HandleBarrierBreached;
                digestiveBarrier.OnBarrierRestored += HandleDigestiveBarrierRestored;
                digestiveBarrier.OnBarrierValueChanged += HandleDigestiveBarrierValueChanged;
            }
            if (respiratoryBarrier != null)
            {
                respiratoryBarrier.OnBarrierBreached += HandleBarrierBreached;
                respiratoryBarrier.OnBarrierRestored += HandleRespiratoryBarrierRestored;
            }
            subscribedToBarrierEvents = true;
        }

        if ((digestiveBarrier != null && digestiveBarrier.IsBreached) ||
            (respiratoryBarrier != null && respiratoryBarrier.IsBreached))
        {
            barrierBreachOccurred = true;
        }

        if (!digestiveBarrierDayTrackingInitialized)
            InitializeDigestiveBarrierDayTracking();
    }

    private void UnsubscribeFromBarrierEvents()
    {
        if (!subscribedToBarrierEvents)
            return;

        if (digestiveBarrier != null)
        {
            digestiveBarrier.OnBarrierBreached -= HandleBarrierBreached;
            digestiveBarrier.OnBarrierRestored -= HandleDigestiveBarrierRestored;
            digestiveBarrier.OnBarrierValueChanged -= HandleDigestiveBarrierValueChanged;
        }
        if (respiratoryBarrier != null)
        {
            respiratoryBarrier.OnBarrierBreached -= HandleBarrierBreached;
            respiratoryBarrier.OnBarrierRestored -= HandleRespiratoryBarrierRestored;
        }
        subscribedToBarrierEvents = false;
    }

    private void HandleBarrierBreached()
    {
        barrierBreachOccurred = true;
    }

    private void HandleDigestiveBarrierRestored(float restoredAmount)
    {
        if (TutorialConfig.IsTutorialModeActive || restoredAmount <= 0f || digestiveBarrier == null)
            return;

        float previousBarrier = digestiveBarrier.CurrentBarrier - restoredAmount;
        if (previousBarrier < FullBarrierValue - BarrierValueEpsilon)
            Complete(RestoreDamagedBarrierId);
    }

    private void HandleRespiratoryBarrierRestored(float restoredAmount)
    {
        if (TutorialConfig.IsTutorialModeActive || restoredAmount <= 0f || respiratoryBarrier == null)
            return;

        float previousBarrier = respiratoryBarrier.CurrentBarrier - restoredAmount;
        if (previousBarrier < FullBarrierValue - BarrierValueEpsilon)
            Complete(RestoreDamagedBarrierId);
    }

    private void HandleDigestiveBarrierValueChanged(float previousValue, float currentValue)
    {
        if (digestiveBarrierDayTrackingInitialized && currentValue < DigestiveBarrierDailyMinimum)
            digestiveBarrierStayedAboveThreshold = false;
    }
    private void HandleTimeChanged(int hour, int minute)
    {
        if (TutorialConfig.IsTutorialModeActive || RunPersistence.IsRestorePending || waitingForRunRestore || dayCounter == null)
            return;

        int currentGameMinute = dayCounter.CurrentDay * MinutesPerGameDay + hour * 60 + minute;
        if (!timeTrackingInitialized)
        {
            trackedGameMinute = currentGameMinute;
            timeTrackingInitialized = true;
            return;
        }

        if (currentGameMinute < trackedGameMinute)
        {
            trackedGameMinute = currentGameMinute;
            wellnessDrainDuringTrackedDay = false;
            return;
        }

        int elapsedGameMinutes = currentGameMinute - trackedGameMinute;
        if (elapsedGameMinutes < MinutesPerGameDay)
            return;

        if (!wellnessDrainDuringTrackedDay)
            Complete(DayWithoutWellnessDrainId);

        trackedGameMinute += elapsedGameMinutes / MinutesPerGameDay * MinutesPerGameDay;
        wellnessDrainDuringTrackedDay = false;
    }

    private int GetCurrentGameMinute()
    {
        return dayCounter != null
            ? dayCounter.CurrentDay * MinutesPerGameDay + dayCounter.CurrentHour * 60 + dayCounter.CurrentMinute
            : 0;
    }

    private void HandleInfectionSpawned(InfectionSpawner.InfectionMarker marker)
    {
        if (TutorialConfig.IsTutorialModeActive || marker == null || marker.isRemoving || marker.infection == null)
            return;

        infectionSpawnTimes[marker] = Time.unscaledTimeAsDouble;
    }

    private void HandleInfectionResponded(InfectionSpawner.InfectionMarker marker)
    {
        if (TutorialConfig.IsTutorialModeActive || marker == null ||
            !infectionSpawnTimes.TryGetValue(marker, out double spawnTime))
            return;

        infectionSpawnTimes.Remove(marker);
        double responseTime = Time.unscaledTimeAsDouble - spawnTime;
        if (responseTime >= 0d && responseTime <= ResponseTimeLimitSeconds)
            Complete(RespondWithinTwentySecondsId);
    }

    private void HandleInfectionCleared(InfectionSpawner.InfectionMarker marker)
    {
        if (TutorialConfig.IsTutorialModeActive || marker == null || marker.infection == null ||
            marker.infection.pathogenType != InfectionPathogenType.Bacterial)
            return;

        if (!countedBacterialClears.Add(marker))
            return;

        clearedBacterialInfectionCount++;
        if (clearedBacterialInfectionCount >= 3)
            Complete(ClearThreeBacteriaId);
    }

    private void HandleWellnessChanged(float currentWellness, float maximumWellness)
    {
        if (TutorialConfig.IsTutorialModeActive || RunPersistence.IsRestorePending || waitingForRunRestore)
        {
            lastObservedWellness = currentWellness;
            wellnessBaselineInitialized = true;
            return;
        }

        if (!wellnessBaselineInitialized)
        {
            lastObservedWellness = currentWellness;
            wellnessBaselineInitialized = true;
            return;
        }

        if (currentWellness < lastObservedWellness - WellnessDecreaseEpsilon)
            wellnessDrainDuringTrackedDay = true;

        lastObservedWellness = currentWellness;
    }

    private Objective FindObjective(string id)
    {
        EnsureInitialized();
        if (string.IsNullOrWhiteSpace(id))
            return null;

        foreach (Objective objective in objectives)
        {
            if (string.Equals(objective.Id, id, StringComparison.OrdinalIgnoreCase))
                return objective;
        }

        return null;
    }

    private void EnsureInitialized()
    {
        if (objectives != null)
            return;

        objectives = new[]
        {
            new Objective(ClearThreeBacteriaId, "Clear 3 bacteria", ObjectiveMetric.Neglect, 1, 1, 2),
            new Objective("contain-a-viral", "Contain a viral", ObjectiveMetric.Neglect, 1, 2, 2),
            new Objective(RespondWithinTwentySecondsId, "Respond within 20s", ObjectiveMetric.Responsiveness, 1, 2, 2),
            new Objective("deploy-killer-t-on-viral", "Deploy killer T on a viral", ObjectiveMetric.Efficiency, 1, 2, 2),
            new Objective("tag-a-bacteria-with-b-cell", "Tag a bacteria with B cell", ObjectiveMetric.Efficiency, 1, 2, 2),
            new Objective(DayWithoutWellnessDrainId, "Day with no wellness drain", ObjectiveMetric.Wellness, 1, 2, 3),
            new Objective("prevent-barrier-breaches", "Prevent barrier breaches", ObjectiveMetric.Defense, 2, 2, 3),
            new Objective("digestive-barrier-above-70-for-a-full-day", "Digestive barrier above 70 for a full day", ObjectiveMetric.Defense, 1, 1, 2),
            new Objective("restore-a-damaged-barrier", "Restore a damaged barrier", ObjectiveMetric.Defense, 1, 1, 2)
        };
        readOnlyObjectives = Array.AsReadOnly(objectives);
    }
}
