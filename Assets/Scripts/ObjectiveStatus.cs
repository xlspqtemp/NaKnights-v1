using System;
using System.Collections;
using UnityEngine;

/// <summary>Exposes cached live gameplay status values for objective displays.</summary>
public sealed class ObjectiveStatus : MonoBehaviour
{
    private const float StatusRefreshIntervalSeconds = 0.5f;
    private const string DigestiveBarrierName = "Digestive";
    private const string RespiratoryBarrierName = "Respiratory";

    private DayCounterUI dayCounter;
    private InfectionSpawner infectionSpawner;
    private BarrierHealth digestiveBarrier;
    private BarrierHealth respiratoryBarrier;
    private Coroutine refreshCoroutine;

    /// <summary>Gets the current in-game day.</summary>
    public int CurrentDay { get; private set; }

    /// <summary>Gets the configured target number of in-game days.</summary>
    public int TargetDays { get; private set; }

    /// <summary>Gets current body wellness on the existing 0–100 scale.</summary>
    public float CurrentWellness { get; private set; }

    /// <summary>Gets whether the Digestive barrier exists, is active, and is not breached.</summary>
    public bool DigestiveBarrierIntact { get; private set; }

    /// <summary>Gets whether the Respiratory barrier exists, is active, and is not breached.</summary>
    public bool RespiratoryBarrierIntact { get; private set; }

    /// <summary>Gets the number of active infection markers still awaiting removal.</summary>
    public int PendingInfectionCount { get; private set; }

    /// <summary>Gets active infections mutated by a breached barrier when they spawned.</summary>
    public int MutatedInfectionCount { get; private set; }

    /// <summary>Gets active infections unresolved for at least two days without a custom neglect loss.</summary>
    public int TimeEscalatedInfectionCount { get; private set; }

    /// <summary>Raised after the cached gameplay values have been refreshed.</summary>
    public event Action StatusRefreshed;

    private void OnEnable()
    {
        if (refreshCoroutine == null)
            refreshCoroutine = StartCoroutine(RefreshStatusRoutine());
    }

    private void OnDisable()
    {
        if (refreshCoroutine == null)
            return;

        StopCoroutine(refreshCoroutine);
        refreshCoroutine = null;
    }

    private IEnumerator RefreshStatusRoutine()
    {
        var wait = new WaitForSecondsRealtime(StatusRefreshIntervalSeconds);
        while (true)
        {
            RefreshReferences();
            RefreshValues();
            yield return wait;
        }
    }

    private void RefreshReferences()
    {
        if (dayCounter == null)
            dayCounter = FindFirstObjectByType<DayCounterUI>();
        if (infectionSpawner == null)
            infectionSpawner = FindFirstObjectByType<InfectionSpawner>();

        if (digestiveBarrier == null || respiratoryBarrier == null)
        {
            BarrierHealth[] barriers = FindObjectsByType<BarrierHealth>(FindObjectsSortMode.None);
            foreach (BarrierHealth barrier in barriers)
            {
                if (barrier == null)
                    continue;

                if (digestiveBarrier == null &&
                    string.Equals(barrier.gameObject.name, DigestiveBarrierName, System.StringComparison.OrdinalIgnoreCase))
                    digestiveBarrier = barrier;
                else if (respiratoryBarrier == null &&
                    string.Equals(barrier.gameObject.name, RespiratoryBarrierName, System.StringComparison.OrdinalIgnoreCase))
                    respiratoryBarrier = barrier;
            }
        }
    }

    private void RefreshValues()
    {
        WellnessManager wellnessManager = WellnessManager.Instance;
        CurrentDay = dayCounter != null ? dayCounter.CurrentDay : 0;
        TargetDays = dayCounter != null ? dayCounter.TotalGameDays : 0;
        CurrentWellness = wellnessManager != null ? wellnessManager.CurrentWellness : 0f;
        DigestiveBarrierIntact = IsBarrierIntact(digestiveBarrier);
        RespiratoryBarrierIntact = IsBarrierIntact(respiratoryBarrier);
        PendingInfectionCount = 0;
        MutatedInfectionCount = 0;
        TimeEscalatedInfectionCount = 0;

        if (infectionSpawner != null && infectionSpawner.ActiveInfections != null)
        {
            foreach (InfectionSpawner.InfectionMarker marker in infectionSpawner.ActiveInfections)
            {
                if (marker == null || marker.isRemoving || marker.infection == null)
                    continue;

                PendingInfectionCount++;
                if (marker.wasBarrierMutated)
                    MutatedInfectionCount++;
                if (marker.unresolvedDays >= 2 && marker.infection.neglectLoss <= 0)
                    TimeEscalatedInfectionCount++;
            }
        }

        StatusRefreshed?.Invoke();
    }

    private static bool IsBarrierIntact(BarrierHealth barrier)
    {
        return barrier != null && barrier.isActiveAndEnabled && !barrier.IsBreached;
    }
}
