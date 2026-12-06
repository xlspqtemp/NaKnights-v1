using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Waits for a newly trained Macrophage or Neutrophil batch to appear.</summary>
[Serializable]
public sealed class TutorialFlowWaitForTrainingStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float PollInterval = 0.25f;
    private const string MacrophageUnitType = "Macrophage";
    private const string NeutrophilUnitType = "Neutrophil";

    [SerializeField, TextArea(2, 5)] private string messageText;
    [SerializeField] private string unitType;
    [SerializeReference] private TutorialFlowTargetResolver targetResolver;
    [SerializeField] private TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto;

    [NonSerialized] private readonly List<LymphaticBatchGroup> currentBatches = new List<LymphaticBatchGroup>();
    [NonSerialized] private readonly HashSet<LymphaticBatchGroup> previouslyCompletedBatches = new HashSet<LymphaticBatchGroup>();
    [NonSerialized] private LymphaticBatchSpawner batchSpawner;
    [NonSerialized] private TutorialPointer tutorialPointer;
    [NonSerialized] private TutorialFlowRuntime tutorialFlowRuntime;
    [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;
    [NonSerialized] private GameObject resolvedTarget;
    [NonSerialized] private float nextPollTime;
    [NonSerialized] private bool hasCapturedInitialBatches;

    /// <summary>Creates an empty training wait step for Unity serialization.</summary>
    public TutorialFlowWaitForTrainingStep()
    {
        messageText = string.Empty;
        unitType = string.Empty;
        targetResolver = null;
        pointerDirection = TutorialPointerDirection.Auto;
    }

    /// <summary>Creates a wait step for a new batch of the selected type, or either supported type when omitted.</summary>
    public TutorialFlowWaitForTrainingStep(string messageText, string unitType = null,
        TutorialFlowTargetResolver targetResolver = null,
        TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto)
    {
        this.messageText = messageText ?? string.Empty;
        this.unitType = NormalizeUnitType(unitType);
        this.targetResolver = targetResolver;
        this.pointerDirection = pointerDirection;
    }

    /// <summary>Gets the message shown while training is in progress.</summary>
    public string MessageText => messageText;

    /// <summary>Gets the requested unit type, or an empty string when waiting for either supported type.</summary>
    public string UnitType => unitType;

    protected override void OnEnter()
    {
        currentBatches.Clear();
        previouslyCompletedBatches.Clear();
        hasCapturedInitialBatches = false;
        batchSpawner = UnityEngine.Object.FindFirstObjectByType<LymphaticBatchSpawner>();
        CaptureInitialBatches();

        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        if (messageOverlay != null)
            messageOverlay.ShowMessage(messageText);

        nextPollTime = Time.unscaledTime;
        TryResolveTarget();
        TickFlowStep();
    }

    /// <summary>Polls for a newly completed batch and refreshes the optional pointer target.</summary>
    public void TickFlowStep()
    {
        if (Time.unscaledTime < nextPollTime)
            return;

        nextPollTime = Time.unscaledTime + PollInterval;
        if (batchSpawner == null)
            batchSpawner = UnityEngine.Object.FindFirstObjectByType<LymphaticBatchSpawner>();

        if (batchSpawner != null)
        {
            if (!hasCapturedInitialBatches)
            {
                CaptureInitialBatches();
            }
            else
            {
                batchSpawner.GetBatches(currentBatches);
                for (int index = 0; index < currentBatches.Count; index++)
                {
                    LymphaticBatchGroup batch = currentBatches[index];
                    if (batch == null || !previouslyCompletedBatches.Add(batch))
                        continue;

                    if (MatchesRequestedUnitType(batch.UnitType))
                    {
                        Complete();
                        return;
                    }
                }
            }
        }

        if (resolvedTarget != null && !resolvedTarget.activeInHierarchy)
            ClearResolvedTarget();

        if (resolvedTarget == null)
            TryResolveTarget();
    }

    protected override void OnExit()
    {
        ClearResolvedTarget();
        tutorialFlowRuntime?.Unregister(this);
        if (tutorialPointer != null)
            tutorialPointer.Hide();
        if (messageOverlay != null)
            messageOverlay.ClearMessage();

        currentBatches.Clear();
        previouslyCompletedBatches.Clear();
        batchSpawner = null;
        tutorialPointer = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        resolvedTarget = null;
        hasCapturedInitialBatches = false;
        nextPollTime = 0f;
    }

    private void CaptureInitialBatches()
    {
        if (batchSpawner == null)
            return;

        batchSpawner.GetBatches(currentBatches);
        bool hasMatchingReadyBatch = false;
        for (int index = 0; index < currentBatches.Count; index++)
        {
            LymphaticBatchGroup batch = currentBatches[index];
            if (batch == null)
                continue;

            previouslyCompletedBatches.Add(batch);
            if (batch.Status == LymphaticBatchGroup.BatchStatus.Ready && MatchesRequestedUnitType(batch.UnitType))
                hasMatchingReadyBatch = true;
        }

        hasCapturedInitialBatches = true;
        if (hasMatchingReadyBatch)
            Complete();
    }

    private bool MatchesRequestedUnitType(string completedUnitType)
    {
        if (string.IsNullOrWhiteSpace(completedUnitType))
            return false;

        bool isMacrophage = string.Equals(completedUnitType, MacrophageUnitType, StringComparison.OrdinalIgnoreCase);
        bool isNeutrophil = string.Equals(completedUnitType, NeutrophilUnitType, StringComparison.OrdinalIgnoreCase);
        if (string.IsNullOrEmpty(unitType))
            return isMacrophage || isNeutrophil;

        return string.Equals(completedUnitType, unitType, StringComparison.OrdinalIgnoreCase);
    }

    private void TryResolveTarget()
    {
        if (targetResolver == null)
            return;

        GameObject candidate = targetResolver.Resolve();
        if (candidate == null || !candidate.activeInHierarchy || candidate == resolvedTarget)
            return;

        resolvedTarget = candidate;
        if (tutorialPointer == null)
            return;

        RectTransform targetRect = candidate.transform as RectTransform;
        if (targetRect != null)
            tutorialPointer.PointAt(targetRect, pointerDirection);
        else
            tutorialPointer.PointAt(candidate.transform, pointerDirection);
    }

    private void ClearResolvedTarget()
    {
        if (tutorialPointer != null)
            tutorialPointer.Hide();
        resolvedTarget = null;
    }

    private static string NormalizeUnitType(string requestedUnitType)
    {
        if (string.IsNullOrWhiteSpace(requestedUnitType))
            return string.Empty;

        string normalizedUnitType = requestedUnitType.Trim();
        if (string.Equals(normalizedUnitType, MacrophageUnitType, StringComparison.OrdinalIgnoreCase))
            return MacrophageUnitType;
        if (string.Equals(normalizedUnitType, NeutrophilUnitType, StringComparison.OrdinalIgnoreCase))
            return NeutrophilUnitType;

        throw new ArgumentException("Unit type must be Macrophage or Neutrophil.", nameof(requestedUnitType));
    }
}
