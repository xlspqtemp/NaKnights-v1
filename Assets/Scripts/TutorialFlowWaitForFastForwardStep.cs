using System;
using UnityEngine;

/// <summary>Waits until the selected gameplay speed is above normal speed.</summary>
[Serializable]
public sealed class TutorialFlowWaitForFastForwardStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float PollInterval = 0.25f;

    [SerializeField, TextArea(2, 5)] private string messageText;
    [SerializeReference] private TutorialFlowTargetResolver targetResolver;
    [SerializeField] private TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto;
    [SerializeField] private bool resetSpeedBeforeWaiting;

    [NonSerialized] private TutorialPointer tutorialPointer;
    [NonSerialized] private TutorialFlowRuntime tutorialFlowRuntime;
    [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;
    [NonSerialized] private GameObject resolvedTarget;
    [NonSerialized] private float nextPollTime;

    /// <summary>Creates an empty fast-forward wait step for Unity serialization.</summary>
    public TutorialFlowWaitForFastForwardStep()
    {
        messageText = string.Empty;
        targetResolver = null;
        pointerDirection = TutorialPointerDirection.Auto;
        resetSpeedBeforeWaiting = false;
    }

    /// <summary>Creates a fast-forward wait step with an optional UI target and speed reset.</summary>
    public TutorialFlowWaitForFastForwardStep(string messageText,
        TutorialFlowTargetResolver targetResolver = null,
        TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto,
        bool resetSpeedBeforeWaiting = false)
    {
        this.messageText = messageText ?? string.Empty;
        this.targetResolver = targetResolver;
        this.pointerDirection = pointerDirection;
        this.resetSpeedBeforeWaiting = resetSpeedBeforeWaiting;
    }

    /// <summary>Gets the message shown while waiting for fast-forward.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        messageOverlay?.ShowMessage(messageText);
        if (resetSpeedBeforeWaiting)
            GameplaySpeed.SetMode(0);

        nextPollTime = Time.unscaledTime;
        TickFlowStep();
    }

    /// <summary>Polls GameplaySpeed.Multiplier and retries resolving the optional UI target every 0.25 seconds.</summary>
    public void TickFlowStep()
    {
        if (Time.unscaledTime < nextPollTime)
            return;

        nextPollTime = Time.unscaledTime + PollInterval;
        if (GameplaySpeed.Multiplier > 1f)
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

        tutorialPointer = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        resolvedTarget = null;
        nextPollTime = 0f;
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
