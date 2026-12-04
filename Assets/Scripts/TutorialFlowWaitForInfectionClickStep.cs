using System;
using UnityEngine;

/// <summary>Waits for the player to click a specific infection notification without intercepting the click.</summary>
[Serializable]
public sealed class TutorialFlowWaitForInfectionClickStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float PollInterval = 0.2f;

    [SerializeField, TextArea(2, 5)] private string messageText;
    [NonSerialized] private Func<InfectionSpawner.InfectionMarker> infectionMarkerGetter;
    [NonSerialized] private InfectionSpawner infectionSpawner;
    [NonSerialized] private TutorialPointer tutorialPointer;
    [NonSerialized] private TutorialFlowRuntime tutorialFlowRuntime;
    [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;
    [NonSerialized] private float nextPollTime;
    [NonSerialized] private InfectionSpawner.InfectionMarker pointedMarker;

    /// <summary>Creates an empty infection-click step for Unity serialization.</summary>
    public TutorialFlowWaitForInfectionClickStep()
    {
        messageText = string.Empty;
    }

    /// <summary>Creates a step that waits for a click on the supplied infection marker.</summary>
    public TutorialFlowWaitForInfectionClickStep(string messageText,
        Func<InfectionSpawner.InfectionMarker> infectionMarkerGetter)
    {
        this.messageText = messageText ?? string.Empty;
        this.infectionMarkerGetter = infectionMarkerGetter ??
            throw new ArgumentNullException(nameof(infectionMarkerGetter));
    }

    /// <summary>Gets the message shown while waiting for the infection click.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        infectionSpawner = UnityEngine.Object.FindFirstObjectByType<InfectionSpawner>();
        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        messageOverlay?.ShowMessage(messageText);
        pointedMarker = null;
        nextPollTime = Time.unscaledTime;
        if (infectionSpawner != null)
            infectionSpawner.OnInfectionMapIconClicked += HandleInfectionMapIconClicked;
        RefreshPointerTarget();
    }

    /// <summary>Refreshes the notification pointer while waiting for the matching map click.</summary>
    public void TickFlowStep()
    {
        if (Time.unscaledTime < nextPollTime)
            return;

        nextPollTime = Time.unscaledTime + PollInterval;
        if (infectionSpawner == null)
        {
            infectionSpawner = UnityEngine.Object.FindFirstObjectByType<InfectionSpawner>();
            if (infectionSpawner != null)
                infectionSpawner.OnInfectionMapIconClicked += HandleInfectionMapIconClicked;
        }

        RefreshPointerTarget();
    }

    protected override void OnExit()
    {
        if (infectionSpawner != null)
            infectionSpawner.OnInfectionMapIconClicked -= HandleInfectionMapIconClicked;
        tutorialFlowRuntime?.Unregister(this);
        tutorialPointer?.Hide();
        messageOverlay?.ClearMessage();
        infectionMarkerGetter = null;
        infectionSpawner = null;
        tutorialPointer = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        pointedMarker = null;
    }

    private void HandleInfectionMapIconClicked(InfectionSpawner.InfectionMarker clickedMarker)
    {
        InfectionSpawner.InfectionMarker expectedMarker = infectionMarkerGetter != null
            ? infectionMarkerGetter()
            : null;
        if (expectedMarker != null && clickedMarker == expectedMarker)
            Complete();
    }

    private void RefreshPointerTarget()
    {
        InfectionSpawner.InfectionMarker marker = infectionMarkerGetter != null
            ? infectionMarkerGetter()
            : null;
        if (marker == pointedMarker)
            return;

        pointedMarker = marker;
        if (marker != null && marker.notificationRenderer != null && tutorialPointer != null)
            tutorialPointer.PointAt(marker.notificationRenderer.transform);
    }
}
