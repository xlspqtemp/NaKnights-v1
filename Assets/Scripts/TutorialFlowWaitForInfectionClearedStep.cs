using System;
using UnityEngine;

/// <summary>Waits until a tutorial infection has cleared every wave and its marker is removed.</summary>
[Serializable]
public sealed class TutorialFlowWaitForInfectionClearedStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float PollInterval = 0.25f;

    [SerializeField, TextArea(2, 5)] private string messageText;
    [NonSerialized] private Func<InfectionSpawner.InfectionMarker> infectionMarkerGetter;
    [NonSerialized] private InfectionSpawner infectionSpawner;
    [NonSerialized] private TutorialFlowRuntime tutorialFlowRuntime;
    [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;
    [NonSerialized] private float nextPollTime;
    [NonSerialized] private bool infectionWasCleared;

    /// <summary>Creates an empty infection-clear wait step for Unity serialization.</summary>
    public TutorialFlowWaitForInfectionClearedStep()
    {
        messageText = string.Empty;
    }

    /// <summary>Creates an infection-clear wait step using a runtime getter for the tutorial infection marker.</summary>
    public TutorialFlowWaitForInfectionClearedStep(string messageText,
        Func<InfectionSpawner.InfectionMarker> infectionMarkerGetter)
    {
        this.messageText = messageText ?? string.Empty;
        this.infectionMarkerGetter = infectionMarkerGetter ??
            throw new ArgumentNullException(nameof(infectionMarkerGetter));
    }

    /// <summary>Gets the message shown while the infection is being cleared.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        infectionWasCleared = false;
        infectionSpawner = UnityEngine.Object.FindFirstObjectByType<InfectionSpawner>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        if (infectionSpawner != null)
            infectionSpawner.OnInfectionCleared += HandleInfectionCleared;
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        if (messageOverlay != null)
            messageOverlay.ShowMessage(messageText);

        nextPollTime = Time.unscaledTime;
        TickFlowStep();
    }

    /// <summary>Polls wave completion and marker removal at a fixed interval.</summary>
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
        if (infectionWasCleared || marker != null && marker.allWavesCleared && infectionSpawner != null &&
            !infectionSpawner.IsInfectionActive(marker))
        {
            Complete();
        }
    }

    private void HandleInfectionCleared(InfectionSpawner.InfectionMarker clearedMarker)
    {
        if (clearedMarker == null || infectionMarkerGetter == null ||
            !ReferenceEquals(clearedMarker, infectionMarkerGetter()))
            return;

        infectionWasCleared = true;
        Complete();
    }

    protected override void OnExit()
    {
        if (infectionSpawner != null)
            infectionSpawner.OnInfectionCleared -= HandleInfectionCleared;
        tutorialFlowRuntime?.Unregister(this);
        if (messageOverlay != null)
            messageOverlay.ClearMessage();

        infectionSpawner = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        nextPollTime = 0f;
        infectionWasCleared = false;
    }
}
