using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Waits for a tutorial infection to receive a dispatched squad or for that squad to arrive.</summary>
[Serializable]
public sealed class TutorialFlowWaitForDeployStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float PollInterval = 0.25f;

    [SerializeField, TextArea(2, 5)] private string messageText;
    [SerializeField] private bool waitForWorking;
    [SerializeReference] private TutorialFlowTargetResolver targetResolver;
    [SerializeField] private TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto;

    [NonSerialized] private Func<InfectionSpawner.InfectionMarker> infectionMarkerGetter;
    [NonSerialized] private readonly List<LymphaticBatchGroup> batches = new List<LymphaticBatchGroup>();
    [NonSerialized] private InfectionSpawner infectionSpawner;
    [NonSerialized] private LymphaticBatchSpawner batchSpawner;
    [NonSerialized] private TutorialPointer tutorialPointer;
    [NonSerialized] private TutorialFlowRuntime tutorialFlowRuntime;
    [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;
    [NonSerialized] private GameObject resolvedTarget;
    [NonSerialized] private float nextPollTime;

    /// <summary>Creates an empty deployment wait step for Unity serialization.</summary>
    public TutorialFlowWaitForDeployStep()
    {
        messageText = string.Empty;
        waitForWorking = false;
        targetResolver = null;
        pointerDirection = TutorialPointerDirection.Auto;
    }

    /// <summary>Creates a deployment wait step using a runtime getter for the tutorial infection marker.</summary>
    public TutorialFlowWaitForDeployStep(string messageText,
        Func<InfectionSpawner.InfectionMarker> infectionMarkerGetter,
        bool waitForWorking = false,
        TutorialFlowTargetResolver targetResolver = null,
        TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto)
    {
        this.messageText = messageText ?? string.Empty;
        this.infectionMarkerGetter = infectionMarkerGetter ??
            throw new ArgumentNullException(nameof(infectionMarkerGetter));
        this.waitForWorking = waitForWorking;
        this.targetResolver = targetResolver;
        this.pointerDirection = pointerDirection;
    }

    /// <summary>Gets whether this step waits for the squad to arrive rather than only be accepted.</summary>
    public bool WaitForWorking => waitForWorking;

    /// <summary>Gets the message shown while deployment is pending.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        infectionSpawner = UnityEngine.Object.FindFirstObjectByType<InfectionSpawner>();
        batchSpawner = UnityEngine.Object.FindFirstObjectByType<LymphaticBatchSpawner>();
        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        if (messageOverlay != null)
            messageOverlay.ShowMessage(messageText);

        batches.Clear();
        nextPollTime = Time.unscaledTime;
        TryResolveTarget();
        TickFlowStep();
    }

    /// <summary>Polls deployment state and refreshes an optional pointer target without intercepting clicks.</summary>
    public void TickFlowStep()
    {
        if (Time.unscaledTime < nextPollTime)
            return;

        nextPollTime = Time.unscaledTime + PollInterval;
        if (infectionSpawner == null)
            infectionSpawner = UnityEngine.Object.FindFirstObjectByType<InfectionSpawner>();

        InfectionSpawner.InfectionMarker marker = infectionMarkerGetter != null
            ? infectionMarkerGetter()
            : null;
        if (marker != null && (waitForWorking ? IsBatchWorking(marker) : infectionSpawner != null && infectionSpawner.IsSquadDispatchedTo(marker)))
        {
            Complete();
            return;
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

        batches.Clear();
        infectionSpawner = null;
        batchSpawner = null;
        tutorialPointer = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        resolvedTarget = null;
        nextPollTime = 0f;
    }

    private bool IsBatchWorking(InfectionSpawner.InfectionMarker marker)
    {
        if (batchSpawner == null)
            batchSpawner = UnityEngine.Object.FindFirstObjectByType<LymphaticBatchSpawner>();
        if (batchSpawner == null)
            return false;

        batchSpawner.GetBatches(batches);
        for (int index = 0; index < batches.Count; index++)
        {
            LymphaticBatchGroup batch = batches[index];
            if (batch != null && batch.TargetInfection == marker &&
                batch.Status == LymphaticBatchGroup.BatchStatus.Working)
            {
                return true;
            }
        }

        return false;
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
}
