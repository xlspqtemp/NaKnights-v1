using System;
using UnityEngine;

/// <summary>Waits for a runtime condition while optionally pointing at a target.</summary>
[Serializable]
public sealed class TutorialFlowWaitStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float ResolveInterval = 0.25f;

    [SerializeField, TextArea(2, 5)] private string messageText;
    [NonSerialized] private Func<bool> condition;
    [NonSerialized] private Func<GameObject> targetProvider;
    [SerializeReference] private TutorialFlowTargetResolver targetResolver;
    [SerializeField] private TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto;
    private TutorialPointer tutorialPointer;
    private TutorialFlowRuntime tutorialFlowRuntime;
    private TutorialFlowStepMessageOverlay messageOverlay;
    private GameObject resolvedTarget;
    private float nextResolveTime;

    /// <summary>Creates an empty wait step for Unity serialization.</summary>
    public TutorialFlowWaitStep()
    {
        messageText = string.Empty;
        condition = null;
        targetProvider = null;
        targetResolver = null;
        pointerDirection = TutorialPointerDirection.Auto;
    }


    /// <summary>Creates a wait step with an optional scene target to indicate.</summary>
    public TutorialFlowWaitStep(string messageText, Func<bool> condition,
        TutorialFlowTargetResolver targetResolver = null,
        TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto)
    {
        this.messageText = messageText;
        this.condition = condition;
        targetProvider = null;
        this.targetResolver = targetResolver;
        this.pointerDirection = pointerDirection;
    }

    /// <summary>Creates a wait step that points at a target supplied by the current gameplay state.</summary>
    public TutorialFlowWaitStep(string messageText, Func<bool> condition,
        Func<GameObject> targetProvider,
        TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto)
    {
        this.messageText = messageText;
        this.condition = condition;
        this.targetProvider = targetProvider;
        targetResolver = null;
        this.pointerDirection = pointerDirection;
    }

    /// <summary>Gets the message shown while the condition is pending.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        if (messageOverlay != null)
            messageOverlay.ShowMessage(messageText);
        nextResolveTime = Time.unscaledTime;
        TryResolveTarget();
        TickFlowStep();
    }

    public void TickFlowStep()
    {
        if (condition != null && condition())
        {
            Complete();
            return;
        }

        if (resolvedTarget != null && !resolvedTarget.activeInHierarchy)
        {
            ClearResolvedTarget();
            nextResolveTime = Time.unscaledTime + ResolveInterval;
        }
        else if (resolvedTarget == null && Time.unscaledTime >= nextResolveTime)
        {
            TryResolveTarget();
        }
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
        nextResolveTime = 0f;
    }

    private void TryResolveTarget()
    {
        nextResolveTime = Time.unscaledTime + ResolveInterval;
        if (targetProvider == null && targetResolver == null)
            return;

        GameObject candidate = targetProvider != null
            ? targetProvider()
            : targetResolver.Resolve();
        if (candidate == null || !candidate.activeInHierarchy)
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